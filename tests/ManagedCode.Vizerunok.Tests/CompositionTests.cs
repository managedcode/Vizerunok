using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using ManagedCode.Vizerunok.Color;
using ManagedCode.Vizerunok.Drawing;
using static ManagedCode.Vizerunok.PatternScheme;

namespace ManagedCode.Vizerunok.Tests;

public sealed class CompositionTests
{
    private static readonly int[] Grids = [1, 2, 3, 4, 6, 8];

    [Test]
    public async Task EverySchoolPlanFillsTheCoverAndReportsTheDrawnMotifs()
    {
        var count = 0;
        foreach (var school in Schools.All)
        {
            foreach (var style in Enum.GetValues<PatternStyle>())
            {
                var tile = PatternGenerator.Generate("Лада", new() { School = school.Key, Style = style });
                var main = Design.Choose(school, NameKey.Normalize("Лада"), false).Main;
                await Assert.That(tile.Motifs.Single()).IsEqualTo(new DrawnMotif(school, main + 1));
                await Assert.That(tile.Options.Scheme).IsNull();
            }

            foreach (var scheme in school.Schemes)
            {
                foreach (var grid in Grids)
                {
                    for (var variety = 1; variety <= 4; variety++)
                    {
                        var options = new PatternOptions
                        {
                            School = school.Key,
                            Shape = PatternShape.Cover,
                            Scheme = scheme,
                            Grid = grid,
                            Variety = variety,
                            Style = (PatternStyle)(count % 2),
                            Theme = (PatternTheme)(count % Enum.GetValues<PatternTheme>().Length),
                        };
                        var pattern = PatternGenerator.Generate("Олена", options);
                        CheckDrawing(pattern);
                        if (!pattern.Accessibility.Passes || pattern.Accessibility.Results.Count != 5 ||
                            grid >= 6 && pattern.Drawing.Palettes.Single().Colors.Distinct().Count() > 3)
                            throw new InvalidOperationException($"Failed colour check for {options}");
                        count++;
                    }
                }
            }
        }
        await Assert.That(count).IsGreaterThan(0);
    }

    [Test]
    public async Task UsedFormsJoinOnBothAxes()
    {
        const int N = Contacts.Mask.N;
        var checkedForms = 0;
        foreach (var school in Schools.All)
        {
            for (var number = 1; number <= school.Motifs.Count; number++)
            {
                foreach (var style in Enum.GetValues<PatternStyle>())
                {
                    var motif = new DrawnMotif(school, number);
                    var settings = new PatternOptions { Style = style };
                    var forms = new[] { 8, 4, 3 }.Select(size => TileJoints.Tile(motif, settings, size).Body);
                    foreach (var body in forms.Distinct(StringComparer.Ordinal))
                    {
                        var mask = Contacts.Rasterize(body);
                        for (var i = 0; i < N; i++)
                        {
                            if (!mask.Meets(i, vertical: true) || !mask.Meets(i, vertical: false))
                                throw new InvalidOperationException($"Open joint at {i} on {school.Key}/{number} in {style}.");
                        }
                        // The bars over a joint repeat the drawing. One that sticks out shows as a tooth on every line.
                        var bars = Contacts.Rasterize(TileJoints.Overlap(mask.Read(), 0.375));
                        for (var i = 0; i < mask.Pixels.Length; i++)
                        {
                            if (bars.Pixels[i] != 0 && !IsNear(mask, i % N, i / N, bars.Pixels[i]))
                                throw new InvalidOperationException($"A joint sticks out of {school.Key}/{number} in {style} at {i % N}, {i / N}.");
                        }
                        checkedForms++;
                    }
                }
            }
        }
        await Assert.That(checkedForms).IsGreaterThanOrEqualTo(2 * Schools.All.Sum(s => s.Motifs.Count));
    }

    private static bool IsNear(Contacts.Mask mask, int x, int y, byte paint)
    {
        for (var row = Math.Max(0, y - 1); row <= Math.Min(Contacts.Mask.N - 1, y + 1); row++)
        {
            for (var column = Math.Max(0, x - 1); column <= Math.Min(Contacts.Mask.N - 1, x + 1); column++)
            {
                if (mask[column, row] == paint)
                    return true;
            }
        }
        return false;
    }

