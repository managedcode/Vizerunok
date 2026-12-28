using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using ManagedCode.Vizerunok.Color;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok.Tests;

public sealed class LetterTests
{
    private const string Alphabet = "АБВГҐДЕЄЖЗИІЇЙКЛМНОПРСТУФХЦЧШЩЬЮЯ";

    [Test]
    public async Task TheAlphabetMatchesTheThirtyThreeMirroredRosettes()
    {
        var letters = Alphabet.Chunk(11).SelectMany(chunk => PatternGenerator.Generate(new string(chunk)).Letters).ToArray();
        await Assert.That(letters.Select(l => l.Sign).Distinct(StringComparer.Ordinal).Count()).IsEqualTo(33);
        // Fingerprint of the 33 reference grids, row-major, in alphabet order.
        var cells = Encoding.ASCII.GetBytes(string.Concat(letters.Select(l => l.Sign)));
        await Assert.That(Convert.ToHexStringLower(SHA256.HashData(cells)))
            .IsEqualTo("eef1bfde9b3b6d33375d6d64386685442c7ca297a5ba33daff06a4f2261d2e16");
        for (var i = 0; i < letters.Length; i++)
        {
            var letter = letters[i];
            await Assert.That(letter.Letter).IsEqualTo(Alphabet[i]);
            await Assert.That(letter.Number).IsEqualTo(i + 1);
            await Assert.That(letter.IsVowel).IsEqualTo("АЕЄИІЇОУЮЯ".Contains(Alphabet[i]));
            var grid = letter.Sign;
            await Assert.That(grid.Length).IsEqualTo(81);
            await Assert.That(HookedArms.Match(grid.Select(c => "@" + c).ToList(), 9)).IsFalse();
            // The vertical and diagonal mirrors generate all eight symmetries.
            for (var y = 0; y < 9; y++)
                for (var x = 0; x < 9; x++)
                    if (grid[y * 9 + x] != grid[y * 9 + 8 - x] || grid[y * 9 + x] != grid[x * 9 + y])
                        throw new InvalidOperationException($"Broken mirror in {letter.Letter} at {x},{y}.");
        }
    }

    [Test]
    public async Task TheSpellingSurvivesButOnlyTheSignsDetermineTheCloth()
    {
        var ks = PatternGenerator.Generate("КС");
        await Assert.That(ks.Options.Scheme).IsEqualTo(PatternScheme.Letters);
        await Assert.That(ks.Svg).IsEqualTo(PatternGenerator.Generate("КС").Svg);
        await Assert.That(ks.Svg).IsEqualTo(PatternGenerator.Generate("ks").Svg);
        await Assert.That(ks.Svg).IsNotEqualTo(PatternGenerator.Generate("СК").Svg);
        await Assert.That(ks.Svg).IsNotEqualTo(PatternGenerator.Generate("КТ").Svg);
        await Assert.That(ks.Explain()).Contains("37");
        await Assert.That(PatternGenerator.Generate("Óksana").Svg).IsEqualTo(PatternGenerator.Generate("Оксана").Svg);
        var sounds = PatternGenerator.Generate("Shch.zgh.zh.kh.ts.ch.sh.ya.ia.yu.iu.ye.ie.yi");
        await Assert.That(string.Concat(sounds.Letters.Select(l => l.Letter))).IsEqualTo("ЩЗГЖХЦЧШЯЯЮЮЄЄЇ");
        await Assert.That(sounds.Letters[0].Typed).IsEqualTo("Shch");
        var special = PatternGenerator.Generate("Łøß ыэёъў І\u0308и\u0306");
        await Assert.That(string.Concat(special.Letters.Select(l => l.Letter))).IsEqualTo("ЛОССИЕЄЬВЇЙ");
        await Assert.That(special.Letters[^2].Typed).IsEqualTo("І\u0308");
        var mixed = PatternGenerator.Generate("ش林𐐨-7 0’ʼ");
        var runes = "ش林𐐨".EnumerateRunes().ToArray();
        for (var i = 0; i < runes.Length; i++)
            await Assert.That(mixed.Letters[i].Number).IsEqualTo(runes[i].Value % 33 + 1);
        await Assert.That(mixed.Letters.Where(s => s.IsDigit).Select(s => s.Number).SequenceEqual([8, 1])).IsTrue();
        await Assert.That(mixed.Letters.Count(s => s.Letter is null)).IsEqualTo(2);
        var emoji = PatternGenerator.Generate("👩🏽‍💻");
        await Assert.That(emoji.Letters.Count).IsEqualTo(3);
        await Assert.That(emoji.Svg).IsEqualTo(PatternGenerator.Generate("👩🏽‍💻").Svg);
        var longName = PatternGenerator.Generate(Alphabet);
        await Assert.That(string.Concat(longName.Letters.Select(l => l.Letter))).IsEqualTo(Alphabet);
        await Assert.That(longName.Svg).IsNotEqualTo(PatternGenerator.Generate(Alphabet[..16]).Svg);
        await Assert.That(longName.Explain()).Contains("Я (33)").And.Contains("рядок за рядком");
        await Assert.That(longName.Explain(PatternLanguage.English)).Contains("Ya (33)").And.Contains("line by line");
        var unsafeName = PatternGenerator.Generate("<script>alert('КС')</script>");
        await Assert.That(unsafeName.Svg).DoesNotContain("script");
        await Assert.That(XElement.Parse(unsafeName.Svg).Value).IsEmpty();
    }

