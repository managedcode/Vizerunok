using System.Text.Json;
using ManagedCode.Vizerunok.Drawing;

namespace ManagedCode.Vizerunok;

internal static class GeometryReader
{
    internal static Motif Read(Field file, PatternMotif info, LocalizedText label)
    {
        var pictures = new Dictionary<string, Picture>(StringComparer.Ordinal) { ["tile"] = Picture(file["drawing"]) };
        if (file.Optional("versions") is { } versions)
        {
            foreach (var key in versions.Keys())
            {
                var form = key.Replace("Natural", "", StringComparison.Ordinal).Replace("Medium", "", StringComparison.Ordinal)
                    .Replace("Calm", "", StringComparison.Ordinal);
                if (form is not ("tile" or "small" or "even" or "odd" or "coast") || !pictures.TryAdd(key, Picture(versions[key])))
                    throw versions[key].Error("unknown or duplicate drawing version");
            }
        }
        var variants = file.Optional("variants")?.Items(1).Select(v => new Variant(Picture(v),
            v["notes"].Items().Select(n => n.Bilingual()).ToArray())).ToArray() ?? [];
        var choices = new Dictionary<string, Choice>(StringComparer.Ordinal);
        if (file.Optional("choices") is { } tree)
        {
            foreach (var key in tree.Keys())
            {
                if (key is not ("Side" or "Any" or "Round" or "Square" or "Triangular")) throw tree[key].Error("unknown figure");
                choices.Add(key, Branch(tree[key], variants.Length));
            }
            if (!tree.Has("Any") || !tree.Has("Side")) throw tree.Error("include Any and Side");
        }
        else if (variants.Length != 0) throw file.Error("missing choices for variants");
        return new(info, label, pictures, choices, variants, file.Optional("cutout")?.OneOf("always", "calm"), file.Flag("flatSmall"));
    }

    private static Choice Branch(Field node, int count) => node.Value.ValueKind == JsonValueKind.Array
        ? new(-1, node.Items(1).Select(n => Branch(n, count)).ToArray()) : new(node.Int(0, count - 1), null);

    private static Picture Picture(Field f)
    {
        if (f.Has("grid") == f.Has("parts")) throw f.Error("supply either a grid or a list of vector parts");
        if (f.Has("grid")) return new([Grid(f["grid"], "grid")]);
        return new(f["parts"].Items(1).Select(ReadPart).ToArray());
    }

    private static Part Grid(Field field, string shape)
    {
        var rows = field.Items(1, 96).ToArray();
        var cells = new List<string>();
        foreach (var row in rows)
        {
            var line = row.Text();
            if (line.Length != rows.Length) throw row.Error($"expected {rows.Length} cells in this square grid");
            for (var i = 0; i < line.Length; i++)
            {
                if (line[i] is < '0' or > '4') throw row.Error($"cell {i + 1} needs a digit from 0 to 4");
                cells.Add(Part.Inks[line[i] - '0']);
            }
        }
        if (cells.TrueForAll(c => c == "@0")) throw field.Error("empty grid");
        return new(shape, "@0", [], null, [0, 0, 1, 0, 1], null, 0, null, cells.ToArray());
    }

    private static string Role(Field f) => Part.Inks[f.Int(0, 4)];

    private static Part ReadPart(Field f)
    {
        var shape = f["shape"].Text();
        if (shape is "blocks" or "weave") return Grid(f["rows"], shape);
        var role = Role(f["role"]);
        var args = f["args"].Items().Select(x => x.Number()).ToArray();
        var n = args.Length;
        var valid = shape switch
        {
            "polygon" or "flat" or "eye" => n >= 6 && n % 2 == 0,
            "line" => n >= 5 && n % 2 == 1 && args[0] > 0,
            "curve" => n >= 9 && n % 6 == 3 && args[0] > 0,
            "petal" => n == 7 && args[3] > 0,
            "spiral" => n == 7 && args[4] is > 0 and <= 32,
            "crescent" => n == 4 && args[3] > 0,
            "lens" or "drop" or "bar" => n == 4,
            "disc" or "dot" => n == 3 && args[shape == "dot" ? 2 : 0] > 0,
            "half" => n == 5,
            "ring" => n == 2 && args[0] > 0 && args[1] > 0,
            "star" => n == 2 && f.Has("stroke"),
            "path" or "wedges" => n == 0,
            "beads" => n == 1 && args[0] is >= 0 and <= 5,
            _ => throw f["shape"].Error($"unknown vector part '{shape}'"),
        };
        if (!valid) throw f["args"].Error($"invalid arguments for {shape}");
        var at = f.Optional("at")?.Items(5, 5).Select(x => x.Number(-3600, 3600)).ToArray() ?? [0, 0, 1, 0, 1];
        if (at[2] <= 0 || Math.Abs(at[4]) != 1) throw f.Error("invalid scale or reflection");
        var rounded = f.Optional("rounded")?.Items(n, n).Select(x => x.Number()).ToArray();
        var stroke = f.Optional("stroke") is { } ink ? Role(ink) : null;
        var path = shape == "path" ? f["path"].Text() : null;
        if (path is not null && (path[0] != 'M' || path.IndexOf('z', StringComparison.Ordinal) != path.Length - 1 || path.Any(c => !"MLCAhz0123456789. -".Contains(c))))
            throw f["path"].Error("invalid path");
        return new(shape, role, args, rounded, at, stroke, f.Optional("width")?.Number(0, 24) ?? 0, path, null);
    }
}