    [Test]
    public async Task RepeatsAndBandsCloseAcrossTwoByTwoCopies()
    {
        foreach (var shape in Enum.GetValues<PatternShape>())
        {
            foreach (var grid in Grids)
            {
                foreach (var arrangement in Enum.GetValues<PatternArrangement>())
                {
                    if (grid % 2 == 1 && arrangement != PatternArrangement.Straight) continue;
                    var options = new PatternOptions { School = "boiko", Shape = shape, Grid = grid, Variety = 3, Arrangement = arrangement };
                    var repeat = PatternGenerator.Generate("Лада", options);
                    CheckDrawing(repeat, copies: 2);
                    await Assert.That(repeat.Options.Scheme).IsEqualTo(Repeat);
                }
                if (grid == 1) continue;
                foreach (var variety in new[] { 1, 2, 3, 4 })
                {
                    var bands = PatternGenerator.Generate("Лада", new()
                    {
                        School = "petrykivka",
                        Scheme = Bands,
                        Shape = shape,
                        Grid = grid,
                        Variety = variety,
                    });
                    CheckDrawing(bands, copies: 2);
                    await Assert.That(bands.Motifs.Count).IsEqualTo(variety);
                }
            }
        }
    }

    // Read the emitted transforms, including clipped brick halves. There are
    // six lattice steps per unit so that thirds and half cells stay exact.
    internal static void CheckDrawing(Pattern pattern, int copies = 1)
    {
        var root = XElement.Parse(pattern.Svg);
        var ns = root.Name.Namespace;
        var options = pattern.Options;
        var unit = options.Shape == PatternShape.Cover ? 3 : 1;
        var width = options.Shape switch { PatternShape.Card => 72, PatternShape.Strip => 432, _ => 24 };
        var stamps = root.Descendants(ns + "g").ToDictionary(g => "#" + g.Attribute("id")!.Value, StringComparer.Ordinal);
        var paths = stamps.Where(kv => kv.Value.Attribute("data-trim") is null)
            .ToDictionary(kv => kv.Key, kv => Paths(kv.Value), StringComparer.Ordinal);
        var seen = new HashSet<DrawnMotif>();
        var identified = new Dictionary<(string Id, int Size), DrawnMotif>();
        var cells = new List<(int X, int Y, int Size, string Id, bool Flip)>();
        foreach (var use in root.Elements(ns + "use"))
        {
            var id = use.Attribute("href")!.Value;
            if (!paths.TryGetValue(id, out var stamp)) continue;
            var transform = use.Attribute("transform")!.Value;
            var position = transform["translate(".Length..].Split(')')[0].Split(' ');
            var scale = transform.Contains("scale(", StringComparison.Ordinal)
                ? double.Parse(transform.Split("scale(")[1].Split(' ', ')')[0], CultureInfo.InvariantCulture) : 1;
            var x = double.Parse(position[0], CultureInfo.InvariantCulture) / unit;
            var y = double.Parse(position[1], CultureInfo.InvariantCulture) / unit;
            var size = 24 * Math.Abs(scale) / unit;
            var side = Steps(size);
            cells.Add((Steps(x - size / 2), Steps(y - size / 2), side, id, scale < 0));
            if (identified.ContainsKey((id, side))) continue;
            var motif = pattern.Motifs.FirstOrDefault(m =>
            {
                var (body, _) = TileJoints.Tile(m, options, side / 6d);
                return Paths(XElement.Parse($"<g>{body}</g>")) == stamp;
            }) ?? throw new InvalidOperationException($"Unknown stamp for {options}");
            if (motif.Motif != motif.School.Motifs[motif.Number - 1])
                throw new InvalidOperationException($"Wrong catalogue entry for {options}");
            seen.Add(motif);
            identified.Add((id, side), motif);
        }
        if (!seen.SetEquals(pattern.Motifs) || seen.Count != pattern.Motifs.Count)
            throw new InvalidOperationException($"Undrawn motif for {options}");

        var w = width * 6;
        const int H = 24 * 6;
        var stride = w * copies;
        var covered = new bool[stride * H * copies];
        for (var dy = 0; dy < H * copies; dy += H)
        {
            for (var dx = 0; dx < stride; dx += w)
            {
                foreach (var (x, y, size, id, flip) in cells)
                {
                    if (x < 0 && !cells.Contains((x + w, y, size, id, flip)) ||
                        x + size > w && !cells.Contains((x - w, y, size, id, flip)))
                        throw new InvalidOperationException($"Unmatched brick halves for {options}");
                    // Reunite a brick across the join, counting the whole tile just once.
                    if (dx > 0 && x < 0) continue;
                    var left = Math.Max(0, dx + x);
                    var right = Math.Min(stride, dx + x + size);
                    for (var row = dy + y; row < dy + y + size; row++)
                    {
                        var span = covered.AsSpan(row * stride + left, right - left);
                        if (span.Contains(true)) throw new InvalidOperationException($"Overlapping tiles for {options}");
                        span.Fill(true);
                    }
                }
            }
        }
        if (covered.Contains(false)) throw new InvalidOperationException($"Gap for {options}");

        if (options.Scheme == Repeat && width == 24)
        {
            // Half rails on the outside must meet their other halves. With
            // no rail the same row of ink has to arrive at the opposite edge.
            var rails = stamps.Values.SingleOrDefault(g => g.Attribute("data-trim") is not null);
            var d = rails?.Elements().Single().Attribute("d")?.Value;
            var mask = Contacts.Rasterize(d is null ? "" : $"<path fill=\"@1\" d=\"{d}\"/>");
            if (!mask.Read().Seamless) throw new InvalidOperationException($"Unpaired rails for {options}");
            var first = cells[0];
            var last = cells.First(c => c.Y + c.Size == H);
            var separated = options.Arrangement is PatternArrangement.Brick or PatternArrangement.Checkerboard ||
                first.Id != last.Id;
            if ((mask[Contacts.Mask.N / 3 + 1, 0] != 0) != separated)
                throw new InvalidOperationException($"Wrong rail across the repeat for {options}");
        }
        if (options.Scheme == Bands)
        {
            var top = cells.Where(c => c.Y == 0).Select(c => (c.X, c.Size, c.Id, c.Flip));
            var bottom = cells.Where(c => c.Y + c.Size == H).Select(c => (c.X, c.Size, c.Id, c.Flip));
            if (!top.SequenceEqual(bottom)) throw new InvalidOperationException($"Different outer bands for {options}");
        }

        static string Paths(XElement g) => string.Join('|', g.Elements().Attributes("d").Select(a => a.Value));

        static int Steps(double value)
        {
            var units = value * 6;
            if (Math.Abs(units - Math.Round(units)) > 1e-8) throw new InvalidOperationException($"Off grid at {value}");
            return (int)Math.Round(units);
        }
    }

