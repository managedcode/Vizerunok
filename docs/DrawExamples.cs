#:project ../src/ManagedCode.Vizerunok/ManagedCode.Vizerunok.csproj
#:property PublishAot=false

using System.Text;
using ManagedCode.Vizerunok;

Draw("en", PatternLanguage.English, ["Lviv", "Kyiv", "Odesa", "Kharkiv"]);
Draw("uk", PatternLanguage.Ukrainian, ["Київ", "Львів", "Одеса", "Харків"]);

void Draw(string folder, PatternLanguage language, string[] names)
{
    var output = Directory.CreateDirectory(Path.Combine("docs", "images", folder));
    foreach (var theme in Enum.GetValues<PatternTheme>())
    {
        Example("theme-" + theme.ToString().ToLowerInvariant(), new() { Shape = PatternShape.Card, Theme = theme });
    }
    foreach (var palette in PaletteGenerator.Generate("#195bbb").Where(p => p.Harmony == PaletteHarmony.Triadic))
    {
        Example("triadic-" + palette.Ground.ToString().ToLowerInvariant(), new()
        {
            School = "petrykivka",
            Shape = PatternShape.Card,
            Color = palette.Primary,
            Harmony = palette.Harmony,
            Ground = palette.Ground,
        });
    }
    if (args.Contains("--palettes", StringComparer.Ordinal)) return;

    var cover = new PatternOptions { Shape = PatternShape.Cover };
    // The brightest ornaments of the atlas, one large motif each, for the top of the README.
    (string School, string Name)[] bright =
    [
        ("petrykivka-papir", "Vizerunok"), ("kots", "Vizerunok"), ("pivoniia", "Світанок"), ("pokuttia-sklo", "Світанок"),
        ("kherson-pysanka", "Vizerunok"), ("horodetske-wall", "Світанок"), ("putyla", "Світанок"), ("lizhnyk", "Vizerunok"),
    ];
    var tiles = bright.Select(b => PatternGenerator.Generate(b.Name, new() { School = b.School, Shape = PatternShape.Tile })).ToArray();
    var banner = new StringBuilder("""<svg xmlns="http://www.w3.org/2000/svg" width="1600" height="800" viewBox="0 0 1600 800">""");
    for (var i = 0; i < tiles.Length; i++)
    {
        banner.Append(tiles[i].Svg.Insert(4, $" x=\"{400 * (i % 4)}\" y=\"{400 * (i / 4)}\" width=\"400\" height=\"400\""));
    }
    Save("vizerunok", banner.Append("</svg>\n").ToString(), string.Join('\n', tiles.Select(p => p.Explain(language))));

    Example("abstract", cover);
    Example("natural", cover with { Style = PatternStyle.Natural });
    Example("round", cover with { Roundness = 1 });
    Example("calm", cover with { Calm = 1 });
    Example("structure-repeat", cover with
    {
        School = "plakhta",
        Scheme = PatternScheme.Repeat,
        Grid = 4,
        Variety = 2,
        Arrangement = PatternArrangement.Checkerboard,
    });
    Example("structure-bands", cover with { School = "hutsul", Scheme = PatternScheme.Bands });
    Example("structure-medallion", cover with { School = "kylym", Scheme = PatternScheme.Medallion });
    Example("structure-radial", cover with { School = "mosiazh", Scheme = PatternScheme.Radial });
    Example("structure-axis", cover with { School = "vytynanka", Scheme = PatternScheme.Axis });
    Example("mix-hutsul-kosiv", cover with { Schools = ["hutsul", "kosiv"] });
    var natural = cover with { Style = PatternStyle.Natural };
    Example("mix-petrykivka-hutsul-pysanka", natural with { Schools = ["petrykivka", "hutsul-pysanka"] });
    Example("mix-kryvulka-rizba", natural with { Schools = ["kryvulka", "rizba"] });
    Example("mix-vybiika-lemko-poltava", natural with { Schools = ["vybiika", "lemko", "poltava"] });
    foreach (var school in Schools.All)
    {
        Example(school.Key, new() { School = school.Key });
    }

    void Example(string stem, PatternOptions options)
    {
        var pattern = PatternGenerator.Generate(names[0], options);
        Save(stem, pattern.Svg, pattern.Explain(language));
    }

    void Save(string stem, string svg, string story)
    {
        var path = Path.Combine(output.FullName, stem);
        File.WriteAllText(path + ".svg", svg);
        File.WriteAllText(path + ".txt", story);
    }
}