    [Test]
    public async Task TheFirstEligibleRegionOrLetterAndTheSumChooseTheBorder()
    {
        var pool = Schools.All.Where(s => s.Group == PatternGroup.Historical).OrderBy(s => s.Key, StringComparer.Ordinal).ToArray();
        // Loading validates every spelling (including everywhere), source URL and ISO code.
        await Assert.That(NameRegions.Names).IsNotEmpty();
        await Assert.That(OblastCodes.From("місто Київ, Київська та Івано-Франківська")
            .SequenceEqual(["UA-30", "UA-32", "UA-26"])).IsTrue();
        var checkedRegions = new HashSet<string>(StringComparer.Ordinal);
        foreach (var (key, entry) in NameRegions.Names)
        {
            var code = entry.Oblasts.FirstOrDefault(o => pool.Any(s => s.Oblasts.Contains(o)));
            var spelling = key.ToUpperInvariant() + "\u0301";
            await Assert.That(Lettering.Fold(spelling)).IsEqualTo(key);
            if (code is null || !checkedRegions.Add(code)) continue;
            var pattern = PatternGenerator.Generate(spelling);
            var home = pattern.Homeland!;
            await Assert.That(home.Oblast).IsEqualTo(code);
            await Assert.That(home.Source!.Scheme).IsEqualTo("https");
            await Assert.That(home.Source).IsEqualTo(entry.Source);
            foreach (var language in Enum.GetValues<PatternLanguage>())
                await Assert.That(pattern.Explain(language)).Contains(entry.Why.In(language)).And.Contains(entry.Source.OriginalString);
            CheckChoice(pattern, pool.Where(s => s.Oblasts.Contains(code)).ToArray());
        }
        var initials = pool.Select(s => s.Title.Ukrainian[0]).Intersect(Alphabet).ToArray();
        var missing = Alphabet.Except(initials).FirstOrDefault();
        foreach (var initial in initials)
        {
            var prefix = missing == default ? "" : missing.ToString();
            var pattern = PatternGenerator.Generate($"{prefix}{initial}-2");
            await Assert.That(pattern.Homeland!.Letter).IsEqualTo(initial);
            await Assert.That(pattern.Homeland.Source).IsNull();
            CheckChoice(pattern, pool.Where(s => s.Title.Ukrainian[0] == initial).ToArray());
        }
        CheckChoice(PatternGenerator.Generate("123"), pool);

        static void CheckChoice(Pattern pattern, School[] candidates)
        {
            var sum = pattern.Letters.Sum(s => s.Number);
            if (pattern.Homeland!.Candidates != candidates.Length || pattern.School != candidates[(sum - 1) % candidates.Length])
                throw new InvalidOperationException($"Wrong school for {pattern.Name}");
            var school = pattern.School;
            var all = Enumerable.Range(1, school.Motifs.Count).ToArray();
            var rows = all.Where(i => Scene.Mask(Abstract.Tile(school, i - 1, 0, 0)).Horizontal).ToArray();
            if (rows.Length == 0) rows = all;
            if (pattern.Motifs.Single().Number != rows[(sum - 1) % rows.Length])
                throw new InvalidOperationException($"Wrong border for {pattern.Name}");
        }
    }

