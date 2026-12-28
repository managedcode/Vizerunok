using ManagedCode.Vizerunok.Color;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok;

/// <summary>Creates reusable, school-independent palettes from one sRGB color.</summary>
public static class PaletteGenerator
{
    private static readonly Cache<string, IReadOnlyList<GeneratedPalette>> Sets = new(128);
    private static readonly Swatch Black = new("#000000");
    private static readonly Swatch White = new("#ffffff");

    /// <summary>Lists all harmonies on light, dark and, when readable, primary grounds.</summary>
    /// <param name="color">An sRGB color in #RRGGBB form.</param>
    public static IReadOnlyList<GeneratedPalette> Generate(string color)
    {
        PatternGenerator.ValidateColor(color);
        return Sets.Get(color.ToLowerInvariant(), Build);
    }

    internal static GeneratedPalette Select(PatternOptions options) =>
        Generate(options.Color!).FirstOrDefault(p => p.Harmony == options.Harmony && p.Ground == (options.Ground ?? PaletteGround.Light))
            ?? throw new ArgumentException("This primary ground cannot support the required contrast.", nameof(options));

    private static IReadOnlyList<GeneratedPalette> Build(string hex)
    {
        var primary = new Swatch(hex);
        var lab = primary.Views[0].Lab;
        var palettes = new List<GeneratedPalette>(18);
        foreach (var ground in Enum.GetValues<PaletteGround>())
        {
            var paper = ground == PaletteGround.Primary ? primary :
                new Swatch(lab.At(ground == PaletteGround.Light ? 0.975 : 0.16, 0.12));
            // Give the brand the full range of the paper before changing any ink.
            if (ground != PaletteGround.Primary && primary.MinimumContrast(paper) < AccessibilityReport.MinimumShapeContrast)
                paper = ground == PaletteGround.Light ? White : Black;

            // Both the thread and the ceramic outline can carry the silhouette.
            // A mid-tone primary may have room for only one contrasting ink.
            var dark = paper.MinimumContrast(White) > paper.MinimumContrast(Black);
            var reducedChroma = false;
            var main = ground == PaletteGround.Primary
                ? Find(lab, dark ? 0.82 : 0.35, paper, [])
                : PrimaryInk(primary, paper, dark, out reducedChroma);
            if (main is null) continue;
            var outline = Find(lab with { A = lab.A * 0.4, B = lab.B * 0.4 },
                dark ? 0.97 : 0.18, paper, [main]);
            if (outline is null) continue;
            foreach (var harmony in Enum.GetValues<PaletteHarmony>())
            {
                var (second, accent) = Details(lab, harmony);
                // Gold and lime lose much of their chroma in the lower half of sRGB.
                var bright = second.B > 0.08 && second.A < 0.09;
                var a = Detail(second, bright ? 0.78 : dark ? 0.73 : 0.50, [paper, main, outline]);
                if (a is null) continue;
                // When a shade of the primary belongs in the details, try the
                // exact brand there even if it had to move as silhouette ink.
                var reuse = harmony is PaletteHarmony.Monochrome or PaletteHarmony.Complementary
                    && primary.SeparateFrom([paper, main, outline, a]);
                var b = reuse ? primary : Detail(accent, dark || bright ? 0.57 : 0.78, [paper, main, outline, a]);
                if (b is null) continue;
                palettes.Add(new(hex, harmony, ground, paper.Hex, main.Hex, a.Hex, b.Hex, outline.Hex)
                {
                    ReducedChroma = reducedChroma,
                });
            }
        }
        return palettes.AsReadOnly();
    }

    // Scan outwards on a 0.001 OKLCH lightness grid. Test the actual rounded
    // sRGB bytes, keeping hue fixed and compressing chroma only at the gamut edge.
    private static Swatch PrimaryInk(Swatch primary, Swatch paper, bool dark, out bool reducedChroma)
    {
        reducedChroma = false;
        if (primary.MinimumContrast(paper) >= AccessibilityReport.MinimumShapeContrast) return primary;
        var lab = primary.Views[0].Lab;
        for (var i = 1; i <= 1000; i++)
        {
            var l = Math.Clamp(lab.L + (dark ? i : -i) / 1000d, 0, 1);
            var ink = new Swatch(lab.At(l, out reducedChroma));
            if (ink.MinimumContrast(paper) >= AccessibilityReport.MinimumShapeContrast) return ink;
        }
        throw new InvalidOperationException("No contrasting primary ink.");
    }

    // Prefer a wider gap for fine details, but avoid pushing a bright accent
    // more than 0.15 away from its target just to get that extra margin.
    private static Swatch? Detail(Lab hue, double target, ReadOnlySpan<Swatch> neighbors) =>
        Find(hue, target, null, neighbors, 0.11, 30) ?? Find(hue, target, null, neighbors);

    // Test the complete contact graph, including pairs a particular motif might
    // never use. A fixed search order keeps the choice independent of the school.
    private static Swatch? Find(Lab hue, double target, Swatch? ground, ReadOnlySpan<Swatch> neighbors,
        double minimum = AccessibilityReport.MinimumColorDifference, int radius = 200)
    {
        for (var i = 0; i <= 2 * radius; i++)
        {
            var l = target + (i % 2 == 0 ? i / 2 : -(i + 1) / 2) / 200d;
            if (l is < 0 or > 1) continue;
            var candidate = new Swatch(hue.At(l));
            if (ground is not null && candidate.MinimumContrast(ground) < AccessibilityReport.MinimumShapeContrast) continue;
            if (candidate.SeparateFrom(neighbors, minimum)) return candidate;
        }
        return null;
    }

    private static (Lab Second, Lab Accent) Details(Lab lab, PaletteHarmony harmony)
    {
        // Rotate the OKLCH hue in the a,b plane. Keep near-grays quiet and
        // give a truly achromatic input a fixed blue axis for color harmonies.
        const double cos30 = 0.8660254037844386;
        var c = Math.Sqrt(lab.A * lab.A + lab.B * lab.B);
        var (x, y) = c < 0.0001 ? (0, -1) : (lab.A / c, lab.B / c);
        var chroma = Math.Clamp(c, 0.095, 0.175);
        Lab Rotate(double cos, double sin) => new(0, chroma * (x * cos - y * sin), chroma * (x * sin + y * cos));
        return harmony switch
        {
            PaletteHarmony.Monochrome => (lab, lab),
            PaletteHarmony.Analogous => (Rotate(cos30, -0.5), Rotate(cos30, 0.5)),
            PaletteHarmony.Complementary => (Rotate(-1, 0), lab),
            PaletteHarmony.SplitComplementary => (Rotate(-cos30, 0.5), Rotate(-cos30, -0.5)),
            PaletteHarmony.Triadic => (Rotate(-0.5, cos30), Rotate(-0.5, -cos30)),
            PaletteHarmony.WithNeutrals => (new(0, -0.006, -0.012), new(0, 0.006, 0.015)),
            _ => throw new ArgumentOutOfRangeException(nameof(harmony)),
        };
    }
}
