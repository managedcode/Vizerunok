# Vizerunok

**English** · [Українська](https://github.com/managedcode/Vizerunok/blob/main/README.uk.md)

[![CI](https://github.com/managedcode/Vizerunok/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/managedcode/Vizerunok/actions/workflows/ci.yml)
[![Release](https://github.com/managedcode/Vizerunok/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/managedcode/Vizerunok/actions/workflows/release.yml)
[![NuGet ManagedCode.Vizerunok](https://img.shields.io/nuget/v/ManagedCode.Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/ManagedCode.Vizerunok)
[![NuGet Vizerunok](https://img.shields.io/nuget/v/Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/Vizerunok)
[![MIT](https://img.shields.io/github/license/managedcode/Vizerunok.svg?style=flat-square)](https://github.com/managedcode/Vizerunok/blob/main/LICENSE)

**Give a name its own Ukrainian pattern and the story behind it.**

[![Four patterns for Леся, Олена, Київ and Роман](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/vizerunok.svg)](https://vizerunok.managed-code.com/)

[Try your name](https://vizerunok.managed-code.com/) · [Explore all 24 schools and sources](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md)

## What it is

Vizerunok turns a person’s name, a city or a project into a piece of folk art. Make a square tile for an avatar, a card, a cover or a long strip for a page. Each SVG comes with a story in English and Ukrainian.

## How it works

1. **Type a name.** Capitalization and spaces at either end make no difference.
2. **See which school it picks.** You can also choose any of the 24 traditions on the map.
3. **Adjust the shapes and colors.** The same name and settings always give you the same picture.

## Quick start

### From the terminal

.NET selects the Native AOT tool on supported platforms and the framework-dependent version elsewhere.

```sh
dotnet tool install --global Vizerunok
vizerunok generate Леся --shape cover
```

Look for `Леся-cover.svg` and `Леся-cover.txt` in the current folder. Run `vizerunok schools` to see the school keys.

### C# · .NET 10

```sh
dotnet add package ManagedCode.Vizerunok
```

```csharp
using ManagedCode.Vizerunok;

var pattern = PatternGenerator.Generate("Леся", new PatternOptions
{
    Shape = PatternShape.Cover
});

File.WriteAllText("Леся-cover.svg", pattern.Svg);
File.WriteAllText("Леся-cover.txt", pattern.Explain());
```

## Packages

| Package | Version | Purpose |
| --- | --- | --- |
| [ManagedCode.Vizerunok](https://www.nuget.org/packages/ManagedCode.Vizerunok) | [![NuGet ManagedCode.Vizerunok](https://img.shields.io/nuget/v/ManagedCode.Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/ManagedCode.Vizerunok) | .NET library for SVG, stories and color checks. |
| [Vizerunok](https://www.nuget.org/packages/Vizerunok) | [![NuGet Vizerunok](https://img.shields.io/nuget/v/Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/Vizerunok) | .NET tool for generating patterns and badges from the command line. |

## Style and color

These four covers keep **Леся** and the Volyn school fixed. Each variation changes one setting.

| Abstract · sharp and busy | Natural | Round | Calm |
| --- | --- | --- | --- |
| ![Abstract](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/abstract.svg) | ![Natural](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/natural.svg) | ![Round](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/round.svg) | ![Calm](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/calm.svg) |
| `Style = Abstract` | `Style = Natural` | `Roundness = 1` | `Calm = 1` |

**Style** switches between bold shapes and finer strokes with borders. **Roundness** softens corners. **Calm** leaves more space for the main motif. Both sliders run from 0 to 1.

### Palettes

| Traditional | Managed Code | Soft tones | Kupala night |
| --- | --- | --- | --- |
| ![Traditional](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-traditional.svg) | ![Managed Code](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-managedcode.svg) | ![Soft tones](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-managedcodesoft.svg) | ![Kupala night](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-kupalanight.svg) |
| Steppe and sky | Poppies | Carpathian forest | Black and white |
| ![Steppe and sky](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-steppeandsky.svg) | ![Poppies](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-poppies.svg) | ![Carpathian forest](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-carpathianforest.svg) | ![Black and white](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/theme-mono.svg) |

To use your brand color, set `Color = "#195bbb"`.

## 24 schools

One name, Леся, drawn in 24 traditions. Follow a school’s name for its techniques and sources.

| Pattern | School | Place | Story |
| --- | --- | --- | --- |
| <img width="80" alt="Petrykivka painting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/petrykivka.svg"> | [Petrykivka painting](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#petrykivka) | Dnipro region | A fingertip dipped in paint makes a berry. |
| <img width="80" alt="Krolevets weaving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/krolevets.svg"> | [Krolevets weaving](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#krolevets) | Sumy | The red pattern takes shape on the loom. |
| <img width="80" alt="Kosiv ceramics" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/kosiv.svg"> | [Kosiv ceramics](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#kosiv) | Ivano-Frankivsk | Potters call the green streaks left by firing “tears”. |
| <img width="80" alt="Hutsul embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/hutsul.svg"> | [Hutsul embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#hutsul) | Hutsul region | Kosmach favors orange and red, Vorokhta blue and violet. |
| <img width="80" alt="Samchykivka painting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/samchykivka.svg"> | [Samchykivka painting](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#samchykivka) | Khmelnytskyi | The painters of Samchyky decorated even the bus stops. |
| <img width="80" alt="Trypillia pottery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/trypillia.svg"> | [Trypillia pottery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#trypillia) | Kyiv region | The culture takes its name from a village near Kyiv. |
| <img width="80" alt="Podillia embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/podillia.svg"> | [Podillia embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#podillia) | Klembivka, Vinnytsia | Writer Mykhailo Kotsiubynskyi praised the embroiderers of Klembivka in 1892. |
| <img width="80" alt="Örnek" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/ornek.svg"> | [Örnek](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#ornek) | Crimea, Ukraine | Back in Crimea, Zuleikha Bekirova taught her first group of twelve girls. |
| <img width="80" alt="Boiko embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/boiko.svg"> | [Boiko embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#boiko) | Boiko region | The embroidery leaves some of the sleeve bare. |
| <img width="80" alt="Yavoriv toy painting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/yavoriv.svg"> | [Yavoriv toy painting](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#yavoriv) | Lviv | Yavoriv opened a school for toy makers in 1886. |
| <img width="80" alt="Volyn embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/volyn.svg"> | [Volyn embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#volyn) | Volyn | A local eight-pointed motif came to be called the Volyn star. |
| <img width="80" alt="The “forty wedges” pysanka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/sorokoklyn.svg"> | [The “forty wedges” pysanka](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#sorokoklyn) | Most regions of Ukraine | Count the “forty wedges” and you’ll usually find 48 triangles. |
| <img width="80" alt="Borshchiv embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/borshchiv.svg"> | [Borshchiv embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#borshchiv) | Ternopil | Small touches of color break up the black stitching. |
| <img width="80" alt="Opishnia ceramics" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/opishnia.svg"> | [Opishnia ceramics](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#opishnia) | Poltava | Opishnia had 288 working potters in 1893. |
| <img width="80" alt="Polissia weaving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/polissia.svg"> | [Polissia weaving](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#polissia) | Polissia | The red stitches look like weaving. |
| <img width="80" alt="Vytynanka paper cutting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/vytynanka.svg"> | [Vytynanka paper cutting](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#vytynanka) | Podillia | Paper cutouts brightened windows and stoves. |
| <img width="80" alt="Chernihiv embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/chernihiv.svg"> | [Chernihiv embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#chernihiv) | Chernihiv | Stitch around tiny squares, then cut out their centers to let light through. |
| <img width="80" alt="The “ruzha” pysanka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/ruzha.svg"> | [The “ruzha” pysanka](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#ruzha) | Podillia | The word “ruzha” here means mallow. |
| <img width="80" alt="Poltava embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/poltava.svg"> | [Poltava embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#poltava) | Reshetylivka, Poltava | Turn the fabric and the white relief glows, then almost disappears. |
| <img width="80" alt="Bubnivka ceramics" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/bubnivka.svg"> | [Bubnivka ceramics](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#bubnivka) | Vinnytsia | Brothers Yakym and Yakiv Herasymenko made the village’s bowls famous. |
| <img width="80" alt="Carpet weaving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/kylym.svg"> | [Carpet weaving](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#kylym) | Reshetylivka, Poltava | Onion skins were among the dyes used for the yarn. |
| <img width="80" alt="Lemko pysanka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/lemko.svg"> | [Lemko pysanka](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#lemko) | Lemko region | An ordinary pin draws the pattern on the eggshell. |
| <img width="80" alt="Horodok stitch" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/horodok.svg"> | [Horodok stitch](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#horodok) | Lviv | Photographs from 1887 show rows of little moons on shirts. |
| <img width="80" alt="Lizhnyk wool weaving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/lizhnyk.svg"> | [Lizhnyk wool weaving](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#lizhnyk) | Yavoriv, Hutsul region | Fulling in water shrinks a wool blanket by about a fifth. |

## Why this pattern?

Each school gets a number from the name and its own key. For Леся, Volyn scores highest. Look at the eight-pointed stars along the edges of the cover. The motif has a local name, the [Volyn star](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#volyn).

The link between a name and a tradition is our invention. [See what is documented and what we interpret](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#interpretation).

## Color check

Every drawing gets two checks. The outline needs at least 3∶1 contrast against the background, and adjacent colors need a difference of at least 0.08. Compare full color, protanopia, deuteranopia, tritanopia and grayscale on the site.

Run `vizerunok check` to check all palettes. In C#, inspect `pattern.Accessibility`.

## Inside the TXT

Read [the story for Леся](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/abstract.txt) for the place, technique, motifs, colors and sources. The website puts both files in one ZIP. For English alone, use `pattern.Explain(PatternLanguage.English)`.

## Sources

[24 schools, motifs and references](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md) · [Contributor guide](https://github.com/managedcode/Vizerunok/blob/main/AGENTS.md)

---

<p align="center">
  <a href="https://managed-code.com">Managed Code</a><br>
  <a href="https://vizerunok.managed-code.com/">Website</a> ·
  <a href="https://github.com/managedcode/Vizerunok">GitHub</a> ·
  <a href="https://github.com/managedcode/Vizerunok/blob/main/LICENSE">MIT License</a><br>
  <sub>Copyright © 2026 Managed Code</sub>
</p>
