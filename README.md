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
2. **See which historical school it picks.** You can also choose any school by key.
3. **Adjust the shapes and colors.** With a pinned version, the same name and settings always give you the same picture.

**0.8.0 changes which pattern a name can get.** The catalogue now has 40 entries. We removed seven keys, added eleven and revised existing drawings and colours. Even a name with a fixed school can look different. Pin the earlier version to reproduce a saved picture. See the [evidence and changes](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#changes).

**0.7.0 changes the default composition.** In a comparison with 0.5.0, all 2,000 sample names got a new cover. Every name kept its school and its single tile, byte for byte. Before 1.0, pin the version as well as the school to reproduce an older cover.

## Quick start

### From the terminal

Install with the .NET 10 or 11 SDK. On supported platforms the SDK selects a self-contained Native AOT executable. Elsewhere it selects the `net10.0` tool, which also runs on .NET 11 when .NET 10 is absent.

```sh
dotnet tool install --global Vizerunok
vizerunok generate Lviv --shape cover
```

Look for `Lviv-cover.svg` and `Lviv-cover.txt` in the current folder. Run `vizerunok schools` to see the school keys. Filter with `vizerunok schools --group historical` or `vizerunok schools --group modern`. The JSON list includes `group`, also available as `School.Group` in C#.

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
| [![Embroidery and ceramics](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-hutsul-kosiv.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-hutsul-kosiv.txt) | [![Painting and pysanka](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-petrykivka-hutsul-pysanka.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-petrykivka-hutsul-pysanka.txt) | [![Beads and wood carving](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-kryvulka-rizba.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-kryvulka-rizba.txt) | [![Block printing, pysanka and embroidery](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-vybiika-lemko-poltava.svg)](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/mix-vybiika-lemko-poltava.txt) |
| `hutsul+kosiv` | `petrykivka+hutsul-pysanka` | `kryvulka+rizba` | `vybiika+lemko+poltava` |

Since 0.5.0 you can mix two or three different schools. The first sets the composition, rhythm and traditional colors. Swap the other two and the picture stays the same. A theme or custom color applies to the whole pattern. Open a cover to read its story.

```sh
vizerunok generate Lviv --school hutsul+kosiv --shape cover
```

You can also repeat the option with `--school hutsul --school kosiv`. In C#, use `new PatternOptions { Schools = ["hutsul", "kosiv"] }`. Batch items accept `"school": "hutsul+kosiv"` or `"schools": ["hutsul", "kosiv"]`.

## Add a pattern

1. Copy `patterns/_template` and give the copy a short lowercase key.
2. Cite the place and two non-Wikipedia pages. For `documented` show local use before 1950. For `modern` give the author, year, basis and publication rights.
3. Put at least five drawings in `motifs/`, one file per motif, each with a source and provenance.
4. Run `vizerunok validate patterns/my-key` and `./eng/regenerate.sh`.
5. Review the pictures and stories. Open a pull request with the folder and updated tables.

[Step-by-step guide with examples](https://github.com/managedcode/Vizerunok/blob/main/docs/AddPattern.md)

## Schools of ornament

A name picks a historical pattern. Choose a new or modernised design by its key with `--school KEY`. Select a picture to read the story or a name to open the sources. The [guide](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md) gives the earliest evidence, the source of each drawing and its relationship to the original. Trypillia is listed separately as archaeological ornament.

<!-- patterns:start -->

### Historical patterns

| Pattern | School | Region | Use |
| --- | --- | --- | --- |
| [<img width="80" alt="Petrykivka painting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/petrykivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/petrykivka/preview/tile.en.txt) | [Petrykivka painting](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/petrykivka/pattern.json) | Middle Dnipro region | Painters decorated whitewashed house walls with flowers and berries. |
| [<img width="80" alt="Krolevets weaving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/krolevets/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/krolevets/preview/tile.en.txt) | [Krolevets weaving](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/krolevets/pattern.json) | Sivershchyna | Red bands run across the ends of white ceremonial towels. |
| [<img width="80" alt="Kosiv ceramics" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kosiv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kosiv/preview/tile.en.txt) | [Kosiv ceramics](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kosiv/pattern.json) | Hutsul region | Potters outlined and coloured motifs on bowls and stove tiles. |
| [<img width="80" alt="Hutsul embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/hutsul/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/hutsul/preview/tile.en.txt) | [Hutsul embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/hutsul/pattern.json) | Hutsul region | Dense bands decorate the shoulder panels of shirts. |
| [<img width="80" alt="Trypillia archaeological ornament" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/trypillia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/trypillia/preview/tile.en.txt) | [Trypillia archaeological ornament](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/trypillia/pattern.json) | Upper and Middle Dniester | Curves and closed shapes recur on painted pottery. |
| [<img width="80" alt="Klembivka nyz embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/podillia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/podillia/preview/tile.en.txt) | [Klembivka nyz embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/podillia/pattern.json) | Eastern Podillia | Embroidery covers the shoulder insets, the middle of the yoke, the strip down the chest and the cuffs. On men’s shirts it fills the front, the collar and the cuffs. |
| [<img width="80" alt="&#214;rnek" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/ornek/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/ornek/preview/tile.en.txt) | [&#214;rnek](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/ornek/pattern.json) | Crimea | Makers combine signs in embroidery, weaving and pottery. |
| [<img width="80" alt="Boiko embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/boiko/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/boiko/preview/tile.en.txt) | [Boiko embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/boiko/pattern.json) | Boiko region | Stitches secure pleats and leave part of the sleeve plain. |
| [<img width="80" alt="Yavoriv toy painting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/yavoriv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/yavoriv/preview/tile.en.txt) | [Yavoriv toy painting](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/yavoriv/pattern.json) | Yavoriv area of Galicia | Brushstrokes decorate the bodies and wheels of wooden toys. |
| [<img width="80" alt="Volyn embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/volyn/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/volyn/preview/tile.en.txt) | [Volyn embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/volyn/pattern.json) | Volyn | Stars were embroidered on women’s shirts and men’s cuffs, and small repeats on the front and collar of a man’s shirt. |
| [<img width="80" alt="Borshchiv embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/borshchiv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/borshchiv/preview/tile.en.txt) | [Borshchiv embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/borshchiv/pattern.json) | Western Podillia | The sleeve is embroidered from the shoulder down: a wide band on top, rows of flowers or slanting stripes below. Narrow strips run along the front. On a man’s shirt from Lanivtsi, strips of small flowers on white cloth run down to a dense band at the hem of the sleeve. |
| [<img width="80" alt="Opishnia ceramics" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/opishnia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/opishnia/preview/tile.en.txt) | [Opishnia ceramics](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/opishnia/pattern.json) | Poltava region | Coloured slip forms patterns inside bowls. |
| [<img width="80" alt="Polissia embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/polissia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/polissia/preview/tile.en.txt) | [Polissia embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/polissia/pattern.json) | Polissia | The bands cross the shoulders, sleeves, cuffs, collar and hem of shirts. |
| [<img width="80" alt="Vytynanka paper cutting" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/vytynanka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/vytynanka/preview/tile.en.txt) | [Vytynanka paper cutting](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/vytynanka/pattern.json) | Ukraine, including Podillia | Paper cutouts brightened walls, windows, beams and stoves. |
| [<img width="80" alt="Chernihiv embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/chernihiv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/chernihiv/preview/tile.en.txt) | [Chernihiv embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/chernihiv/pattern.json) | Chernihiv region | Dense bands lie on the shoulders, single flowers are scattered over the sleeves, and a border runs along the hem. |
| [<img width="80" alt="Poltava embroidery" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/poltava/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/poltava/preview/tile.en.txt) | [Poltava embroidery](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/poltava/pattern.json) | Poltava region | Raised white stitches decorate white shirts and dresses. |
| [<img width="80" alt="Bubnivka ceramics" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/bubnivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/bubnivka/preview/tile.en.txt) | [Bubnivka ceramics](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/bubnivka/pattern.json) | Eastern Podillia | Potters draw lines of coloured slip inside bowls. |
| [<img width="80" alt="Poltava floral carpets of Reshetylivka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kylym/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kylym/preview/tile.en.txt) | [Poltava floral carpets of Reshetylivka](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kylym/pattern.json) | Poltava region | The flowers fill the field of a wool carpet. A garland often runs round the border. |
| [<img width="80" alt="Lemko pysanka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/lemko/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/lemko/preview/tile.en.txt) | [Lemko pysanka](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/lemko/pattern.json) | Lemko region | A pin draws drops of wax into petals, rays and needles on the eggshell. |
| [<img width="80" alt="Horodok stitch" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/horodok/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/horodok/preview/tile.en.txt) | [Horodok stitch](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/horodok/pattern.json) | Horodok area of Galicia | Rows of embroidered crescents decorate shirts. |
| [<img width="80" alt="Lizhnyk wool weaving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/lizhnyk/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/lizhnyk/preview/tile.en.txt) | [Lizhnyk wool weaving](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/lizhnyk/pattern.json) | Hutsul region | Bands of wool form a thick blanket that could be part of a dowry. |
| [<img width="80" alt="Ikanycha pysanka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/ikanycha/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/ikanycha/preview/tile.en.txt) | [Ikanycha pysanka](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/ikanycha/pattern.json) | Azov coast | Plant forms repeat around the egg. The photographs give no individual village for these details. |
| [<img width="80" alt="Lemko bead collar" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kryvulka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kryvulka/preview/tile.en.txt) | [Lemko bead collar](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kryvulka/pattern.json) | Lemko region | Women wore the curved bead collar at the neck. |
| [<img width="80" alt="Hutsul wood carving" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/rizba/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/rizba/preview/tile.en.txt) | [Hutsul wood carving](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/rizba/pattern.json) | Hutsul region | Carvers cut geometric ornaments into wooden utensils. |
| [<img width="80" alt="Hutsul brasswork" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/mosiazh/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/mosiazh/preview/tile.en.txt) | [Hutsul brasswork](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/mosiazh/pattern.json) | Hutsul region | Chased designs decorate the two halves of necklace clasps. |
| [<img width="80" alt="Plakhty of Chernihiv region" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/plakhta/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/plakhta/preview/tile.en.txt) | [Plakhty of Chernihiv region](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/plakhta/pattern.json) | Chernihiv region | Weavers fill checks with motifs on a wrap worn at the waist. |
| [<img width="80" alt="Kharkiv kots carpets" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kots/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kots/preview/tile.en.txt) | [Kharkiv kots carpets](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kots/pattern.json) | Sloboda Ukraine | People laid kots rugs on floors, benches and sledges, hung them on walls and covered horses with them. On the horse blanket sparse tufts form a raised design on smooth cloth. |
| [<img width="80" alt="Bereg weaving and cross-stitch" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/bereg/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/bereg/preview/tile.en.txt) | [Bereg weaving and cross-stitch](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/bereg/pattern.json) | Bereg, Transcarpathia | Weavers pick out bands of plant motifs on cloth. |
| [<img width="80" alt="Vybiika block printing" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/vybiika/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/vybiika/preview/tile.en.txt) | [Vybiika block printing](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/vybiika/pattern.json) | Eastern Galicia | Printers repeat a block across cloth for garments. |
| [<img width="80" alt="Wall towels of the Azov Greeks" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/azov-greek/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/azov-greek/preview/tile.en.txt) | [Wall towels of the Azov Greeks](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/azov-greek/pattern.json) | Azov region | They decorated the walls of the house. Small wall pieces of 60 to 80 cm were called takhma or tokhma. |
| [<img width="80" alt="Azov Bulgarian silk towels" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/hirsivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/hirsivka/preview/tile.en.txt) | [Azov Bulgarian silk towels](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/hirsivka/pattern.json) | Azov coast | Bulgarian households hung decorative towels on walls and at windows. |
| [<img width="80" alt="Bird motifs of Holovanivsk district" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/holovanivsk/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/holovanivsk/preview/tile.en.txt) | [Bird motifs of Holovanivsk district](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/holovanivsk/pattern.json) | Kirovohrad region | Paired birds occupy the shoulders. Small flowers line the collar. |
| [<img width="80" alt="Hutsul pysanky of the Kosiv area" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/preview/tile.en.txt) | [Hutsul pysanky of the Kosiv area](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/hutsul-pysanka/pattern.json) | Hutsul region | The bands cross on the egg from Moskalivka. On the Pistyn egg triangles fill the space between bands. On an egg from Kosiv horses walk between them. |
| [<img width="80" alt="Shirtfront from Kozatska Sloboda" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kozatska/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kozatska/preview/tile.en.txt) | [Shirtfront from Kozatska Sloboda](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kozatska/pattern.json) | Lower Dnipro | The man’s shirt is embroidered on the front and the cuffs. Red bands with triangles and combs run along the edges of the cuff. |
| [<img width="80" alt="Black pendant embroidery of Kucha" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kucha/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kucha/preview/tile.en.txt) | [Black pendant embroidery of Kucha](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kucha/pattern.json) | Eastern Podillia | Embroidery covers the shoulder insets, the cuffs and the upper part of the sleeves. Narrow stripes run down the front and the back. |
| [<img width="80" alt="Zaporizhzhia scroll bands" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/malynivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/malynivka/preview/tile.en.txt) | [Zaporizhzhia scroll bands](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/malynivka/pattern.json) | Steppe | Two bands cross the sleeve above separate sprigs. |
| [<img width="80" alt="Shirts and a white rushnyk from Mykolaiv oblast" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/mykolaiv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/mykolaiv/preview/tile.en.txt) | [Shirts and a white rushnyk from Mykolaiv oblast](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/mykolaiv/pattern.json) | Steppe | Shirts, among them one for a man, and a rushnyk 220 &#215; 50 cm. |
| [<img width="80" alt="Narodychi woven icon towels" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/narodychi/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/narodychi/preview/tile.en.txt) | [Narodychi woven icon towels](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/narodychi/pattern.json) | Central Polissia | The patterned hanging measures 526 by 27 cm. |
| [<img width="80" alt="Carpets with roses from Odesa oblast" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/odesa-kylym/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/odesa-kylym/preview/tile.en.txt) | [Carpets with roses from Odesa oblast](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/odesa-kylym/pattern.json) | Black Sea region | The Levadivka carpet was made for a wall. |
| [<img width="80" alt="Red woven rushnyky of Pereiaslav" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/pereiaslav/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/pereiaslav/preview/tile.en.txt) | [Red woven rushnyky of Pereiaslav](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/pereiaslav/pattern.json) | Middle Dnipro | A long towel for the home. This one stayed in use from 1880 to 1961. |
| [<img width="80" alt="Shoulder bands of Putyla" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/putyla/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/putyla/preview/tile.en.txt) | [Shoulder bands of Putyla](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/putyla/pattern.json) | Bukovynian Hutsul region | The album’s table assigns most of these designs to the shoulder of the shirt. Toothed diamonds from Storonets-Putyliv belong to the sleeve. |
| [<img width="80" alt="Rudivka sleeve, 1914" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/rudivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/rudivka/preview/tile.en.txt) | [Rudivka sleeve, 1914](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/rudivka/pattern.json) | Slobozhanshchyna | A line of small flowers runs beside the long branches on the sleeve. |
| [<img width="80" alt="Painted bowls of Smotrych" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/smotrych/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/smotrych/preview/tile.en.txt) | [Painted bowls of Smotrych](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/smotrych/pattern.json) | Podillia | The painting covers the inside of bowls. Smotrych potters also made toys, candlesticks and duck-shaped butter dishes. |
| [<img width="80" alt="Embroidered towels of Subotiv" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/subotiv/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/subotiv/preview/tile.en.txt) | [Embroidered towels of Subotiv](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/subotiv/pattern.json) | Middle Dnipro | Ten embroidered bands run across the end. |
| [<img width="80" alt="Rose sleeves from the Volnovakha area" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/volnovakha/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/volnovakha/preview/tile.en.txt) | [Rose sleeves from the Volnovakha area](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/volnovakha/pattern.json) | Steppe | Roses run across the upper sleeve and stand apart below the gathers. |
| [<img width="80" alt="Three-part sleeve of Zastavna" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/zastavna/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/zastavna/preview/tile.en.txt) | [Three-part sleeve of Zastavna](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/zastavna/pattern.json) | Bukovyna | The album’s table sorts the designs by the part of the shirt: shoulder, puckered band, sleeve, chest and back. The little churches belong to the shoulder, the spiders to the band, the medallion to the sleeve. |
| [<img width="80" alt="Zhubrovychi shirts with woven hems" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/zhubrovychi/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/zhubrovychi/preview/tile.en.txt) | [Zhubrovychi shirts with woven hems](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/zhubrovychi/pattern.json) | Central Polissia | A broad sleeve field contrasts with the narrow band at the hem. |
| [<img width="80" alt="Red tree rushnyky of Zolotonosha" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/zolotonosha/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/zolotonosha/preview/tile.en.txt) | [Red tree rushnyky of Zolotonosha](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/zolotonosha/pattern.json) | Middle Dnipro | The central stem rises between two narrow flowering borders. |

### Modern patterns

| Pattern | School | Region | Use |
| --- | --- | --- | --- |
| [<img width="80" alt="Tulip and feather grass of Askania-Nova" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/askania/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/askania/preview/tile.en.txt) | [Tulip and feather grass of Askania-Nova](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/askania/pattern.json) · Vizerunok, 2026 | Kherson steppe | Drawn as a repeat for cloth and paper. |
| [<img width="80" alt="Vineyards of Chersonesos" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/chersonesos/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/chersonesos/preview/tile.en.txt) | [Vineyards of Chersonesos](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/chersonesos/pattern.json) · Vizerunok, 2026 | Crimea | Drawn as a repeat for cloth and tiles. |
| [<img width="80" alt="Kyiv chestnut" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kashtan/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/kashtan/preview/tile.en.txt) | [Kyiv chestnut](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/kashtan/pattern.json) · Vizerunok, 2026 | Kyiv | Drawn as a repeat for paper and cloth. |
| [<img width="80" alt="Cherry from Melitopol" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/melitopol/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/melitopol/preview/tile.en.txt) | [Cherry from Melitopol](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/melitopol/pattern.json) · Vizerunok, 2026 | Azov steppe | Drawn as a repeat for cloth and paper. |
| [<img width="80" alt="Stone vyshyvanka, for Nova Kakhovka" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/nova-kakhovka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/nova-kakhovka/preview/tile.en.txt) | [Stone vyshyvanka, for Nova Kakhovka](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/nova-kakhovka/pattern.json) · Vizerunok, 2026 | Lower Dnipro | Drawn as a repeat for facades, tiles and cloth. |
| [<img width="80" alt="Steppe peony of the Luhansk region" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/pivoniia/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/pivoniia/preview/tile.en.txt) | [Steppe peony of the Luhansk region](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/pivoniia/pattern.json) · Vizerunok, 2026 | Luhansk steppe | Drawn as a repeat for kerchiefs and cloth. |
| [<img width="80" alt="Samchykivka, new drawing" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/samchykivka/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/samchykivka/preview/tile.en.txt) | [Samchykivka, new drawing](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/samchykivka/pattern.json) · Vizerunok, 2026 | Southern Volyn | In Samchyky the painting covers house walls, fences and bus stops. This version is drawn as a repeat for walls, cloth and paper. |
| [<img width="80" alt="Salt of Soledar" src="https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/soledar/preview/tile.svg">](https://raw.githubusercontent.com/managedcode/Vizerunok/main/src/ManagedCode.Vizerunok/patterns/soledar/preview/tile.en.txt) | [Salt of Soledar](https://github.com/managedcode/Vizerunok/blob/main/src/ManagedCode.Vizerunok/patterns/soledar/pattern.json) · Vizerunok, 2026 | Donbas | Drawn as a repeat for cloth, tiles and paper. |

<!-- patterns:end -->

## Why this pattern?

Vizerunok gives each historical school a score based on its key and the name. The highest score wins. For **Lviv** it is [Yavoriv toy painting](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#yavoriv), a craft from the Lviv region, as it happens. The TXT beside each picture explains the selection and describes the motifs.

The link between a name and a tradition is our invention. [See what is documented and what we interpret](https://github.com/managedcode/Vizerunok/blob/main/docs/Schools.md#interpretation).

## Color check

Every drawing gets two checks. The outline needs at least 3∶1 contrast against the background, and adjacent colors need a difference of at least 0.08. Compare full color, protanopia, deuteranopia, tritanopia and grayscale on the site.

Run `vizerunok check` to check all 24 named palettes. In C#, inspect `pattern.Accessibility`.

## Inside the TXT

[Read an example story](https://raw.githubusercontent.com/managedcode/Vizerunok/main/docs/images/en/abstract.txt). It explains the design, gives motif names where documented and lists the sources. The website puts the SVG and TXT in one ZIP. The story and the command you copy follow the page language.

The command line and `pattern.Explain()` choose Ukrainian if the name contains a Cyrillic letter and English otherwise. To choose a language yourself, use `--language english` or `--language ukrainian`, or call `pattern.Explain(PatternLanguage.English)` or `pattern.Explain(PatternLanguage.Ukrainian)`. The school list defaults to English.

For a batch, set `language` on an individual item to override the command. With `batch --json`, each result records the chosen `language` and keeps the stories separate in `explanation.english` and `explanation.ukrainian`.

## Build the static site

The browser draws patterns locally with the same C# engine, compiled ahead of time into `vizerunok.wasm`. Astro lays out the pages. Install the .NET 10 and 11 SDKs and Node.js 24, start Docker and publish from the repository root. The repository uses SDK 11 and the WebAssembly build uses SDK 10.0.405 inside Docker. Docker Buildx runs the pinned Linux x64 compiler even on Apple silicon.

```sh
dotnet publish src/ManagedCode.Vizerunok.Site -c Release -warnaserror
```

Serve `src/ManagedCode.Vizerunok.Site/bin/Release/net10.0/publish/wwwroot` on localhost or HTTPS. Serve the module as `application/wasm` so the worker can compile it while downloading and verify its SHA-256 digest before use.

Send `{"schools":true}` to the WebAssembly module for a single JSON string containing an array of `{key, en, uk, group}` entries. An empty request still returns `key, en, uk` triples for the editor.

## Regenerate the examples

With the .NET 10 and 11 SDKs installed, run `./eng/regenerate.sh` from the repository root. It updates both README tables, every preview, the SVG golden hashes and both sets of documentation pictures and stories.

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
