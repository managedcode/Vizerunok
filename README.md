# Vizerunok

**English** · [Українською](https://github.com/managedcode/Vizerunok/blob/main/README.uk.md)

[![CI](https://github.com/managedcode/Vizerunok/actions/workflows/ci.yml/badge.svg?branch=main)](https://github.com/managedcode/Vizerunok/actions/workflows/ci.yml)
[![Release](https://github.com/managedcode/Vizerunok/actions/workflows/release.yml/badge.svg?branch=main)](https://github.com/managedcode/Vizerunok/actions/workflows/release.yml)
[![NuGet ManagedCode.Vizerunok](https://img.shields.io/nuget/v/ManagedCode.Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/ManagedCode.Vizerunok)
[![NuGet Vizerunok](https://img.shields.io/nuget/v/Vizerunok.svg?style=flat-square&logo=nuget)](https://www.nuget.org/packages/Vizerunok)
[![MIT](https://img.shields.io/github/license/managedcode/Vizerunok.svg?style=flat-square)](https://github.com/managedcode/Vizerunok/blob/main/LICENSE)

**Give a name its own Ukrainian pattern and the story behind it.**

[![Four patterns for Lviv, Kyiv, Odesa and Kharkiv](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/vizerunok.svg)](https://vizerunok.managed-code.com/)

[Try your name](https://vizerunok.managed-code.com/) · [Українською](https://vizerunok.managed-code.com/uk/) · [Explore the schools and sources](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md)

## What it is

Vizerunok turns a person’s name, a city or a project into a piece of folk art. Make a square tile for an avatar, a card, a cover or a long strip for a page. Each SVG comes with a story in English or Ukrainian.

## How it works

1. **Type a name.** Capitalization and spaces at either end make no difference.
2. **See which school it picks.** You can also choose any of the traditions on the map.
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

## Add a pattern

1. Copy `patterns/_template` and give the copy a short lowercase key.
2. In `pattern.json`, describe the tradition in both languages and cite local evidence from before 1950.
3. Put at least five drawings in `motifs/`, one file per motif, each with a source and provenance.
4. Run `vizerunok validate patterns/my-key`, then `vizerunok preview patterns/my-key` and `vizerunok tables`.
5. Review the pictures and stories. Open a pull request with the folder and updated tables.

[Step-by-step guide with examples](https://github.com/managedcode/Vizerunok/blob/main/docs/AddPattern.md)

## Schools of ornament

Select a picture to read the story or a name to open the sources. “Under review” marks an older entry that still lacks sufficient historical evidence.

<!-- patterns:start -->

| Pattern | School | Region | Use |
| --- | --- | --- | --- |
| [<img width="80" alt="Petrykivka painting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/petrykivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/petrykivka/preview/tile.en.txt) | [Petrykivka painting](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/petrykivka/pattern.json) | Middle Dnipro region | Painters decorated whitewashed house walls with flowers and berries. |
| [<img width="80" alt="Krolevets weaving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/krolevets/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/krolevets/preview/tile.en.txt) | [Krolevets weaving](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/krolevets/pattern.json) | Sivershchyna | Red bands run across the ends of white ceremonial towels. |
| [<img width="80" alt="Kosiv ceramics" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kosiv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kosiv/preview/tile.en.txt) | [Kosiv ceramics](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kosiv/pattern.json) | Hutsul region | Potters outlined and coloured motifs on bowls and stove tiles. |
| [<img width="80" alt="Hutsul embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/hutsul/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/hutsul/preview/tile.en.txt) | [Hutsul embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/hutsul/pattern.json) | Hutsul region | Dense bands decorate the shoulder panels of shirts. |
| [<img width="80" alt="Samchykivka painting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/samchykivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/samchykivka/preview/tile.en.txt) | [Samchykivka painting](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/samchykivka/pattern.json) (under review) | Volyn and Podillia borderland | Painters filled sections of house walls with large plant forms. |
| [<img width="80" alt="Trypillia pottery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/trypillia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/trypillia/preview/tile.en.txt) | [Trypillia pottery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/trypillia/pattern.json) | Carpathians to the Dnipro | Painted bands follow the curves of clay vessels. |
| [<img width="80" alt="Podillia embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/podillia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/podillia/preview/tile.en.txt) | [Podillia embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/podillia/pattern.json) | Eastern Podillia | Embroiderers counted threads to lay patterns on shirt sleeves. |
| [<img width="80" alt="&#214;rnek" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/ornek/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/ornek/preview/tile.en.txt) | [&#214;rnek](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/ornek/pattern.json) | Crimea | Makers combine signs in embroidery, weaving and pottery. |
| [<img width="80" alt="Boiko embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/boiko/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/boiko/preview/tile.en.txt) | [Boiko embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/boiko/pattern.json) | Boiko region | Stitches secure pleats and leave part of the sleeve plain. |
| [<img width="80" alt="Yavoriv toy painting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/yavoriv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/yavoriv/preview/tile.en.txt) | [Yavoriv toy painting](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/yavoriv/pattern.json) | Yavoriv area of Galicia | Brushstrokes decorate the bodies and wheels of wooden toys. |
| [<img width="80" alt="Volyn embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/volyn/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/volyn/preview/tile.en.txt) | [Volyn embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/volyn/pattern.json) | Volyn | Women embroidered stars on shirts, including the cuffs. |
| [<img width="80" alt="The “forty wedges” pysanka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/sorokoklyn/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/sorokoklyn/preview/tile.en.txt) | [The “forty wedges” pysanka](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/sorokoklyn/pattern.json) | Multiple regions of Ukraine | Wax lines divide the shell into triangular fields before dyeing. |
| [<img width="80" alt="Borshchiv embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/borshchiv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/borshchiv/preview/tile.en.txt) | [Borshchiv embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/borshchiv/pattern.json) | Western Podillia | Dark wool embroidery covers the sleeves of hemp shirts. |
| [<img width="80" alt="Opishnia ceramics" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/opishnia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/opishnia/preview/tile.en.txt) | [Opishnia ceramics](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/opishnia/pattern.json) | Poltava region | Coloured slip forms patterns inside bowls. |
| [<img width="80" alt="Polissia embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/polissia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/polissia/preview/tile.en.txt) | [Polissia embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/polissia/pattern.json) | Polissia | Rows of counted stitches form bands on shirts. |
| [<img width="80" alt="Vytynanka paper cutting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/vytynanka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/vytynanka/preview/tile.en.txt) | [Vytynanka paper cutting](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/vytynanka/pattern.json) | Podillia and other regions | Paper cutouts brightened walls, windows, beams and stoves. |
| [<img width="80" alt="Chernihiv embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/chernihiv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/chernihiv/preview/tile.en.txt) | [Chernihiv embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/chernihiv/pattern.json) | Chernihiv region | Cutwork leaves small openings in embroidered shirts. |
| [<img width="80" alt="The “ruzha” pysanka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/ruzha/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/ruzha/preview/tile.en.txt) | [The “ruzha” pysanka](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/ruzha/pattern.json) (under review) | Podillia | Wax preserves the rays of a star on a dyed egg. |
| [<img width="80" alt="Poltava embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/poltava/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/poltava/preview/tile.en.txt) | [Poltava embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/poltava/pattern.json) | Poltava region | Raised white stitches decorate white shirts and dresses. |
| [<img width="80" alt="Bubnivka ceramics" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/bubnivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/bubnivka/preview/tile.en.txt) | [Bubnivka ceramics](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/bubnivka/pattern.json) | Eastern Podillia | Potters draw lines of coloured slip inside bowls. |
| [<img width="80" alt="Reshetylivka carpets" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kylym/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kylym/preview/tile.en.txt) | [Reshetylivka carpets](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kylym/pattern.json) | Poltava region | Weavers fill wool carpets with plant motifs. |
| [<img width="80" alt="Lemko pysanka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/lemko/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/lemko/preview/tile.en.txt) | [Lemko pysanka](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/lemko/pattern.json) (under review) | Lemko region | A pin draws drops of wax into petals on the eggshell. |
| [<img width="80" alt="Horodok stitch" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/horodok/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/horodok/preview/tile.en.txt) | [Horodok stitch](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/horodok/pattern.json) | Horodok area of Galicia | Rows of embroidered crescents decorate shirts. |
| [<img width="80" alt="Lizhnyk wool weaving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/lizhnyk/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/lizhnyk/preview/tile.en.txt) | [Lizhnyk wool weaving](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/lizhnyk/pattern.json) | Hutsul region | Bands of wool form a thick blanket that could be part of a dowry. |
| [<img width="80" alt="Tavriia painting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/tavriia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/tavriia/preview/tile.en.txt) | [Tavriia painting](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/tavriia/pattern.json) (under review) | Northern Black Sea coast | The account describes waves painted on pale walls. |
| [<img width="80" alt="Ikanycha pysanka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/ikanycha/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/ikanycha/preview/tile.en.txt) | [Ikanycha pysanka](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/ikanycha/pattern.json) | Azov coast | Wax lines protect parts of the egg through successive dye baths. |
| [<img width="80" alt="Lemko bead collar" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kryvulka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kryvulka/preview/tile.en.txt) | [Lemko bead collar](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kryvulka/pattern.json) | Lemko region | Three bands of beads form a wide collar worn around the neck. |
| [<img width="80" alt="Hutsul wood carving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/rizba/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/rizba/preview/tile.en.txt) | [Hutsul wood carving](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/rizba/pattern.json) | Hutsul region | Carvers cut geometric ornaments into wooden utensils. |
| [<img width="80" alt="Hutsul brasswork" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/mosiazh/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/mosiazh/preview/tile.en.txt) | [Hutsul brasswork](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/mosiazh/pattern.json) | Hutsul region | Chased designs decorate the two halves of necklace clasps. |
| [<img width="80" alt="Plakhta weaving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/plakhta/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/plakhta/preview/tile.en.txt) | [Plakhta weaving](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/plakhta/pattern.json) | Chernihiv region | Weavers fill checks with motifs on a wrap worn at the waist. |
| [<img width="80" alt="Kharkiv kots carpets" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kots/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kots/preview/tile.en.txt) | [Kharkiv kots carpets](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kots/pattern.json) | Sloboda Ukraine | Areas with and without pile form a design on a horse blanket. |
| [<img width="80" alt="Sloboda gingerbread" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/panianky/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/panianky/preview/tile.en.txt) | [Sloboda gingerbread](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/panianky/pattern.json) (under review) | Sloboda Ukraine | Bakers pipe curls of icing on Christmas gingerbread. |
| [<img width="80" alt="Bereg weaving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/bereg/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/bereg/preview/tile.en.txt) | [Bereg weaving](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/bereg/pattern.json) (under review) | Bereg, Transcarpathia | Weavers pick out bands of plant motifs on cloth. |
| [<img width="80" alt="Gagauz carpets" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/gagauz/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/gagauz/preview/tile.en.txt) | [Gagauz carpets](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/gagauz/pattern.json) (under review) | Budjak | Rows of bouquets fill dowry carpets, sometimes alongside the couple’s names. |
| [<img width="80" alt="Vybiika block printing" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/vybiika/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/vybiika/preview/tile.en.txt) | [Vybiika block printing](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/vybiika/pattern.json) | Eastern Galicia | Printers repeat a block across cloth for garments. |
| [<img width="80" alt="Kobolchyn smoked pottery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kobolchyn/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kobolchyn/preview/tile.en.txt) | [Kobolchyn smoked pottery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kobolchyn/pattern.json) (under review) | Bukovyna | Potters roll a toothed wheel inside mixing bowls to make spirals. |

<!-- patterns:end -->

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

[Schools, motifs and references](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md) · [Contributor guide](https://github.com/managedcode/Vizerunok/blob/main/AGENTS.md)

---

<p align="center">
  <a href="https://managed-code.com">Managed Code</a><br>
  <a href="https://vizerunok.managed-code.com/">Website</a> ·
  <a href="https://github.com/managedcode/Vizerunok">GitHub</a> ·
  <a href="https://github.com/managedcode/Vizerunok/blob/main/LICENSE">MIT License</a><br>
  <sub>Copyright © 2026 Managed Code</sub>
</p>
