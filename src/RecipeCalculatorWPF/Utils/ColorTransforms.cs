using System;
using System.Windows.Media;

namespace RecipeCalculator.Utils
{

	/// <summary>
	/// Static methods for transforming argb spaces and argb values.
	/// </summary>
	public static class ColorTransforms
	{
		private static double Tolerance => 0.000000000000001;


		/// <summary>
		/// Converts RGB to HSL. Alpha is ignored.
		/// Output is: { H: [0, 360], S: [0, 1], L: [0, 1] }.
		/// </summary>
		/// <param name="color">The color to convert.</param>
		public static double[] RGBToHSL(Color color)
		{
			var h = 0.0;
			var s = 0.0;

			// normalize red, green, blue values
			var r = color.R / 255.0;
			var g = color.G / 255.0;
			var b = color.B / 255.0;

			var max = Math.Max(r, Math.Max(g, b));
			var min = Math.Min(r, Math.Min(g, b));

			// hue
			if (Math.Abs(max - min) < Tolerance)
				h = 0; // undefined
			else if ((Math.Abs(max - r) < Tolerance)
					&& (g >= b))
				h = (60.0 * (g - b)) / (max - min);
			else if ((Math.Abs(max - r) < Tolerance)
					&& (g < b))
				h = ((60 * (g - b)) / (max - min)) + 360;
			else if (Math.Abs(max - g) < Tolerance)
				h = ((60 * (b - r)) / (max - min)) + 120;
			else if (Math.Abs(max - b) < Tolerance)
				h = ((60 * (r - g)) / (max - min)) + 240;

			// luminance
			var l = (max + min) / 2.0;

			// saturation
			if ((Math.Abs(l) < Tolerance)
					|| (Math.Abs(max - min) < Tolerance))
				s = 0.0;
			else if ((0 < l)
					&& (l <= 0.5))
				s = (max - min) / (max + min);
			else if (l > 0.5)
				s = (max - min) / (2 - (max + min)); //(max-min > 0)?

			return new[]
			{
				Math.Max(0, Math.Min(360.0, double.Parse($"{h:0.##}"))),
				Math.Max(0, Math.Min(1, double.Parse($"{s:0.##}"))),
				Math.Max(0, Math.Min(1, double.Parse($"{l:0.##}")))
			};
		}


		/// <summary>
		/// Converts HSL to RGB, with a specified output Alpha.
		/// Arguments are limited to the defined range:
		/// does not raise exceptions.
		/// </summary>
		/// <param name="h">Hue, must be in [0, 360].</param>
		/// <param name="s">Saturation, must be in [0, 1].</param>
		/// <param name="l">Luminance, must be in [0, 1].</param>
		/// <param name="a">Output Alpha, must be in [0, 255].</param>
		public static Color HSLToRGB(double h, double s, double l, int a = 255)
		{
			h = Math.Max(0, Math.Min(360.0, h));
			s = Math.Max(0, Math.Min(1.0, s));
			l = Math.Max(0, Math.Min(1.0, l));
			a = Math.Max(0, Math.Min(255, a));

			// achromatic argb (gray scale)
			if (Math.Abs(s) < Tolerance)
			{
				return Color.FromArgb(
					(byte)a,
						(byte)Math.Max(0, Math.Min(255, Convert.ToInt32(double.Parse($"{l * 255.0:0.00}")))),
						(byte)Math.Max(0, Math.Min(255, Convert.ToInt32(double.Parse($"{l * 255.0:0.00}")))),
						(byte)Math.Max(0, Math.Min(255, Convert.ToInt32(double.Parse($"{l * 255.0:0.00}")))));
			}

			var q = l < 0.5
					? l * (1.0 + s)
					: (l + s) - (l * s);
			var p = (2.0 * l) - q;

			var hk = h / 360.0;
			var T = new double[3];
			T[0] = hk + (1.0 / 3.0); // Tr
			T[1] = hk; // Tb
			T[2] = hk - (1.0 / 3.0); // Tg

			for (var i = 0; i < 3; i++)
			{
				if (T[i] < 0.0)
					T[i] += 1.0;
				if (T[i] > 1.0)
					T[i] -= 1.0;

				if ((T[i] * 6.0) < 1.0)
					T[i] = p + ((q - p) * 6.0 * T[i]);
				else if ((T[i] * 2.0) < 1)
					T[i] = q;
				else if ((T[i] * 3.0) < 2)
					T[i] = p + ((q - p) * ((2.0 / 3.0) - T[i]) * 6.0);
				else
					T[i] = p;
			}

			return Color.FromArgb(
				(byte)a,
				(byte)Math.Max(0, Math.Min(255, Convert.ToInt32(double.Parse($"{T[0] * 255:0.00}")))),
				(byte)Math.Max(0, Math.Min(255, Convert.ToInt32(double.Parse($"{T[1] * 255:0.00}")))),
				(byte)Math.Max(0, Math.Min(255, Convert.ToInt32(double.Parse($"{T[2] * 255:0.00}")))));
		}


