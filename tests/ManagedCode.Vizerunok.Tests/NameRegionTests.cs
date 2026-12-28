using System.Text;

namespace ManagedCode.Vizerunok.Tests;

public sealed class NameRegionTests
{
    [Test]
    public async Task SharedSpellingsPreferUkrainianThenFirstEnglishThenFileOrder()
    {
        using var data = Names("Марко");
        var names = NameRegions.Read(data);
        await Assert.That(names["anna"]).IsSameReferenceAs(names["анна"]);
        await Assert.That(names["hanna"]).IsSameReferenceAs(names["ганна"]);
        await Assert.That(names["christina"]).IsSameReferenceAs(names["кристина"]);
        await Assert.That(names["христя"]).IsSameReferenceAs(names["христина"]);
        await Assert.That(names["chris"]).IsSameReferenceAs(names["христина"]);
        await Assert.That(names["shared"]).IsSameReferenceAs(names["ганна"]);
        await Assert.That(names.ContainsKey("marco")).IsFalse();
        await Assert.That(names.ContainsKey("марко")).IsFalse();
    }

    [Test]
    public async Task ASecondOwnerOfAUkrainianVariantIsRejectedEvenInEverywhere()
    {
        using var data = Names("ХРИ́СТЯ");
        await Assert.That(() => NameRegions.Read(data)).Throws<InvalidDataException>()
            .WithMessageContaining("duplicate Ukrainian spelling 'христя'");
    }

    private static MemoryStream Names(string everywhere)
    {
        var json = $$$"""
            {
              "sources": {"s": {"title": {"uk":"Назва", "en":"Title"}, "url":"https://example.org/", "year":null}},
              "names": [
                {"uk":"Ганна","en":["Hanna","Anna","Shared","Христя"],"variants":["Ганна","Hánna"],
                 "oblasts":["UA-07"],"strength":"study","source":"s","why":{"uk":"А","en":"A"}},
                {"uk":"Анна","en":["Anna","Shared","Marco"],
                 "oblasts":["UA-21"],"strength":"study","source":"s","why":{"uk":"Б","en":"B"}},
                {"uk":"Христина","en":["Chris","Christina"],"variants":["Христя","Chrís"],
                 "oblasts":["UA-21"],"strength":"study","source":"s","why":{"uk":"В","en":"C"}},
                {"uk":"Кристина","en":["Christina","Christina"],
                 "oblasts":["UA-07"],"strength":"study","source":"s","why":{"uk":"Г","en":"D"}}
              ],
              "everywhere": [{"uk":"{{{everywhere}}}","en":["Marco"],"source":"s"}]
            }
            """;
        return new(Encoding.UTF8.GetBytes(json));
    }
}
