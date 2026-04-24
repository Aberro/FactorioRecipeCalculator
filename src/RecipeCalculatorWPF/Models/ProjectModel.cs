#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using JetBrains.Annotations;
using Utf8Json;
using Utf8Json.Resolvers;

namespace RecipeCalculator.Models
{
	public class Project
	{
		public class ProjectModel
		{
			[UsedImplicitly]
			[DataMember(Name = "researched_technologies")]
			private readonly List<TechnologyModel> _researchedTechnologies = new List<TechnologyModel>();
			[UsedImplicitly]
			[DataMember(Name = "factories")]
			private readonly List<SubFactoryModel> _factories = new List<SubFactoryModel>();
			[IgnoreDataMember]
			// ReSharper disable once ConvertToAutoProperty
			public List<TechnologyModel> ResearchedTechnologies => _researchedTechnologies;
			[IgnoreDataMember]
			// ReSharper disable once ConvertToAutoProperty
			public List<SubFactoryModel> Factories => _factories;
		}

		public class TechnologyModel
		{
			[UsedImplicitly]
			public string Name { get; set; }

			public TechnologyModel(string name)
			{
				Name = name;
			}
		}
		public class SubFactoryModel
		{
			[UsedImplicitly]
			// ReSharper disable once StringLiteralTypo
			[DataMember(Name = "subfactories")]
			private readonly List<SubFactoryModel> _subFactories = new List<SubFactoryModel>();
			[UsedImplicitly]
			[DataMember(Name = "TargetProducts")]
			private readonly List<(string, double, double?)> _products = new List<(string, double, double?)>();
			[UsedImplicitly]
			[DataMember(Name = "Ingredients")]
			private readonly List<(string, double)> _ingredients = new List<(string, double)>();

			[UsedImplicitly]
			public double Amount { get; set; }

			[UsedImplicitly]
			public string? Name { get; set; }
			[UsedImplicitly]
			public string? RecipeName { get; set; }

			[UsedImplicitly]
			public string? Icon { get; set; }

			[UsedImplicitly]
			public string? CraftingMachine { get; set; }
			public string? Fuel { get; set; }

			[IgnoreDataMember]
			// ReSharper disable once ConvertToAutoProperty
			public List<SubFactoryModel> SubFactories => _subFactories;

			[IgnoreDataMember]
			// ReSharper disable once ConvertToAutoProperty
			public List<(string ItemName, double Amount, double? Target)> Products => _products;

			[IgnoreDataMember]
			// ReSharper disable once ConvertToAutoProperty
			public List<(string ItemName, double Amount)> Ingredients => _ingredients;

			public SubFactoryModel(double amount, string? craftingMachine, string? fuel, string? name, string? icon)
			{
				Amount = amount;
				CraftingMachine = craftingMachine;
				Name = name;
				Icon = icon;
				Fuel = fuel;
			}
		}

		private ProjectModel _project = null!;
		private readonly TaskCompletionSource<bool> _loading = new TaskCompletionSource<bool>();
		private TaskCompletionSource<bool>? _currentlySaving;
		private readonly object _synchronizationObject = new object();
		private readonly string _path;
		public ProjectModel Model => _project;
		public Task Loading => _loading.Task;
		public Project(string path)
		{
			_path = path;
			JsonSerializer.SetDefaultResolver(StandardResolver.AllowPrivateExcludeNullSnakeCase);
			TryLoadProject();
		}
		public void Save()
		{
			SaveProject(0);
		}

		private async void TryLoadProject()
		{
			if (File.Exists(_path))
			{
				try
				{
					await using var fileStream = File.Open(_path, FileMode.Open, FileAccess.Read, FileShare.Read);
					_project = await JsonSerializer.DeserializeAsync<ProjectModel>(fileStream);
				}
				catch
				{
					try
					{
						await using var fileStream =
							File.Open(_path + ".bak", FileMode.Open, FileAccess.Read, FileShare.Read);
					}
					catch
					{
						_project = new ProjectModel();
					}
				}
			}
			else
				_project = new ProjectModel();
			_loading.SetResult(true);
		}
		private async void SaveProject(int attempt = 0)
		{
			if (!_loading.Task.IsCompleted)
				return;
			lock (_synchronizationObject)
			{
				var tcs = _currentlySaving;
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
			if(File.Exists(_path))
				await Task.Run(() => File.Copy(_path, _path + ".bak", true));
			await using var fileStream = File.Open(_path, FileMode.OpenOrCreate, FileAccess.Write, FileShare.None);
			fileStream.SetLength(0);
			await using var writer = new StreamWriter(fileStream);
			string json = null!;
			await Task.Run(() => json = JsonSerializer.ToJsonString(_project));
			await writer.WriteAsync(JsonSerializer.PrettyPrint(json));
			if (_currentlySaving == null)
			{
				throw new ApplicationException();
			}
			writer.Close();
			fileStream.Close();
			_currentlySaving.SetResult(true);
			_currentlySaving = null;
		}
	}
}