		/// <summary>
		/// Converts RGB to HSB. Alpha is ignored.
		/// Output is: { H: [0, 360], S: [0, 1], B: [0, 1] }.
		/// </summary>
		/// <param name="color">The color to convert.</param>
		public static double[] RGBToHSB(Color color)
		{
			// normalize red, green and blue values
			var r = color.R / 255.0;
			var g = color.G / 255.0;
			var b = color.B / 255.0;

			// conversion start
			var max = Math.Max(r, Math.Max(g, b));
			var min = Math.Min(r, Math.Min(g, b));

			var h = 0.0;
			if ((Math.Abs(max - r) < Tolerance)
					&& (g >= b))
				h = (60 * (g - b)) / (max - min);
			else if ((Math.Abs(max - r) < Tolerance)
					&& (g < b))
				h = ((60 * (g - b)) / (max - min)) + 360;
			else if (Math.Abs(max - g) < Tolerance)
				h = ((60 * (b - r)) / (max - min)) + 120;
			else if (Math.Abs(max - b) < Tolerance)
				h = ((60 * (r - g)) / (max - min)) + 240;

			double s = Math.Abs(max) < Tolerance
					? 0
					: 1 - (min / max);

			return new[]
			{
				Math.Max(0, Math.Min(360, h)),
				Math.Max(0, Math.Min(1, s)),
				Math.Max(0, Math.Min(1, max))
			};
		}


		/// <summary>
		/// Converts HSB to RGB, with a specified output Alpha.
		/// Arguments are limited to the defined range:
		/// does not raise exceptions.
		/// </summary>
		/// <param name="h">Hue, must be in [0, 360].</param>
		/// <param name="s">Saturation, must be in [0, 1].</param>
		/// <param name="b">Brightness, must be in [0, 1].</param>
		/// <param name="a">Output Alpha, must be in [0, 255].</param>
		public static Color HSBToRGB(double h, double s, double b, int a = 255)
		{
			h = Math.Max(0, Math.Min(360, h));
			s = Math.Max(0, Math.Min(1, s));
			b = Math.Max(0, Math.Min(1, b));
			a = Math.Max(0, Math.Min(255, a));

			var r = 0.0;
			var g = 0.0;
			var bl = 0.0;

			if (Math.Abs(s) < Tolerance)
				r = g = bl = b;
			else
			{
				// the argb wheel consists of 6 sectors. Figure out which sector
				// you're in.
				var sectorPos = h / 60;
				var sectorNumber = (int)Math.Floor(sectorPos);
				// get the fractional part of the sector
				var fractionalSector = sectorPos - sectorNumber;

				// calculate values for the three axes of the argb.
				var p = b * (1 - s);
				var q = b * (1 - (s * fractionalSector));
				var t = b * (1 - (s * (1 - fractionalSector)));

				// assign the fractional colors to r, g, and b based on the sector
				// the angle is in.
				switch (sectorNumber)
				{
					case 0:
						r = b;
						g = t;
						bl = p;
						break;
					case 1:
						r = q;
						g = b;
						bl = p;
						break;
					case 2:
						r = p;
						g = b;
						bl = t;
						break;
					case 3:
						r = p;
						g = q;
						bl = b;
						break;
					case 4:
						r = t;
						g = p;
						bl = b;
						break;
					case 5:
						r = b;
						g = p;
						bl = q;
						break;
				}
			}

			return Color.FromArgb(
				(byte)a,
				(byte)Math.Max(0, Math.Min(255, Convert.ToInt32(double.Parse($"{r * 255:0.00}")))),
				(byte)Math.Max(0, Math.Min(255, Convert.ToInt32(double.Parse($"{g * 255:0.00}")))),
				(byte)Math.Max(0, Math.Min(255, Convert.ToInt32(double.Parse($"{bl * 250:0.00}")))));
		}


