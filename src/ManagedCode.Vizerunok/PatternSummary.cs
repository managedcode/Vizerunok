using System.Globalization;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok;

internal static partial class Story
{
    private static string OneLine(string name) => string.Join(' ', name.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

    internal static string Summary(Pattern pattern, PatternLanguage language)
    {
        const int Limit = 220;
        var uk = language == PatternLanguage.Ukrainian;
        var schools = pattern.Schools;
        var seed = new Seed(pattern.Lettering?.Key ?? NameKey.Normalize(pattern.Name));
        var name = OneLine(pattern.Name);
        // A numbered surprise is nobody's name.
        var numbered = name.StartsWith("№ ", StringComparison.Ordinal);
        var phrases = Join(schools.Select(s => s.Short.In(language)).ToList(), uk);
        var model = seed.Next(3);
        var text = Compose(phrases);
        if (text.Length > Limit)
        {
            text = Compose(Join(schools.Select(s => s.Region.In(language)).Distinct(StringComparer.Ordinal).ToList(), uk));
            // Future catalogues may also have unusually long regions, and a name can be as long as a letter.
            if (text.Length > Limit) text = Compose(schools[0].Short.In(language));
            if (text.Length > Limit)
            {
                numbered = true;
                text = Compose(schools[0].Short.In(language));
            }
        }

        var distance = Distance(schools);
        var oldest = Oldest(schools);
        var fact = distance is { } far && (oldest is not { Year: < 1900 } || seed.Next(2) == 0)
            ? uk ? $" Між найдальшими з них {far.Km} км." : $" The two farthest are {far.Km} km apart."
            : oldest is { Year: < 1900 } first
                ? first.Year < 0
                    ? uk ? " Найдавніший слід веде в часи до нашої ери." : " The oldest trace goes back to the years BCE."
                    : uk ? $" Найдавніший слід веде в {first.Year} рік." : $" The oldest trace goes back to {first.Year}."
                : "";
        return text.Length + fact.Length <= Limit ? text + fact : text;

        // The phrases stay in the nominative, so no model may decline them.
        string Compose(string list)
        {
            var several = schools.Count > 1;
            if (numbered) return several
                ? uk ? $"Поруч на одному полотні {list}." : $"Side by side on one cloth: {list}."
                : uk ? $"Від краю до краю {list}." : $"From edge to edge: {list}.";
            return (several, model) switch
            {
                (false, 0) => uk ? $"{name} — це {list} від краю до краю." : $"{name} is {list} from edge to edge.",
                (false, 1) => uk ? $"На полотні імені «{name}» панує один орнамент: {list}." : $"One ornament rules the cloth of the name “{name}”: {list}.",
                (false, _) => uk ? $"{Capital(list)}: ось яке полотно в імені «{name}»." : $"{Capital(list)}: this is the cloth of the name “{name}”.",
                (true, 0) => uk ? $"{name} — це {list} на одному полотні." : $"{name} is {list} on one cloth.",
                (true, 1) => uk ? $"В імені «{name}» зустрілися {list}." : $"In the name “{name}” you meet {list}.",
                _ => uk ? $"{Capital(list)}: усе це зійшлося в імені «{name}»." : $"{Capital(list)}: all of it came together in the name “{name}”.",
            };
        }

        static string Capital(string value) => char.ToUpperInvariant(value[0]) + value[1..];
    }

    // An evidence year can be the upper bound of a period. It never dates
    // the invention of a tradition. Do not rank ties or undated modern designs.
    private static (School School, int Year)? Oldest(IReadOnlyList<School> schools)
    {
        var dated = schools.Where(s => s.Evidence.Earliest?.Year is not null)
            .OrderBy(s => s.Evidence.Earliest!.Year).ToArray();
        if (dated.Length == 0 || dated.Length > 1 && dated[0].Evidence.Earliest!.Year == dated[1].Evidence.Earliest!.Year)
            return null;
        return (dated[0], dated[0].Evidence.Earliest!.Year!.Value);
    }

    private static string Year(int year, bool uk) => year < 0
        ? uk ? $"{-year} року до н. е" : $"{-year} BCE"
        : uk ? $"{year} року" : year.ToString(CultureInfo.InvariantCulture);

    private static (School A, School B, int Km)? Distance(IReadOnlyList<School> schools)
    {
        const double Radians = Math.PI / 180;
        const double EarthRadiusKm = 6371;
        (School A, School B, int Km)? farthest = null;
        for (var i = 0; i < schools.Count; i++)
        {
            var a = schools[i];
            for (var j = i + 1; j < schools.Count; j++)
            {
                var b = schools[j];
                var lat = Math.Sin((a.Latitude - b.Latitude) * Radians / 2);
                var lon = Math.Sin((a.Longitude - b.Longitude) * Radians / 2);
                var h = lat * lat + Math.Cos(a.Latitude * Radians) * Math.Cos(b.Latitude * Radians) * lon * lon;
                var km = (int)Math.Round(2 * EarthRadiusKm * Math.Asin(Math.Sqrt(Math.Min(1, h))));
                if (km >= 10 && km > (farthest?.Km ?? 0)) farthest = (a, b, km);
            }
        }
        return farthest;
    }
}
