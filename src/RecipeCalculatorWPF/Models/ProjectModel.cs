using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using RecipeCalculator.Utils;
using RecipeCalculator.ViewModels.Data;
using RecipeCalculator.ViewModels.Main;
using Utf8Json;
using Utf8Json.Resolvers;

namespace RecipeCalculator.Models
{
	public class Project
	{
		private class ProjectModel
		{
			public readonly List<TechnologyModel> ResearchedTechnologies = new List<TechnologyModel>();
		}
		private class TechnologyModel
		{
			public string Name = null!;
		}

		private ProjectModel _project = null!;
		private readonly TaskCompletionSource<bool> _loading = new TaskCompletionSource<bool>();
		private TaskCompletionSource<bool>? _currentlySaving;
		private readonly object _synchronizationObject = new object();
		private readonly string _path;
		public Project(string path)
		{
			_path = path;
			JsonSerializer.SetDefaultResolver(StandardResolver.AllowPrivateExcludeNullSnakeCase);
			// First, wait for both recipes and technologies to load and initialize
			Task.WhenAll(IoC.Get<TechnologiesViewModel>().Loading, IoC.Get<RecipesViewModel>().Loading)
				// then, wait for project data to load
				.ContinueWith(async (task) => await TryLoadProject())
				// Finally, signal about completion
				.ContinueWith(async (task) =>
				{
					await task.Result;
					FinishLoading();
				});
		}
		private void FinishLoading()
		{
			var technologiesVM = IoC.Get<TechnologiesViewModel>();
			technologiesVM.ResearchedTechnologies.CollectionChanged += ResearchedTechnologies_CollectionChanged;
			_loading.SetResult(true);
		}

		private void ResearchedTechnologies_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
		{
			if(e.OldItems != null)
				_project.ResearchedTechnologies.RemoveAll(x =>
					e.OldItems
						.Cast<TechnologyViewModel>()
						.Any(y => string.Equals(x.Name, y.Name)));
			if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Reset)
			{
				_project.ResearchedTechnologies.Clear();
			}
			if(e.NewItems != null)
				_project.ResearchedTechnologies.AddRange(
					e.NewItems
						.Cast<TechnologyViewModel>()
						// Exclude things that already exists in our list
						.Where(x
							=> _project.ResearchedTechnologies
								.FirstOrDefault(y => y.Name == x.Name) == null)
						// Convert to simplified model type
						.Select(x => new TechnologyModel() {Name = x.Name}));
			if(_loading.Task.IsCompleted)
				SaveProject();
		}

		private async Task TryLoadProject()
		{
			if (File.Exists(_path))
			{
				try
				{
					await using var fileStream = File.Open(_path, FileMode.Open, FileAccess.Read, FileShare.Read);
					_project = await JsonSerializer.DeserializeAsync<ProjectModel>(fileStream);
					var technologiesVM = IoC.Get<TechnologiesViewModel>();
					technologiesVM.ForgetEverything();
					foreach (var tech in _project.ResearchedTechnologies)
					{
						var techVM = technologiesVM.Technologies.FirstOrDefault(x => x.Name == tech.Name);
						technologiesVM.ForceResearch(techVM);
					}
					return;
				}
				catch
				{
					// ignored
				}
			}
			_project = new ProjectModel();
		}
		private async void SaveProject(int attempt = 0)
		{
			if (!_loading.Task.IsCompleted)
				throw new InvalidOperationException();
			TaskCompletionSource<bool>? tcs;
			lock (_synchronizationObject)
			{
				tcs = _currentlySaving;
				if (tcs != null)
				{
					// If false, this is already a retry, so no there's no point in retrying again, as all data should already be saved.
					if (attempt == 0)
						// Retry
						_ = tcs.Task.ContinueWith((_) => SaveProject(attempt + 1));
					return;
				}
				// ReSharper disable once RedundantIfElseBlock
				else
				{
					_currentlySaving = new TaskCompletionSource<bool>();
				}
			}
			await using var fileStream = File.Open(_path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
			fileStream.SetLength(0);
			await JsonSerializer.SerializeAsync(fileStream, _project);
			if (_currentlySaving == null)
			{
				throw new ApplicationException();
			}
			fileStream.Close();
			_currentlySaving.SetResult(true);
			_currentlySaving = null;
		}
	}
}
