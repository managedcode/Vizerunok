namespace ManagedCode.Vizerunok;

internal static class OblastCodes
{
    private static readonly Dictionary<string, string> Words = new(StringComparer.Ordinal)
    {
        ["Вінницька"] = "UA-05",
        ["Волинська"] = "UA-07",
        ["Луганська"] = "UA-09",
        ["Дніпропетровська"] = "UA-12",
        ["Донецька"] = "UA-14",
        ["Житомирська"] = "UA-18",
        ["Закарпатська"] = "UA-21",
        ["Запорізька"] = "UA-23",
        ["Івано-Франківська"] = "UA-26",
        ["Київ"] = "UA-30",
        ["Київська"] = "UA-32",
        ["Кіровоградська"] = "UA-35",
        ["Севастополь"] = "UA-40",
        ["Крим"] = "UA-43",
        ["Львівська"] = "UA-46",
        ["Миколаївська"] = "UA-48",
        ["Одеська"] = "UA-51",
        ["Полтавська"] = "UA-53",
        ["Рівненська"] = "UA-56",
        ["Сумська"] = "UA-59",
        ["Тернопільська"] = "UA-61",
        ["Харківська"] = "UA-63",
        ["Херсонська"] = "UA-65",
        ["Хмельницька"] = "UA-68",
        ["Черкаська"] = "UA-71",
        ["Чернігівська"] = "UA-74",
        ["Чернівецька"] = "UA-77",
    };

    internal static bool Known(string code) => Words.ContainsValue(code);

    internal static IReadOnlyList<string> From(string text) => Array.AsReadOnly(text
        .Split([' ', ',', ';', '(', ')', '.'], StringSplitOptions.RemoveEmptyEntries)
        .Where(Words.ContainsKey).Select(word => Words[word]).Distinct(StringComparer.Ordinal).ToArray());
}
