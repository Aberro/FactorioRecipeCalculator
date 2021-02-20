#nullable enable
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Dynamic;
using System.IO;
using System.Runtime.CompilerServices;
using ModernWpf;

namespace RecipeCalculator
{
	internal class AppSettings
	{
		private readonly IDictionary<string, object?> _settings;
		private readonly FileStream _fileStream;

		public static readonly string DefaultCachePath =
			Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
				nameof(RecipeCalculator));

		[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "Would be modified later.")]
		public string FactorioModLoaderCache => Path.Combine(DefaultCachePath, "cache.json");
		[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "CA1822:Mark members as static", Justification = "Would be modified later.")]
		public string CurrentProjectPath => Path.Combine(DefaultCachePath, "project.json");

		public object? this[string key]
		{
			get => _settings.TryGetValue(key, out var result) ? result : null;
			set
			{
				_settings[key] = value;
				_fileStream.Position = 0;
				Utf8Json.JsonSerializer.Serialize<dynamic>(_fileStream, _settings);
				_fileStream.Flush();
			}
		}

		public string FactorioPath
		{
			get => (string) (_settings[nameof(FactorioPath)] ?? "");
			set
			{
				this[nameof(FactorioPath)] = value;
				OnPropertyChanged();
			}
		}

		public string ModsPath
		{
			get => (string)(_settings[nameof(ModsPath)] ?? "");
			set
			{
				this[nameof(ModsPath)] = value;
				OnPropertyChanged();
			}
		}

		public ElementTheme Theme
		{
			get => (ElementTheme)(_settings[nameof(Theme)] ?? ElementTheme.Default);
			set
			{
				this[nameof(Theme)] = value;
				OnPropertyChanged();
			}
		}

		public bool ExpensiveMode
		{
			get => (bool)(this[nameof(ExpensiveMode)] ?? false);
			set
			{
				this[nameof(ExpensiveMode)] = value;
				OnPropertyChanged();
			}
		}
		public string Locale
		{
			get => (string)(_settings[nameof(Locale)] ?? "en");
			set
			{
				this[nameof(Locale)] = value;
				OnPropertyChanged();
			}
		}

		public IEnumerable<(string Name, Version Version)> GetCachedModList()
		{
			var setting = (this["CachedModList"] ?? new ExpandoObject());
			if (setting is not IDictionary<string, object> dic)
				return Array.Empty<(string, Version)>();
			var list = new List<(string, Version)>();
			foreach (var mod in dic)
			{
				var version = mod.Value;
				if(version is Version v)
					list.Add((mod.Key, v));
				else
				{
					var vString = version.ToString();
					if(vString != null)
						list.Add((mod.Key, new Version(vString)));
				}
			}

			return list;
		}

		public void SetCachedModList(IEnumerable<(string, Version)> list)
		{
			if (list == null) return;
			var cast = new ExpandoObject() as IDictionary<string, object>;
			foreach(var mod in list)
				cast.Add(mod.Item1, mod.Item2);
			this["CachedModList"] = cast;
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		public AppSettings()
		{
			if (!Directory.Exists(DefaultCachePath))
				Directory.CreateDirectory(DefaultCachePath);
			_fileStream = File.Open(Path.Combine(DefaultCachePath, "settings.json"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read);
			_settings = Utf8Json.JsonSerializer.Deserialize<dynamic>(_fileStream) ?? new ExpandoObject();

			if (!_settings.ContainsKey(nameof(FactorioPath)))
				_settings.Add(nameof(FactorioPath), "");
			if (!_settings.ContainsKey(nameof(ModsPath)))
				_settings.Add(nameof(ModsPath), "");
			if(!_settings.ContainsKey(nameof(ExpensiveMode)))
				_settings.Add(nameof(ExpensiveMode), false);
			if (!_settings.ContainsKey(nameof(Locale)))
				_settings.Add(nameof(Locale), "en");
			if(!_settings.ContainsKey(nameof(Theme)))
				_settings.Add(nameof(Theme), ElementTheme.Default);
			if (!(_settings[nameof(Theme)] is ElementTheme))
			{
				var val = _settings[nameof(Theme)] ?? "";
				if (Enum.TryParse(val.ToString(), out ElementTheme casted))
					Theme = casted;
				else
					Theme = (ElementTheme) int.Parse(val.ToString() ?? throw new ApplicationException());
			}
		}

		private void OnPropertyChanged([CallerMemberName]string? propertyName = null)
		{
			PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName ?? ""));
		}
	}
}
