using System.Globalization;

namespace ManagedCode.Vizerunok.Color;

internal readonly record struct Lab(double L, double A, double B)
{
    internal double Distance(Lab other)
    {
        static double Square(double x) => x * x;
        return Math.Sqrt(Square(L - other.L) + Square(A - other.A) + Square(B - other.B));
    }

    // Fix the OKLCH hue. Reduce chroma only as far as the sRGB gamut requires.
    internal string At(double lightness, double chromaScale = 1) => At(lightness, out _, chromaScale);

    internal string At(double lightness, out bool reducedChroma, double chromaScale = 1)
    {
        var low = 0d;
        var high = chromaScale;
        reducedChroma = false;
        var rgb = Linear(lightness, 0, 0);
        for (var i = 0; i < 16; i++)
        {
            var scale = i == 0 ? high : (low + high) / 2;
            var test = Linear(lightness, A * scale, B * scale);
            if (test is ( >= 0 and <= 1, >= 0 and <= 1, >= 0 and <= 1))
            {
                rgb = test;
                if (i == 0) break;
                low = scale;
            }
            else
            {
                reducedChroma = true;
                high = scale;
            }
        }

        static int Encode(double x) => (int)Math.Round(255 * (x <= 0.0031308 ? 12.92 * x : 1.055 * Math.Pow(x, 1 / 2.4) - 0.055));
        return string.Create(CultureInfo.InvariantCulture, $"#{Encode(rgb.R):x2}{Encode(rgb.G):x2}{Encode(rgb.B):x2}");
    }

    private static (double R, double G, double B) Linear(double light, double a, double b)
    {
        static double Cube(double x) => x * x * x;
        var l = Cube(light + 0.3963377774 * a + 0.2158037573 * b);
        var m = Cube(light - 0.1055613458 * a - 0.0638541728 * b);
        var s = Cube(light - 0.0894841775 * a - 1.291485548 * b);
        return (4.0767416621 * l - 3.3077115913 * m + 0.2309699292 * s,
            -1.2684380046 * l + 2.6097574011 * m - 0.3413193965 * s,
            -0.0041960863 * l - 0.7034186147 * m + 1.707614701 * s);
    }
}

internal readonly record struct Sample(double Luminance, Lab Lab)
{
    internal double Contrast(Sample other) =>
        (Math.Max(Luminance, other.Luminance) + 0.05) / (Math.Min(Luminance, other.Luminance) + 0.05);

    internal static Sample From(double red, double green, double blue)
    {
        var r = Math.Clamp(red, 0, 1);
        var g = Math.Clamp(green, 0, 1);
        var b = Math.Clamp(blue, 0, 1);
        var l = Math.Cbrt(0.4122214708 * r + 0.5363325363 * g + 0.0514459929 * b);
        var m = Math.Cbrt(0.2119034982 * r + 0.6806995451 * g + 0.1073969566 * b);
        var s = Math.Cbrt(0.0883024619 * r + 0.2817188376 * g + 0.6299787005 * b);
        return new(0.2126 * r + 0.7152 * g + 0.0722 * b, new(
            0.2104542553 * l + 0.793617785 * m - 0.0040720468 * s,
            1.9779984951 * l - 2.428592205 * m + 0.4505937099 * s,
            0.0259040371 * l + 0.7827717662 * m - 0.808675766 * s));
    }
}

internal sealed class Swatch
{
    internal string Hex { get; }
    internal Sample[] Views { get; }

    internal double MinimumContrast(Swatch other)
    {
        var contrast = double.PositiveInfinity;
        for (var i = 0; i < Views.Length; i++)
            contrast = Math.Min(contrast, Views[i].Contrast(other.Views[i]));
        return contrast;
    }

    internal bool SeparateFrom(ReadOnlySpan<Swatch> neighbors, double minimum = AccessibilityReport.MinimumColorDifference)
    {
        foreach (var other in neighbors)
            for (var i = 0; i < Views.Length; i++)
                if (Views[i].Lab.Distance(other.Views[i].Lab) < minimum) return false;
        return true;
    }

    internal Swatch(string hex)
    {
        Hex = hex;
        double Channel(int offset)
        {
            var x = int.Parse(hex.AsSpan(offset, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255d;
            return x <= 0.04045 ? x / 12.92 : Math.Pow((x + 0.055) / 1.055, 2.4);
        }

        var (r, g, b) = (Channel(1), Channel(3), Channel(5));
        var full = Sample.From(r, g, b);
        var y = full.Luminance;
        // Machado, Oliveira and Fernandes (2009), severity 1, in linear RGB.
        Views =
        [
            full,
            Sample.From(0.152286*r + 1.052583*g - 0.204868*b, 0.114503*r + 0.786281*g + 0.099216*b, -0.003882*r - 0.048116*g + 1.051998*b),
            Sample.From(0.367322*r + 0.860646*g - 0.227968*b, 0.280085*r + 0.672501*g + 0.047413*b, -0.011820*r + 0.042940*g + 0.968881*b),
            Sample.From(1.255528*r - 0.076749*g - 0.178779*b, -0.078411*r + 0.930809*g + 0.147602*b, 0.004733*r + 0.691367*g + 0.303900*b),
            Sample.From(y, y, y),
        ];
    }
}
