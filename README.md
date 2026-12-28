# Vizerunok

**English** · [Українською](https://github.com/managedcode/Vizerunok/blob/main/README.uk.md)

[![CI](https://github.com/managedcode/Vizerunok/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/managedcode/Vizerunok/actions/workflows/ci.yml)
[![Release](https://github.com/managedcode/Vizerunok/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/managedcode/Vizerunok/actions/workflows/release.yml)
[![NuGet ManagedCode.Vizerunok](https://img.shields.io/nuget/v/ManagedCode.Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/ManagedCode.Vizerunok)
[![NuGet Vizerunok](https://img.shields.io/nuget/v/Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/Vizerunok)
[![MIT](https://img.shields.io/github/license/managedcode/Vizerunok.svg?style=flat-square)](https://github.com/managedcode/Vizerunok/blob/main/LICENSE)

**Give a name its own Ukrainian pattern and the story behind it.**

[![Four patterns for Lviv, Kyiv, Odesa and Kharkiv](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/vizerunok.svg)](https://vizerunok.managed-code.com/)

[Try your name](https://vizerunok.managed-code.com/) · [Українською](https://vizerunok.managed-code.com/uk/) · [Explore all 36 schools and sources](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md)

## What it is

Vizerunok turns a person’s name, a city or a project into a piece of folk art. Make a square tile for an avatar, a card, a cover or a long strip for a page. Each SVG comes with a story in English or Ukrainian.

## How it works

1. **Type a name.** Capitalization and spaces at either end make no difference.
2. **See which school it picks.** You can also choose any of the 36 traditions on the map.
3. **Adjust the shapes and colors.** With a pinned version, the same name and settings always give you the same picture.

Before 1.0, new versions may add schools. In 0.4.0 about one name in three moved to a new school. Set `School = "volyn"` to keep a name in Volyn embroidery. The `managed-code-soft` palette now uses light lilac in place of grey.

**0.7.0 changes the default composition.** In a comparison with 0.5.0, all 2,000 sample names got a new cover. Every name kept its school and its single tile, byte for byte. Before 1.0, pin the version as well as the school to reproduce an older cover.

## Quick start

### From the terminal

Install with the .NET 10 or 11 SDK. On supported platforms the SDK selects a self-contained Native AOT executable. Elsewhere it selects the `net10.0` tool, which also runs on .NET 11 when .NET 10 is absent.

```sh
dotnet tool install --global Vizerunok
vizerunok generate Lviv --shape cover
```

Look for `Lviv-cover.svg` and `Lviv-cover.txt` in the current folder. Run `vizerunok schools` to see the school keys.

### C# · .NET 10 and 11

The NuGet package includes separate builds for `net10.0` and `net11.0`.

```sh
dotnet add package ManagedCode.Vizerunok
```

```csharp
using ManagedCode.Vizerunok;

var pattern = PatternGenerator.Generate("Lviv", new PatternOptions
{
    Shape = PatternShape.Cover
});

File.WriteAllText("Lviv-cover.svg", pattern.Svg);
File.WriteAllText("Lviv-cover.txt", pattern.Explain());
```

## Packages

| Package | Version | Purpose |
| --- | --- | --- |
| [ManagedCode.Vizerunok](https://www.nuget.org/packages/ManagedCode.Vizerunok) | [![NuGet ManagedCode.Vizerunok](https://img.shields.io/nuget/v/ManagedCode.Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/ManagedCode.Vizerunok) | .NET library for SVG, stories and color checks. |
| [Vizerunok](https://www.nuget.org/packages/Vizerunok) | [![NuGet Vizerunok](https://img.shields.io/nuget/v/Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/Vizerunok) | .NET tool for generating patterns and badges from the command line. |

## Structure and the tile designer

On a cover, the name picks a scheme from the lead school, then the main motif and its companions. Cards and strips start with bands. Repeats and bands join edge to edge. Open any example for its story and command.

| Repeat | Bands | Medallion | Radial | Axis |
| --- | --- | --- | --- | --- |
| [![Repeat](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/structure-repeat.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/structure-repeat.txt) | [![Bands](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/structure-bands.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/structure-bands.txt) | [![Medallion](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/structure-medallion.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/structure-medallion.txt) | [![Radial](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/structure-radial.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/structure-radial.txt) | [![Axis](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/structure-axis.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/structure-axis.txt) |

```sh
vizerunok generate --shape cover --school plakhta --scheme repeat --grid 4 --variety 2 --arrangement checkerboard Lviv
```

- **Scheme** sets the structure. Squares accept all five schemes above. Cards and strips accept `bands` or `repeat`. Leave all four settings unset for the original single tile or an automatic composition.
- **Grid** sets the number of cells across the short side of a repeat (1, 2, 3, 4, 6 or 8), the rows of a band or the spacing around a centre. On a square, a grid alone selects a repeat. At 6 and 8, details fall away and only two or three colors remain.
- **Variety** allows 1 to 4 motifs, limited by the school, figure and space. A mix needs at least one motif per school and a repeat needs at least one cell per school.
- **Arrangement** applies to repeats. Choose `straight`, `checkerboard`, `brick` or `mirror`. Only straight rows close on an odd grid.

In C#, add `Scheme = PatternScheme.Repeat, Grid = 4, Variety = 2, Arrangement = PatternArrangement.Checkerboard` to your `PatternOptions`. Batch items use `scheme`, `grid`, `variety` and `arrangement` with the same values as the command line.

## Style and color

All four covers show **Lviv** in the style of Yavoriv toy painting. Each cover after the first changes one setting.

| Abstract · sharp and busy | Natural | Round | Calm |
| --- | --- | --- | --- |
| ![Abstract](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/abstract.svg) | ![Natural](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/natural.svg) | ![Round](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/round.svg) | ![Calm](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/calm.svg) |
| `Style = Abstract` | `Style = Natural` | `Roundness = 1` | `Calm = 1` |

**Style** switches between bold shapes and finer strokes with borders. **Roundness** softens corners. **Calm** leaves more space for the main motif. Both sliders run from 0 to 1.

### 24 palettes

| [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-traditional.svg" alt="Traditional" title="--theme traditional">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-traditional.txt)<br>Traditional | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-managedcode.svg" alt="Managed Code" title="--theme managed-code">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-managedcode.txt)<br>Managed Code | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-managedcodesoft.svg" alt="Soft tones" title="--theme managed-code-soft">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-managedcodesoft.txt)<br>Soft tones | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-kupalanight.svg" alt="Kupala Night" title="--theme kupala-night">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-kupalanight.txt)<br>Kupala Night |
| :---: | :---: | :---: | :---: |
| [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-steppeandsky.svg" alt="Steppe and Sky" title="--theme steppe-and-sky">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-steppeandsky.txt)<br>Steppe and Sky | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-poppies.svg" alt="Poppies" title="--theme poppies">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-poppies.txt)<br>Poppies | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-carpathianforest.svg" alt="Carpathian Forest" title="--theme carpathian-forest">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-carpathianforest.txt)<br>Carpathian Forest | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-mono.svg" alt="Black and White" title="--theme mono">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-mono.txt)<br>Black and White |
| [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-viburnum.svg" alt="Viburnum" title="--theme viburnum">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-viburnum.txt)<br>Viburnum | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-sunflower.svg" alt="Sunflower" title="--theme sunflower">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-sunflower.txt)<br>Sunflower | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-lavender.svg" alt="Lavender" title="--theme lavender">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-lavender.txt)<br>Lavender | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-flax.svg" alt="Flax in Bloom" title="--theme flax">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-flax.txt)<br>Flax in Bloom |
| [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-cherryorchard.svg" alt="Cherry Orchard" title="--theme cherry-orchard">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-cherryorchard.txt)<br>Cherry Orchard | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-blacksea.svg" alt="Black Sea" title="--theme black-sea">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-blacksea.txt)<br>Black Sea | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-dniproreeds.svg" alt="Dnipro Reeds" title="--theme dnipro-reeds">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-dniproreeds.txt)<br>Dnipro Reeds | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-hoverla.svg" alt="Snow on Hoverla" title="--theme hoverla">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-hoverla.txt)<br>Snow on Hoverla |
| [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-linen.svg" alt="Linen" title="--theme linen">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-linen.txt)<br>Linen | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-firedclay.svg" alt="Fired Clay" title="--theme fired-clay">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-firedclay.txt)<br>Fired Clay | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-indigo.svg" alt="Indigo" title="--theme indigo">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-indigo.txt)<br>Indigo | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-brass.svg" alt="Brass" title="--theme brass">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-brass.txt)<br>Brass |
| [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-kyivneon.svg" alt="Kyiv Neon" title="--theme kyiv-neon">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-kyivneon.txt)<br>Kyiv Neon | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-odesadawn.svg" alt="Odesa Dawn" title="--theme odesa-dawn">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-odesadawn.txt)<br>Odesa Dawn | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-autumnvines.svg" alt="Autumn Vines" title="--theme autumn-vines">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-autumnvines.txt)<br>Autumn Vines | [<img width="152" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-saltlakes.svg" alt="Salt Lakes" title="--theme salt-lakes">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/theme-saltlakes.txt)<br>Salt Lakes |

Open a sample for its story and command. To draw Cherry Orchard, use `--theme cherry-orchard` or `Theme = PatternTheme.CherryOrchard`.

### Palettes from one color

Here is **Lviv** in Petrykivka painting with a triad built around `#195bbb`.

| Light ground | Dark ground | Primary as ground |
| :---: | :---: | :---: |
| [<img width="188" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/triadic-light.svg" alt="Light ground" title="--ground light">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/triadic-light.txt) | [<img width="188" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/triadic-dark.svg" alt="Dark ground" title="--ground dark">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/triadic-dark.txt) | [<img width="188" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/triadic-primary.svg" alt="Primary as ground" title="--ground primary">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/triadic-primary.txt) |

Choose monochrome, analogous, complementary, split-complementary, triadic or a mix with neutrals. Each comes on light and dark grounds. The primary itself can serve as the ground when both thread and outline have enough contrast.

The generator works in OKLCH and checks every color pair in five views. If the primary ink needs a lightness adjustment, the TXT gives both values. Using `Color` alone keeps the original behavior.

```sh
vizerunok palettes --color '#195bbb' --json
vizerunok generate Lviv --school petrykivka --shape card --color '#195bbb' --harmony triadic --ground dark
```

```csharp
var palettes = PaletteGenerator.Generate("#195bbb");
var choice = palettes.Single(p => p.Harmony == PaletteHarmony.Triadic && p.Ground == PaletteGround.Dark);
var card = PatternGenerator.Generate("Lviv", new()
{
    School = "petrykivka", Shape = PatternShape.Card,
    Color = choice.Primary, Harmony = choice.Harmony, Ground = choice.Ground
});
```

Use the same fields in a batch `[{"name":"Lviv","color":"#195bbb","harmony":"triadic","ground":"dark"}]`.

## Mix schools

| Embroidery and ceramics | Painting and pysanka | Beads and wood carving | Block printing, pysanka and embroidery |
| --- | --- | --- | --- |
| [![Embroidery and ceramics](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-hutsul-kosiv.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-hutsul-kosiv.txt) | [![Painting and pysanka](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-petrykivka-ruzha.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-petrykivka-ruzha.txt) | [![Beads and wood carving](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-kryvulka-rizba.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-kryvulka-rizba.txt) | [![Block printing, pysanka and embroidery](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-vybiika-lemko-poltava.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-vybiika-lemko-poltava.txt) |
| `hutsul+kosiv` | `petrykivka+ruzha` | `kryvulka+rizba` | `vybiika+lemko+poltava` |

Since 0.5.0 you can mix two or three different schools. The first sets the composition, rhythm and traditional colors. Swap the other two and the picture stays the same. A theme or custom color applies to the whole pattern. Open a cover to read its story.

```sh
vizerunok generate Lviv --school hutsul+kosiv --shape cover
```

You can also repeat the option with `--school hutsul --school kosiv`. In C#, use `new PatternOptions { Schools = ["hutsul", "kosiv"] }`. Batch items accept `"school": "hutsul+kosiv"` or `"schools": ["hutsul", "kosiv"]`.

## 36 schools

One name, Lviv, drawn in 36 traditions. Follow a school’s name for its techniques and sources.

| Pattern | School | Place | Story |
| --- | --- | --- | --- |
| <img width="80" alt="Petrykivka painting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/petrykivka.svg"> | [Petrykivka painting](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#petrykivka) | Dnipro region | A fingertip dipped in paint makes a berry. |
| <img width="80" alt="Krolevets weaving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/krolevets.svg"> | [Krolevets weaving](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#krolevets) | Sumy | The red pattern takes shape on the loom. |
| <img width="80" alt="Kosiv ceramics" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/kosiv.svg"> | [Kosiv ceramics](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#kosiv) | Kosiv, Pistyn and Kuty | Potters call the green streaks left by firing “tears”. |
| <img width="80" alt="Hutsul embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/hutsul.svg"> | [Hutsul embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#hutsul) | Hutsul region | Kosmach favors orange and red, Vorokhta blue and violet. |
| <img width="80" alt="Samchykivka painting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/samchykivka.svg"> | [Samchykivka painting](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#samchykivka) | Khmelnytskyi | The painters of Samchyky decorated even the bus stops. |
| <img width="80" alt="Trypillia pottery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/trypillia.svg"> | [Trypillia pottery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#trypillia) | Kyiv region | The culture takes its name from a village near Kyiv. |
| <img width="80" alt="Podillia embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/podillia.svg"> | [Podillia embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#podillia) | Klembivka, Vinnytsia | Writer Mykhailo Kotsiubynskyi praised the embroiderers of Klembivka in 1892. |
| <img width="80" alt="Örnek" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/ornek.svg"> | [Örnek](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#ornek) | Crimea, Ukraine | Back in Crimea, Zuleikha Bekirova taught her first group of twelve girls. |
| <img width="80" alt="Boiko embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/boiko.svg"> | [Boiko embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#boiko) | Boiko region, including Zakarpattia | The embroidery leaves some of the sleeve bare. |
| <img width="80" alt="Yavoriv toy painting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/yavoriv.svg"> | [Yavoriv toy painting](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#yavoriv) | Lviv | Yavoriv opened a school for toy makers in 1886. |
| <img width="80" alt="Volyn embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/volyn.svg"> | [Volyn embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#volyn) | Volyn | A local eight-pointed motif came to be called the Volyn star. |
| <img width="80" alt="The “forty wedges” pysanka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/sorokoklyn.svg"> | [The “forty wedges” pysanka](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#sorokoklyn) | Most regions of Ukraine | Count the “forty wedges” and you’ll usually find 48 triangles. |
| <img width="80" alt="Borshchiv embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/borshchiv.svg"> | [Borshchiv embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#borshchiv) | Borshchiv area | Small touches of color break up the black stitching. |
| <img width="80" alt="Opishnia ceramics" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/opishnia.svg"> | [Opishnia ceramics](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#opishnia) | Poltava | Opishnia had 288 working potters in 1893. |
| <img width="80" alt="Polissia embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/polissia.svg"> | [Polissia embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#polissia) | Polissia | The red stitches look like weaving. |
| <img width="80" alt="Vytynanka paper cutting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/vytynanka.svg"> | [Vytynanka paper cutting](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#vytynanka) | Podillia | Paper cutouts brightened windows and stoves. |
| <img width="80" alt="Chernihiv embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/chernihiv.svg"> | [Chernihiv embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#chernihiv) | Chernihiv | Stitch around tiny squares, then cut out their centers to let light through. |
| <img width="80" alt="The “ruzha” pysanka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/ruzha.svg"> | [The “ruzha” pysanka](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#ruzha) | Podillia | “Ruzha” can mean a rose or a mallow. |
| <img width="80" alt="Poltava embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/poltava.svg"> | [Poltava embroidery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#poltava) | Reshetylivka, Poltava | Turn the fabric and the white relief glows, then almost disappears. |
| <img width="80" alt="Bubnivka ceramics" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/bubnivka.svg"> | [Bubnivka ceramics](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#bubnivka) | Vinnytsia | Brothers Yakym and Yakiv Herasymenko made the village’s bowls famous. |
| <img width="80" alt="Reshetylivka carpets" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/kylym.svg"> | [Reshetylivka carpets](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#kylym) | Reshetylivka, Poltava | Onion skins were among the dyes used for the yarn. |
| <img width="80" alt="Lemko pysanka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/lemko.svg"> | [Lemko pysanka](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#lemko) | Lemko region | An ordinary pin draws the pattern on the eggshell. |
| <img width="80" alt="Horodok stitch" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/horodok.svg"> | [Horodok stitch](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#horodok) | Lviv | Photographs from 1887 show rows of little moons on shirts. |
| <img width="80" alt="Lizhnyk wool weaving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/lizhnyk.svg"> | [Lizhnyk wool weaving](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#lizhnyk) | Yavoriv, Hutsul region | Fulling in water shrinks a wool blanket by about a fifth. |
| <img width="80" alt="Tavriia painting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/tavriia.svg"> | [Tavriia painting](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#tavriia) | Kutsurub, Mykolaiv | Liubov Paraniuk painted a bus shelter in the colours of the coast. |
| <img width="80" alt="Ikanycha pysanka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/ikanycha.svg"> | [Ikanycha pysanka](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#ikanycha) | Mariupol, Ukraine, under Russian occupation | Photographs helped makers recreate the Azov Greeks’ pysanky. |
| <img width="80" alt="Lemko bead collar" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/kryvulka.svg"> | [Lemko bead collar](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#kryvulka) | Lemko region, now Monastyryska | Three bands of beads form a collar. |
| <img width="80" alt="Hutsul wood carving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/rizba.svg"> | [Hutsul wood carving](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#rizba) | Yavoriv, Kosiv district | The carver starts a rosette with a compass. |
| <img width="80" alt="Hutsul brasswork" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mosiazh.svg"> | [Hutsul brasswork](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#mosiazh) | Brustury, Kosiv district | Some necklace clasps measure seven centimetres across. |
| <img width="80" alt="Plakhta weaving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/plakhta.svg"> | [Plakhta weaving](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#plakhta) | Dihtiari, Chernihiv | Weavers made checked plakhtas for choirs and dance groups. |
| <img width="80" alt="Kharkiv kots carpets" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/kots.svg"> | [Kharkiv kots carpets](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#kots) | Kharkiv | On a horse blanket, gaps in the pile form part of the pattern. |
| <img width="80" alt="Sloboda gingerbread" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/panianky.svg"> | [Sloboda gingerbread](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#panianky) | Kotelva, Poltava | Beet juice turns the Christmas gingerbread pink. |
| <img width="80" alt="Bereg weaving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/bereg.svg"> | [Bereg weaving](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#bereg) | Velyki Berehy, Zakarpattia | A weaving museum opened inside the school in 1992. |
| <img width="80" alt="Gagauz carpets" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/gagauz.svg"> | [Gagauz carpets](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#gagauz) | Vynohradivka, Budjak, Ukraine | Gagauz weavers sometimes wove the couple’s names into a dowry carpet. |
| <img width="80" alt="Vybiika block printing" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/vybiika.svg"> | [Vybiika block printing](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#vybiika) | Drohobych and Sambir | Tiny nails in a wooden block printed dots on cloth. |
| <img width="80" alt="Kobolchyn smoked pottery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/kobolchyn.svg"> | [Kobolchyn smoked pottery](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#kobolchyn) | Kobolchyn, Chernivtsi | A toothed wheel traced spirals inside mixing bowls. |

## Why this pattern?

Vizerunok gives each school a score based on its key and the name. The highest score wins. For **Lviv** it is [Yavoriv toy painting](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#yavoriv), a craft from the Lviv region, as it happens. The TXT beside every picture names the school, the motifs and the reason.

The link between a name and a tradition is our invention. [See what is documented and what we interpret](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#interpretation).

## Color check

Every drawing gets two checks. The outline needs at least 3∶1 contrast against the background, and adjacent colors need a difference of at least 0.08. Compare full color, protanopia, deuteranopia, tritanopia and grayscale on the site.

Run `vizerunok check` to check all 24 named palettes. In C#, inspect `pattern.Accessibility`.

## Inside the TXT

[Read an example story](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/abstract.txt). It explains the design, names the motifs and lists the sources. The website puts the SVG and TXT in one ZIP. The story and the command you copy follow the page language.

The command line and `pattern.Explain()` choose Ukrainian if the name contains a Cyrillic letter and English otherwise. To choose a language yourself, use `--language english` or `--language ukrainian`, or call `pattern.Explain(PatternLanguage.English)` or `pattern.Explain(PatternLanguage.Ukrainian)`. The school list defaults to English.

For a batch, set `language` on an individual item to override the command. With `batch --json`, each result records the chosen `language` and keeps the stories separate in `explanation.english` and `explanation.ukrainian`.

## Build the static site

The browser draws patterns locally with the same C# engine, compiled ahead of time into `vizerunok.wasm`. Install the .NET 10 and 11 SDKs, start Docker and publish from the repository root. The repository uses SDK 11 and the WebAssembly build uses SDK 10.0.405 inside Docker. Docker Buildx runs the pinned Linux x64 compiler even on Apple silicon.

```sh
dotnet publish src/ManagedCode.Vizerunok.Site -c Release -warnaserror
```

Serve `src/ManagedCode.Vizerunok.Site/bin/Release/net10.0/publish/wwwroot` on localhost or HTTPS. Serve the module as `application/wasm` so the worker can compile it while downloading and verify its SHA-256 digest before use.

## Regenerate the examples

From the repository root, run `dotnet run --file docs/DrawExamples.cs -c Release` with the .NET 11 SDK. It draws both sets of SVG and TXT files in `docs/images/en` and `docs/images/uk`, including the four covers in each banner.

## Sources

[36 schools, motifs and references](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md) · [Contributor guide](https://github.com/managedcode/Vizerunok/blob/main/AGENTS.md)

---

<p align="center">
  <a href="https://managed-code.com">Managed Code</a><br>
  <a href="https://vizerunok.managed-code.com/">Website</a> ·
  <a href="https://github.com/managedcode/Vizerunok">GitHub</a> ·
  <a href="https://github.com/managedcode/Vizerunok/blob/main/LICENSE">MIT License</a><br>
  <sub>Copyright © 2026 Managed Code</sub>
</p>