    [Test]
    public async Task WholeNamesAndWholeBordersCloseOnEveryShape()
    {
        foreach (var shape in Enum.GetValues<PatternShape>())
        {
            for (var length = 1; length <= 24; length++)
            {
                var pattern = PatternGenerator.Generate(Alphabet[..length], new() { Shape = shape });
                await Assert.That(pattern.IsSeamless).IsTrue();
                CheckField(pattern);
            }
        }
        var pair = PatternGenerator.Generate("Оксана + Тарас");
        await Assert.That(pair.Svg).IsEqualTo(PatternGenerator.Generate("Oksana & Taras + Lada").Svg);
        await Assert.That(pair.Letters.Count(s => s.NameIndex == 1)).IsEqualTo(5);
        var single = PatternGenerator.Generate("Оксана");
        await Assert.That(pair.Motifs.Single()).IsEqualTo(single.Motifs.Single());
        await Assert.That(pair.Drawing.Palettes.Single().Colors.SequenceEqual(single.Drawing.Palettes.Single().Colors)).IsTrue();
        CheckField(pair);
        foreach (var names in new[] { "Анастасія + Ія", "Ія & Анастасія", "Соломія Крушельницька", "КС + Ія", "Олександра + Володимир" })
            foreach (var shape in Enum.GetValues<PatternShape>())
                CheckField(PatternGenerator.Generate(names, new() { Shape = shape }));
    }

    [Test]
    [Arguments(4, 4)]
    [Arguments(7, 7)]
    [Arguments(8, 4)]
    [Arguments(9, 5)]
    [Arguments(12, 4)]
    [Arguments(13, 7)]
    [Arguments(14, 7)]
    [Arguments(16, 4)]
    [Arguments(17, 6)]
    [Arguments(19, 5)]
    [Arguments(20, 5)]
    [Arguments(21, 7)]
    [Arguments(22, 6)]
    public async Task SquareCoversPreferExactBlocksAndThenTheLeastPadding(int length, int columns)
    {
        var pattern = PatternGenerator.Generate(Alphabet[..length], new() { Shape = PatternShape.Cover });
        await Assert.That(pattern.Drawing.LetterColumns).IsEqualTo(columns);
        await Assert.That(pattern.Letters.Count).IsEqualTo(length);
        await Assert.That(pattern.Lettering!.Sum).IsEqualTo(length * (length + 1) / 2);
    }

    [Test]
    public async Task PairedNamesHaveIndependentLinesAndTheStoryShowsTheirPadding()
    {
        var pair = PatternGenerator.Generate("Анастасія + Ія", new() { Shape = PatternShape.Cover });
        await Assert.That(pair.Drawing.LetterColumns).IsEqualTo(5);
        var uk = pair.Explain();
        await Assert.That(uk).Contains("Т (23)\nА (1) · С (22) · І (12) · Я (33) · ✚");
        await Assert.That(uk).Contains("І (12) · Я (33) · ✚ · ✚ · ✚");
        var en = pair.Explain(PatternLanguage.English);
        await Assert.That(en).Contains("top left").And.Contains("first staggered row").And.Contains("I (12) · Ya (33) · ✚ · ✚ · ✚");
        await Assert.That(pair.Letters.Any(s => s.Letter is null)).IsFalse();
        await Assert.That(PatternGenerator.Generate("Оксана + Тарас").Drawing.LetterColumns).IsEqualTo(6);
    }