    [Test]
    public async Task NamesChooseVariedReproducibleCoversFromTheSchoolsPlans()
    {
        var pictures = new HashSet<string>(StringComparer.Ordinal);
        var schemes = new HashSet<PatternScheme>();
        var cover = new PatternOptions { Shape = PatternShape.Cover, Invent = false };
        for (var i = 0; i < 500; i++)
        {
            var name = FormattableString.Invariant($"name-{i}");
            var pattern = PatternGenerator.Generate(name, cover);
            var scheme = pattern.Options.Scheme!.Value;
            schemes.Add(scheme);
            await Assert.That(pattern.School.Schemes.Contains(scheme)).IsTrue();
            await Assert.That(PatternGenerator.Generate(name, pattern.Options).Svg).IsEqualTo(pattern.Svg);
            // IDs include the name even when every visible path is identical.
            var start = pattern.Svg.IndexOf("id=\"", StringComparison.Ordinal) + 4;
            var svg = pattern.Svg.Replace(pattern.Svg.Substring(start, 17), "v", StringComparison.Ordinal);
            pictures.Add(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(svg))));
        }
        await Assert.That(pictures.Count).IsGreaterThanOrEqualTo(400);
        await Assert.That(schemes.SetEquals(Schools.All.SelectMany(s => s.Schemes))).IsTrue();
    }

    [Test]
    public async Task PlansRespectConstraintsAndExposeOnlyTheRolesThatFit()
    {
        foreach (var scheme in Enum.GetValues<PatternScheme>().Where(s => s != Letters))
        {
            var settings = new PatternOptions { Scheme = scheme, Calm = 0.75 };
            var calm = PatternGenerator.Generate("Ruta", settings);
            await Assert.That(calm.Options.Variety!.Value).IsLessThanOrEqualTo(2);
            var mix = settings with { Schools = ["petrykivka", "volyn", "kosiv"], Variety = 1 };
            var pattern = PatternGenerator.Generate("Ruta", mix);
            await Assert.That(pattern.Motifs.Select(m => m.School).SequenceEqual(pattern.Schools)).IsTrue();
            await Assert.That(pattern.Options.Variety).IsEqualTo(3);
            CheckDrawing(pattern);
        }
        foreach (var shape in new[] { PatternShape.Card, PatternShape.Strip })
        {
            var pattern = PatternGenerator.Generate("Ruta", new() { Shape = shape, School = "volyn" });
            await Assert.That(pattern.Options.Grid).IsEqualTo(2);
            await Assert.That(pattern.Options.Scheme).IsEqualTo(Bands);
        }
        var grid = PatternGenerator.Generate("Ruta", new() { Grid = 3, Variety = 2 });
        await Assert.That(grid.Options.Arrangement).IsEqualTo(PatternArrangement.Straight);
        var radial = PatternGenerator.Generate("Ruta", new() { Scheme = Radial, Grid = 1, Variety = 4 });
        await Assert.That(radial.Motifs.Count).IsEqualTo(3);
        var runner = PatternGenerator.Generate("Ruta", new() { Scheme = Axis, Grid = 4, Variety = 4 });
        await Assert.That(runner.Motifs.Count).IsEqualTo(3);
    }

    [Test]
    public async Task DirectionalBordersFollowTheSidesAndCentresUseTheSchoolsFocus()
    {
        foreach (var school in Schools.All)
        {
            foreach (var scheme in new[] { Medallion, Radial, Axis })
            {
                var pattern = PatternGenerator.Generate("Лада", new() { School = school.Key, Scheme = scheme, Variety = 3 });
                var main = pattern.Motifs[0].Number - 1;
                var side = pattern.Motifs[1].Number - 1;
                if (scheme != Axis)
                {
                    var focus = school.Art.Focus.GetValueOrDefault(scheme) ?? school.Art.Central;
                    if (focus.Length > 0) await Assert.That(focus.Contains(main)).IsTrue();
                }

                Contacts Edges(int index) => Scene.Mask(Abstract.Tile(school, index, 0, 0));
                var border = Edges(side);
                if (school.Art.Sharp.Any(i => i != main && Edges(i).Horizontal))
                    await Assert.That(border.Horizontal).IsTrue();
                var turns = XElement.Parse(pattern.Svg).Elements().Attributes("transform")
                    .Select(a => a.Value).Where(t => t.Contains("rotate(", StringComparison.Ordinal)).ToArray();
                var directional = border.Horizontal && !border.Vertical && school.Motifs[side].Subject == PatternSubject.Geometric;
                var expected = directional && scheme != Radial ? scheme == Axis && pattern.Options.Grid % 2 == 1 ? 8 : 12 : 0;
                await Assert.That(turns.Length).IsEqualTo(expected);
                if (expected > 0 && scheme == Medallion)
                {
                    foreach (var angle in new[] { "90", "180", "270" })
                        await Assert.That(turns.Count(t => t.Contains($"rotate({angle})", StringComparison.Ordinal))).IsEqualTo(4);
                }
            }
        }
    }

    [Test]
    public async Task RejectsIncompatibleStructures()
    {
        PatternOptions[] invalid =
        [
            new() { Grid = 5 }, new() { Grid = 0 }, new() { Variety = 0 }, new() { Variety = 6 }, new() { Styles = 1 }, new() { Styles = 6 },
            new() { Variation = -1 }, new() { Variation = 10000 },
            new() { Scheme = (PatternScheme)22 }, new() { Arrangement = (PatternArrangement)12 },
            new() { Grid = 1, Arrangement = PatternArrangement.Brick },
            new() { Grid = 3, Arrangement = PatternArrangement.Checkerboard },
            new() { Scheme = Axis, Arrangement = PatternArrangement.Straight },
            new() { Shape = PatternShape.Card, Scheme = Radial },
            new() { Shape = PatternShape.Strip, Scheme = Medallion },
            new() { Schools = ["volyn", "kots"], Grid = 1 },
            new() { Schools = ["volyn", "kots", "kosiv"], Grid = 2, Arrangement = PatternArrangement.Straight },
        ];
        foreach (var options in invalid)
            await Assert.That(() => PatternGenerator.Generate("Київ", options)).Throws<ArgumentException>();
        foreach (var scheme in new[] { Bands, Axis })
            foreach (var grid in new[] { 1, 3 })
                await Assert.That(PatternGenerator.Generate("A", new() { Scheme = scheme, Grid = grid }).IsSeamless).IsTrue();
    }
}
