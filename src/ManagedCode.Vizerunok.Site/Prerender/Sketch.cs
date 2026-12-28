namespace Prerender;

// Small, contemporary line sketches of the named subjects. These are reading aids, separate from the engine artwork.
internal static class Sketch
{
    private static string Around(int count, string path) => string.Concat(Enumerable.Range(0, count)
        .Select(i => $"<path transform=\"rotate({360 * i / count} 24 24)\" d=\"{path}\"/>"));

    internal static string Draw(string subject)
    {
        const string diamond = "M24 4 44 24 24 44 4 24Z";
        const string wheel = "M24 6a18 18 0 1 1 0 36 18 18 0 1 1 0-36Z";
        const string eye = "M24 21a3 3 0 1 1 0 6 3 3 0 1 1 0-6Z";
        const string flower = "M24 21Q14 10 24 4Q34 10 24 21Z";
        const string bough = "M24 43V7M24 38 8 25M24 38 40 25M24 28 11 15M24 28 37 15M24 18 15 9M24 18 33 9";
        const string bird = "M5 11 23 25Q30 24 30 16Q32 6 40 14L45 17 40 18Q38 38 21 35L6 25 14 26ZM24 35V42M30 35V42";
        const string spiral = "M42 25C42 0 6 0 6 24S38 46 36 24 9 10 14 26 34 31 28 22Q24 17 22 24";
        var line = subject switch
        {
            "Rhombus" or "Diamond" or "Diamonds" => diamond + "M24 14 34 24 24 34 14 24Z",
            "Hooked rhombus" => "M24 10 38 24 24 38 10 24ZM17 17 10 10 6 14M31 17 38 10 42 14M17 31 10 38 6 34M31 31 38 38 42 34",
            "Four-part diamond" => diamond + "M14 14 34 34M34 14 14 34",
            "Forty wedges" => diamond + "M4 24H44M24 4V44M14 14 34 34M34 14 14 34M14 14H34V34H14Z",
            "Little ladder" or "Little ladders" => "M13 5V43M35 5V43M13 9H35M13 19H35M13 29H35M13 39H35",
            "Zigzag" or "Broken line" or "Zigzags" => "M3 23 14 12 34 32 45 21M3 32 14 21 34 41 45 30M3 14 14 3 34 23 45 12",
            "S-shaped spiral" => "M31 13C40 9 32 1 25 7S25 21 25 28 14 43 10 36 18 27 18 32",
            "Spiral" or "Spirals" => spiral,
            "Curls" or "Ram horns" => "M24 39C24 10 7 3 5 17S22 24 13 17M24 39C24 10 41 3 43 17S26 24 35 17",
            "Flowerpot" or "Bouquet" => "M13 29H35L31 43H17ZM24 29V11M24 29 9 14M24 29 39 14M4 9H14L9 16ZM34 9H44L39 16ZM24 4 29 9 24 14 19 9Z",
            "Tree" or "Little tree" or "Tree of life" or "Little pine" or "Little spruces" or "Fern" or "Horsetail" => bough,
            "Branch" or "Willow twig" or "Ears of grain" or "Plant motifs" or "Shoots" or "Pointed leaves" or "Hops" => "M7 42 33 16Q31 4 43 5 44 17 33 16M14 35Q2 33 6 19 18 20 14 35Q24 25 31 38 19 44 14 35M24 25Q13 19 18 8 29 11 24 25Q38 17 42 28 30 33 24 25",
            "Broken tree" or "Lightning" => "M29 4 10 27H23L18 44 39 20H26Z",
            "Oak leaf" => "M24 44V16M24 39Q4 30 13 26 4 13 16 17 24 -6 32 17 44 13 35 26 44 30 24 39Z",
            "Little onion" or "Almond" or "Cypress" or "Tulip bud" => "M24 4Q-4 36 24 41 52 36 24 4ZM24 13V42",
            "Tulip" or "Little lily" or "Lyre-shaped flowers" or "Carnation" or "Palmette" => "M24 44V29Q8 30 7 7L18 17 24 5 30 17 41 7Q40 30 24 29M24 41 9 34M24 41 39 34",
            "Acorn" => "M24 11V4M11 19Q24 -2 37 19ZM13 19Q10 35 24 42 38 35 35 19",
            "Pomegranate" => "M19 11 15 4 24 7 33 4 29 11C48 16 45 42 24 42S0 16 19 11Z" + eye,
            "Birds" or "Crane" or "Firebird" => bird,
            "Rooster" => bird + "M19 21Q14 -4 5 10M32 11Q29 2 39 6V12",
            "Two-headed eagle" => "M24 42 17 31 6 36 4 14 19 24V13H12Q14 5 24 11 34 5 36 13H29V24L44 14 42 36 31 31Z",
            "Frog" => "M24 13 34 24 24 35 14 24ZM14 24 6 14 10 8M34 24 42 14 38 8M14 24 6 36H13M34 24 42 36H35",
            "Little horse" or "Deer" => "M11 43V23H29L35 13 44 18 36 20 33 30V43M11 30H33M11 23 4 33M35 13 30 6M35 13 40 5",
            "Boat" or "Sail" => "M4 32H44L36 42H12ZM23 32V4L8 27H23M28 10 40 27H28Z",
            "Waves" or "Garland" => "M3 15Q13 1 24 15T45 15M3 26Q13 12 24 26T45 26M3 37Q13 23 24 37T45 37",
            "Little moons" or "Half moons" => "M31 5A20 20 0 1 0 42 33Q17 32 31 5Z",
            "Grapes" or "Little balls" or "Bunches of grapes" or "Guelder rose" or "Dots" or "Ringed dots" => "M24 13V4M14 10a6 6 0 1 1 0 12 6 6 0 1 1 0-12M34 10a6 6 0 1 1 0 12 6 6 0 1 1 0-12M24 24a6 6 0 1 1 0 12 6 6 0 1 1 0-12",
            "Comma" => "M9 42Q28 27 19 22C-4 6 40 -7 33 20Q30 31 9 42Z",
            "Human figure" or "Lady" or "Saint Nicholas" or "Hunter" or "Musicians" => "M24 5a5 5 0 1 1 0 10 5 5 0 1 1 0-10ZM24 15 36 38H12ZM7 12 15 22 24 16 33 22 41 12M20 38V44M28 38V44",
            "Little combs" or "Little rakes" => "M6 22H42M24 22V42M6 22V10M15 22V10M24 22V10M33 22V10M42 22V10",
            "Little eyes" or "Clasp" => "M3 24Q24 -3 45 24 24 51 3 24Z" + eye,
            "Square with a dot" => "M8 8H40V40H8Z" + eye,
            "Meander" or "Border" or "Ribbon" or "Small motifs in strips" => "M3 38H45M3 10H45M3 30H11V18H25V30H38V18H45",
            "Cross" or "Crossed bands" => "M19 4H29V19H44V29H29V44H19V29H4V19H19Z",
            "Ovals" or "Chain" => "M4 24a12 8 0 1 1 24 0 12 8 0 1 1-24 0M20 24a12 8 0 1 1 24 0 12 8 0 1 1-24 0",
            "Wedges" or "Angles" or "Teeth" or "Little teeth" or "Points" or "Pecks" or "Triangles" => "M3 34 14 13 24 34 34 13 45 34Z",
            "Arcs" or "Semicircles" => "M4 34A20 20 0 0 1 44 34M12 34A12 12 0 0 1 36 34",
            "Net mesh" or "Fishing net" or "Checks" or "Lattice" => "M6 6H42V42H6ZM18 6V42M30 6V42M6 18H42M6 30H42",
            "Short marks" or "Slants" or "Rain" or "Fine hatching" or "Stripes" => "M4 34 16 14M13 34 25 14M22 34 34 14M31 34 43 14",
            "Circle with a slanting line" => wheel + "M11 37 37 11",
            "Ring" or "Circle" => wheel,
            "Navel" or "Circles" or "Drilled rings" => wheel + eye,
            "Pendants" => "M4 12H44M12 12V24L6 30 12 36 18 30 12 24M35 12V24L29 30 35 36 41 30 35 24",
            _ => "",
        };
        var detail = subject switch
        {
            "Star" or "Stars" or "Small star" or "Volyn star" or "Eight-pointed star" or "Eight-ray rosette" => Around(8, "M20 14 24 3 28 14 24 22Z"),
            "Little sun" or "Sun" or "Rays" or "Wheels" => Around(12, "M24 3V17") + $"<path d=\"{eye}\"/>",
            "Wreath" => Around(12, "M24 6Q33 1 33 8Q28 15 24 6Z"),
            "Six-petalled flower" or "Compass rosette" => Around(6, flower),
            "Periwinkle" or "Flowers" or "Flower" or "Little flower" or "Stylised flowers" => Around(5, flower),
            _ when line.Length == 0 => Around(8, flower),
            _ => $"<path d=\"{line}\"/>",
        };
        return $"<svg viewBox=\"0 0 48 48\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linejoin=\"round\" aria-hidden=\"true\">{detail}</svg>";
    }
}