    [Test]
    public async Task CrossingsAndTipsLeaveOneFreeStitchAroundEveryLetter()
    {
        var pattern = PatternGenerator.Generate(Alphabet, new() { School = "volyn", Scheme = PatternScheme.Letters });
        var root = XElement.Parse(pattern.Svg);
        var cells = root.Element(root.Name.Namespace + "defs")!.Elements().ToArray();
        var grid = Stitches("gridCell").Concat(Stitches("betweenCell"))
            .ToDictionary(s => (s.Point.X, (s.Point.Y + 20) % 20), s => s.Fill);
        var colors = pattern.Drawing.Palettes[0].Colors;
        var ends = Stitches("endsCell").ToArray();
        await Assert.That(ends.All(s => s.Point.Y is >= -2 and <= 3)).IsTrue();
        foreach (var (x, y) in new[] { (5, 10), (15, 0) })
        {
            foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                for (var i = -1; i <= 1; i++)
                {
                    var r = i == 0 ? 7 : 6;
                    await Assert.That(At(x + dx * r + dy * i, y + dy * r + dx * i)).IsNotNull();
                }
            }

            // The crossing ten stitches to the right is a five-wide hollow diamond with a heart.
            for (var i = -2; i <= 2; i++)
                for (var j = -2; j <= 2; j++)
                    if (Math.Abs(i) + Math.Abs(j) is 0 or 2)
                        await Assert.That(At(x + 10 + i, y + j)).IsEqualTo(colors[3]);

            foreach (var sign in pattern.Letters)
                for (var i = 0; i < sign.Sign.Length; i++)
                    if (sign.Sign[i] != '0')
                        for (var dx = -1; dx <= 1; dx++)
                            for (var dy = -1; dy <= 1; dy++)
                                if (At(x + i % 9 - 4 + dx, y + i / 9 - 4 + dy) is not null)
                                    throw new InvalidOperationException($"Lattice touches {sign.Letter}.");
        }

        string? At(int x, int y) => grid.GetValueOrDefault(((x + 20) % 20, (y + 20) % 20));

