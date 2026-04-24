using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Caliburn.Micro;
using FactorioModLoader;
using FactorioModLoader.Prototypes;
using Color = System.Windows.Media.Color;
using IModule = FactorioModLoader.IModule;
using IoC = RecipeCalculator.Utils.IoC;

namespace RecipeCalculator.ViewModels.Data
{
	public class FactorioIcon : PropertyChangedBase
	{
		private static readonly ConcurrentDictionary<string, FactorioIcon> IconsMap = new ConcurrentDictionary<string, FactorioIcon>();
		public static FactorioIcon Empty { get; } = null!;
		private readonly IconSpecification? _icon;
		private readonly string? _path;
		private readonly IModule? _module;
		private ImageSource? _image;
		private double _width;
		private double _height;
		private Int32Rect _clip;

		public string? Path => _path ?? _icon?.Icons.First().Icon;
		public IModule? Module => _module;
		public ImageSource? Image
		{
			get
			{
				if (_image == null)
					StartLoadingIcon();
				return _image;
			}
		}

		public double Width
		{
			get => _width;
			private set
			{
				_width = value; 
				NotifyOfPropertyChange();
			}
		}

		public double Height
		{
			get => _height;
			private set
			{
				_height = value; 
				NotifyOfPropertyChange();
			}
		}
		public Int32Rect ClippingRegion
		{
			get => _clip;
			private set
			{
				_clip = value;
				NotifyOfPropertyChange();
			}
		}

		public Color Tint { get; set; }

		public static FactorioIcon Create(IconSpecification icon)
		{
			var path = icon.Icons[0].Icon;
			if (!IconsMap.TryGetValue(path, out var result))
			{
				result = new FactorioIcon(icon);
				while (!IconsMap.TryAdd(path, result))
					if (IconsMap.TryGetValue(path, out var resultNew))
					{
						result = resultNew;
						break;
					}
			}
			return result;
		}
		public static FactorioIcon? Create(string path)
		{
			if (IconsMap.TryGetValue(path, out var result))
				return result;
			return null;
		}
		public static FactorioIcon Create(string? iconPath, IModule module, double width = double.NaN, double height = double.NaN)
		{
			if (iconPath == null)
				return Empty;
			if (!IconsMap.TryGetValue(iconPath, out var result))
			{
				result = new FactorioIcon(iconPath, module, width, height);
				while (!IconsMap.TryAdd(iconPath, result))
					if (IconsMap.TryGetValue(iconPath, out var resultNew))
					{
						result = resultNew;
						break;
					}
			}
			return result;
		}
		private FactorioIcon(string? iconPath, IModule module, double width, double height)
		{
			_path = iconPath;
			_module = module;
			_width = width;
			_height = height;
		}
		public FactorioIcon(IconSpecification icon)
		{
			_icon = icon;
		}

		private async void StartLoadingIcon()
		{
			string path;
			if (_icon != null)
			{
				var iconData = _icon.Icons.FirstOrDefault();
				if (iconData == null) return;
				path = iconData.Icon;
			}
			else if (_path != null)
				path = _path;
			else return;

			Stream? stream;
			if (_module != null)
				stream = await _module.LoadAsync(path);
			else
				stream = await IoC.Get<FactorioEmulator>().LoadFile(path);
			if (stream == null) return;
			stream.Position = 0;
			var image = BitmapFrame.Create(stream, BitmapCreateOptions.DelayCreation, BitmapCacheOption.OnDemand);
			if (_module != null)
			{
				// this is thumbnail and we have no size defined
				if (double.IsNaN(Width) || Math.Abs(Width) < 0.001)
				{
					Width = image.Width;
				}
				if (double.IsNaN(Height) || Math.Abs(Height) < 0.001)
				{
					Height = image.Height;
				}
				ClippingRegion = new Int32Rect(0, 0, (int)Width, (int)Height);
				Tint = Color.FromScRgb(1, 0, 0, 0);
			}

			if (_icon != null)
			{
				var iconData = _icon.Icons[0];
				ClippingRegion = new Int32Rect((int)iconData.Shift.X, (int)iconData.Shift.Y, iconData.IconSize, iconData.IconSize);
				Width = iconData.IconSize * iconData.Scale;
				Height = iconData.IconSize * iconData.Scale;
				var tint = iconData.Tint;
				Tint = Color.FromScRgb(tint.A, tint.R, tint.G, tint.B);
			}
            try
            {
                _image = new CroppedBitmap(image, ClippingRegion);
            }
            catch
            {
                _image = image;
            }
			NotifyOfPropertyChange(nameof(Image));
		}
	}
}