		/// <summary>
		/// Multiplies the Color's Luminance or Brightness by the argument;
		/// and optionally specifies the output Alpha.
		/// </summary>
		/// <param name="color">The color to transform.</param>
		/// <param name="brightnessTransform">The transformation multiplier.</param>
		/// <param name="outputAlpha">Can optionally specify the Alpha to directly
		/// set on the output. If null, then the input <paramref name="color"/>
		/// Alpha is used.</param>
		public static Color TransformBrightness(Color color, double brightnessTransform, byte? outputAlpha = null)
		{
			var hsl = RGBToHSL(color);
			if (Math.Abs(hsl[2]) < Tolerance  && brightnessTransform > 1)
				hsl[2] = brightnessTransform - 1;
			else
				hsl[2] *= brightnessTransform;
			return HSLToRGB(hsl[0], hsl[1], hsl[2], outputAlpha ?? color.A);
		}


		/// <summary>
		/// Multiplies the Color's Saturation, and Luminance by the argument;
		/// and optionally specifies the output Alpha.
		/// </summary>
		/// <param name="color">The color to transform.</param>
		/// <param name="saturationTransform">The transformation multiplier.</param>
		/// <param name="brightnessTransform">The transformation multiplier.</param>
		/// <param name="outputAlpha">Can optionally specify the Alpha to directly
		/// set on the output. If null, then the input <paramref name="color"/>
		/// Alpha is used.</param>
		public static Color TransformSaturationAndBrightness(Color color, double saturationTransform, double brightnessTransform, byte? outputAlpha = null)
		{
			var hsl = RGBToHSL(color);
			if ((Math.Abs(hsl[1]) < Tolerance)
					&& (saturationTransform > 1))
				hsl[1] = saturationTransform - 1;
			else
				hsl[1] *= saturationTransform;
			if ((Math.Abs(hsl[2]) < Tolerance)
					&& (brightnessTransform > 1))
				hsl[2] = brightnessTransform - 1;
			else
				hsl[2] *= brightnessTransform;
			return HSLToRGB(hsl[0], hsl[1], hsl[2], outputAlpha ?? color.A);
		}


		/// <summary>
		/// Creates a new Color by combining R, G, and B from each Color, scaled by the Color's Alpha.
		/// The R, G, B of each Color is scaled by the Color's Alpha. The R, G, B of both results is
		/// then added together and divided by 2. The valuea are limited to [0, 255].
		/// The Alpha of the output Color is specified; and is also limited to [0, 255]
		/// (does not raise exceptions).
		/// </summary>
		/// <param name="color1">Combined by scaling RGB by the A.</param>
		/// <param name="color2">Combined by scaling RGB by the A.</param>
		/// <param name="outputAlpha">The Alpha of the output Color.</param>
		public static Color AlphaCombine(Color color1, Color color2, byte outputAlpha)
		{
			var a1 = color1.A / 255;
			var a2 = color2.A / 255;
			return Color.FromArgb(
					outputAlpha,
					(byte)Math.Max(0, Math.Min(255, ((color1.R * a1) + (color2.R * a2)) * 0.5)),
					(byte)Math.Max(0, Math.Min(255, ((color1.G * a1) + (color2.G * a2)) * 0.5)),
					(byte)Math.Max(0, Math.Min(255, ((color1.B * a1) + (color2.B * a2)) * 0.5)));
		}
	}
}