        IEnumerable<((int X, int Y) Point, string Fill)> Stitches(string id)
        {
            var cell = cells.Single(e => e.Attribute("id")!.Value.EndsWith(id, StringComparison.Ordinal));
            foreach (var path in cell.Elements())
            {
                foreach (var move in path.Attribute("d")!.Value.Split('M', StringSplitOptions.RemoveEmptyEntries))
                {
                    var xy = move[..move.IndexOf('h', StringComparison.Ordinal)].Split(' ');
                    yield return ((int.Parse(xy[0], CultureInfo.InvariantCulture), int.Parse(xy[1], CultureInfo.InvariantCulture)),
                        path.Attribute("fill")!.Value);
                }
            }
        }
    }

    private static void CheckField(Pattern pattern)
    {
        var root = XElement.Parse(pattern.Svg);
        var ns = root.Name.Namespace;
        var width = (int)double.Parse(root.Attribute("viewBox")!.Value.Split(' ')[2], CultureInfo.InvariantCulture);
        var height = pattern.Options.Shape == PatternShape.Cover ? 72 : 24;
        var field = root.Elements(ns + "g").Single(g => g.Attribute("transform") is not null);
        var defs = root.Element(ns + "defs")!.Elements().ToDictionary(g => "#" + g.Attribute("id")!.Value, StringComparer.Ordinal);
        var border = root.Elements(ns + "use").ToArray();
        var size = height / 5d;
        if (border.Length * size != width * 2) throw new InvalidOperationException("Incomplete border.");
        for (var i = 0; i < border.Length; i++)
        {
            var (x, y, scale, _) = Transform(border[i]);
            Near(x, (i / 2 + 0.5) * size);
            Near(y, i % 2 == 0 ? size / 2 : height - size / 2);
            Near(scale * 24, size);
            if (border[i].Attribute("href")!.Value != border[0].Attribute("href")!.Value)
                throw new InvalidOperationException("Mismatched top and bottom tiles.");
        }

        var (_, margin, dx, dy) = Transform(field);
        Near(margin, size);
        var rows = field.Elements(ns + "use").Where(e => Ref(e).Contains("first", StringComparison.Ordinal) ||
            Ref(e).Contains("second", StringComparison.Ordinal)).ToArray();
        Near(((rows.Length + 1) * 10 + 7) * dy + 2 * size, height);
        var columns = pattern.Drawing.LetterColumns;
        var names = pattern.Letters.GroupBy(l => l.NameIndex).Select(group => group.ToArray()).ToArray();
        for (var i = 0; i < rows.Length; i++)
        {
            var row = rows[i];
            var staggered = i % 2 == 1;
            Near((double)row.Attribute("y")!, 13 + 10 * i);
            var expected = names[i % names.Length];
            var lines = (expected.Length + columns - 1) / columns;
            var shifted = staggered && names.Length == 1;
            var line = (i / 2 + (shifted ? lines / 2 : 0)) % lines;
            var shift = shifted && expected.Length <= 7 ? columns / 2 : 0;
            var signs = defs[Ref(row)].Elements(ns + "use").ToArray();
            Near(signs.Length * 20 * dx, width);
            var aspect = width / height;
            var (least, most) = aspect == 1 ? (4, 7) : (10 * aspect / 3, 14 * aspect / 3);
            if (signs.Length % columns != 0 || signs.Length < least || signs.Length > most)
                throw new InvalidOperationException($"Bad repeat width for {pattern.Name}.");
            if ((rows.Length + (staggered ? 0 : 1)) / 2 < lines && (!staggered || names.Length == 2))
                throw new InvalidOperationException($"Missing a line of {pattern.Name}.");
            for (var j = 0; j < signs.Length; j++)
            {
                Near((double)signs[j].Attribute("x")!, 5 + 10 * (i % 2) + 20 * j);
                var index = line * columns + (j + shift) % columns;
                var sign = index < expected.Length ? expected[index].Sign : Rosettes.Cross;
                var stamp = defs[Ref(signs[j])];
                var paths = string.Concat(stamp.Elements().Attributes("d").Select(a => a.Value));
                var cells = string.Concat("12".SelectMany(role => Enumerable.Range(0, 81).Where(k => sign[k] == role)
                    .Select(k => FormattableString.Invariant($"M{k % 9} {k / 9}h1v1h-1z"))));
                if (paths != cells) throw new InvalidOperationException($"Wrong stitches for {pattern.Name} at {j},{i}.");
            }
        }

        static string Ref(XElement element) => element.Attribute("href")!.Value;
        static (double X, double Y, double Dx, double Dy) Transform(XElement element)
        {
            var values = element.Attribute("transform")!.Value.Split([' ', '(', ')'], StringSplitOptions.RemoveEmptyEntries)
                .Where(s => s is not ("translate" or "scale")).Select(s => double.Parse(s, CultureInfo.InvariantCulture)).ToArray();
            return (values[0], values[1], values[2], values[^1]);
        }
        static void Near(double a, double b)
        {
            if (Math.Abs(a - b) > 1e-8) throw new InvalidOperationException($"Open joint at {a}, expected {b}.");
        }
    }

    [Test]
    public async Task ExplicitSchoolsKeepTheirLayoutsAndAllThreadsAreChecked()
    {
        var schools = Schools.All.Take(2).Select(s => s.Key).ToArray();
        var chosen = new PatternOptions { Schools = schools };
        await Assert.That(PatternGenerator.Generate("КС", chosen).Letters).IsEmpty();
        foreach (var mix in Enum.GetValues<PatternMix>())
            await Assert.That(PatternGenerator.Generate("КС", new() { Mix = mix }).Letters).IsEmpty();
        await Assert.That(PatternGenerator.Generate("КС", new() { Invent = true }).Letters).IsEmpty();
        foreach (var theme in Enum.GetValues<PatternTheme>())
        {
            var pattern = PatternGenerator.Generate("К А-7", chosen with { Theme = theme, Scheme = PatternScheme.Letters });
            await Assert.That(pattern.School.Key).IsEqualTo(schools[0]);
            await Assert.That(pattern.Motifs.Single().School).IsEqualTo(pattern.School);
            await Assert.That(pattern.Homeland).IsNull();
            await Assert.That(pattern.Accessibility.Passes).IsTrue();
            var colors = pattern.Drawing.Palettes.Single().Colors.Distinct(StringComparer.Ordinal).Select(c => new Swatch(c)).ToArray();
            for (var i = 1; i < colors.Length; i++)
            {
                await Assert.That(colors[i].MinimumContrast(colors[0])).IsGreaterThanOrEqualTo(3);
                await Assert.That(colors[i].SeparateFrom(colors.AsSpan(0, i))).IsTrue();
            }
        }
    }
}
