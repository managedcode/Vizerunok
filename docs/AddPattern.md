# Add a pattern

[Українською](AddPattern.uk.md) · [Copy the example](../src/ManagedCode.Vizerunok/patterns/_template) · [See the Volyn folder](../src/ManagedCode.Vizerunok/patterns/volyn)

One folder describes one pattern, called a *school* in the tool. A motif is a repeatable element such as a star on a cuff. Save all files as UTF-8.

## 1. Check the evidence and copy the example

Cite the place of manufacture and distinguish it from the place where someone collected the object. Supply at least five distinct, sourced motifs. Open each source to make sure readers can reach it. Use two independent pages besides Wikipedia for `documented` and `modern`. One page besides Wikipedia is enough for `recorded`. Include a relevant Wikipedia article as extra reading when available.

- **Historical, documented before 1950** (`documented`). A museum record, study or book must show that a local community used the ornament before 1950. Keep the date of the object separate from the publication year. A register entry alone is insufficient.
- **Historical, recorded later** (`recorded`). Use this for a folk tradition when the earliest evidence you found dates from 1950 or later, or when a later account describes earlier use. A single article or interview can suffice. A name can select either kind of historical pattern.
- **Modern** (`modern`). Credit a new or modernised design to its author. Document where and when it was made, what inspired it and why it may be published. Choose it by key with `--school my-key`. A name alone selects one to five historical schools.

Open a terminal in the folder containing `Vizerunok.slnx`. With the .NET 10 and 11 SDKs, build the local tool once **before editing**.

```sh
dotnet build src/ManagedCode.Vizerunok.Cli -c Release
```

Copy the entire `_template` folder in your file manager. The folder `patterns` at the root is a shortcut to `src/ManagedCode.Vizerunok/patterns`. Use the full path if the shortcut is unavailable. On macOS or Linux you can run this command. Replace `my-key` everywhere with your own key.

```sh
cp -R src/ManagedCode.Vizerunok/patterns/_template src/ManagedCode.Vizerunok/patterns/my-key
```

Use a lowercase Latin letter first, followed by lowercase letters, digits or hyphens, up to 64 characters in all. Set `key` in the copy of `pattern.json` to the folder name. Leave `_template` untouched. The build finds every other folder automatically.

## 2. Fill in the research in pattern.json

Keep the double quotes, square brackets and commas of the example. There is no comma after the last item. When using the examples below, replace the whole field inside the existing file. Leave the outer braces in place. Keep the `$schema` links for editors that can check JSON as you type. Use a top-level `_comment` for an explanation to the next editor. Replace all the example material, including the Volyn references.

**Start with `sources`.** Give each source a short, unique `id` such as `s1`. Copy the published `title`, `author`, publication `year` and direct `url`. Use `null` without quotes for an unknown author or year. Choose `Museum` for an object record, `Article` for research, `Book` for an album or book, `Register`, `Encyclopedia`, `Wikipedia` or `News`. Use `Website` for other supporting material. In `supports`, say exactly what the reader will find and give a page, inventory number or figure where possible.

For each published field that contains Cyrillic, add the corresponding English title (`english.title`) or author’s name (`english.author`). Each value in the `english` object must include at least one Latin letter and no Cyrillic.

Write each fact in `en` and `uk` with its own `sources` list. Keep the English free of Cyrillic. Use Ukrainian words and Ukrainian letters in `uk`. An example from [the study cited as s1 in the template](https://eprints.oa.edu.ua/2921/1/Bendiuk%20Nataliia.pdf) shows the format.

```json
"usage": {
  "en": "Women embroidered stars on shirts, including the cuffs.",
  "uk": "Зірками вишивали жіночі сорочки, зокрема манжети.",
  "sources": ["s1"]
}
```

| Field | What to write |
| --- | --- |
| `title`, `label`, `craft` | Full name, short map name and kind of work. |
| `short` | After `title` add `"short": {"en": "ritual towels of Krolevets", "uk": "обрядові рушники Кролевця"}` with your own wording. Use a nominative noun phrase based on the cited facts. Both fields are required, each on one line, up to 60 characters without a final full stop. Use no Cyrillic in `en` or Latin letters in `uk`. The caption uses `School.Short` directly. Only `en` and `uk` go here. |
| `region`, `oblast`, `place` | Ethnographic region, administrative area and the documented village or district. Give a representative point in `lat` and `lon` as decimal numbers with a dot. Cite the location in `place`. |
| `description`, `history` | Explain what the ornament looks like. Give each historical fact a separate entry with `year` and sources. Use `null` for an undated account. |
| `technique`, `usage` | Explain how a person made it, then name the object, the part decorated and how the design sits there. |
| `colors`, `palettes` | Describe the documented colours in words. Choose screen equivalents for each role below. |
| `schemes`, `schemeSources` | Choose the closest layouts and cite the objects or descriptions that informed the choice. Use `Repeat` for a field, `Bands` for horizontal rows, `Medallion` for a centre in a narrow frame, `Radial` for a ring of twelve tiles or `Axis` for mirrored columns between side borders. |

**What the ornament decorates.** For every status, choose one `acceptance.object` key from `shirts`, `rushnyky`, `carpets`, `runners`, `kerchiefs`, `belts`, `cloth`, `blankets`, `collars`, `pottery`, `wood`, `metal`, `eggs`, `walls`, `stoves`, `paper`, `facades` or `gingerbread`.

**Historical.** Set `acceptance.status` to `documented` or `recorded`. Both require a repeatable community ornament. Set `repeatable` to `true` and both `singleAuthor` and `recentInvention` to `false`. Exclude individual artworks, personal styles and recent inventions. For a revival add `"revival": true` and `"continuesHistoricalObjects": true`. Explain the link to earlier objects in the history.

In `earliest`, describe the oldest evidence you found in both languages and cite it in `sources`. For `documented`, cite the museum record, study or book and give a `year` before 1950. For `recorded`, cite at least one source besides Wikipedia. Use the year of the record or account, up to and including the current year. If a 2018 interview recalls an older custom, give `2018` and explain what the speaker remembered. The recording date tells us when someone wrote about the custom. Its beginnings may be much older.

Keep the wording of a date range in both languages and use its last possible year as the numeric bound, for example `1900` for the late nineteenth century. Use negative years for BCE. Year zero is invalid.

**Modern.** Replace the whole `acceptance` object. Use exactly `status` (`modern`), `object`, `repeatable` (`true`), `author`, `year`, `basis` and `rights`. Write `author` and `basis` as `{en, uk, sources}`. Identify the older ornament, plant or place behind the design. Give the creation year as an integer. In `rights` use only `en` and `uk` to explain permission to publish the drawing. Keep the cited `place` at the top level. See the [fictional example](../tests/ManagedCode.Vizerunok.Tests/Fixtures/test-modern/pattern.json).

## 3. Draw one motif per file

Keep at least five distinct files in `motifs/`. Name them `01.json`, `02.json` and so on. The tool reads them in filename order. Keep old filenames when correcting an existing drawing.

- Use the local `name` as published, with transliteration and a short translation in English. If the source gives no name, remove `name` and write `"unnamed": true`. Describe the visible shapes in `description`. Add `meaning` only with published support and qualify it as “often read as”.
- Choose `Round`, `Square` or `Triangular` for `figure` according to the overall shape. Use `Any` for an unclassified plant or bird.
- Set the required `subject` to `Geometric`, `Plants`, `Animals` or `Things` according to what the motif shows. A round flower can have `"figure": "Round", "subject": "Plants"`. Only a request can use `Any` as a subject.
- Put the supporting IDs in `sources` and copy one of their exact URLs into `provenance.url`. Use `interpretation` for your own rendering from a description, including the sample drawings here. Use `transcription` only after comparing the drawing directly with an object or plate. Supply `museum` and `inventory`, or `publication` and `plate`, plus bilingual `date` and `place` in `provenance`. Record any uncertain or damaged area honestly.
- Only in a modern pattern, use `original` for a motif drawn for Vizerunok. Its cited `url` must document the subject of the drawing.
- Set `pen` once in `pattern.json`. Counted work uses `stitch`, `weave` or `bead`. For drawn work choose `brush`, `glaze`, `carve`, `print`, `cut` or `wax`. The natural style uses this technique for the marks.

### Counted work

Find the shortest complete repeat. Count the threads, squares or beads across and down. Copy one row at a time from the top left. Use the same number of rows and columns, up to 96. Pad a short side with background cells and check the spacing in the repeat. Preserve leading zeros by keeping each row inside quotes. Avoid hooked arms that repeat every quarter-turn without mirror symmetry. The validator rejects these grids because they can resemble a swastika.

In counted embroidery, weaving and beadwork use solid colours. Never put a pale intermediate tint between neighbouring colours. For example, use red and thin black or blue details on white for Polissia. Roles can touch across repeats, so the validator checks every combination in the traditional, natural and managed palettes. It rejects a colour with OKLab lightness of at least 0.70 within 0.05 of the blend of two other colours at that lightness when the endpoints differ by at least 0.25 in lightness.

In `palettes`, choose five `#RRGGBB` colours. Each digit points to one role. `0` is `ground`, `1` is `main`, `2` is `second`, `3` is `accent` and `4` is `line`. Match the fabric first. Give the main shape a clear difference in lightness. Two roles can share one ink. The following practice diamond has a contrasting centre.

```json
"drawing": {
  "grid": ["00100", "01110", "11211", "01110", "00100"]
}
```

### Free-hand work

Construct the motif from simple shapes. Never trace a photograph. Use at most 48 points per polygon and 160 polygon points in the entire motif, including `versions` and `variants`. The limit covers `polygon`, `flat` and `eye`. Draw on a square divided into 24 units each way. The centre is `[0,0]`. Left and top are −12, right and bottom are 12. Draw large areas first and details last. Each part uses a colour `role` and an ordered list of numbers called `args`. This practice drawing puts a dot over a diamond.

```json
"drawing": {
  "parts": [
    {"shape":"polygon","role":1,"args":[0,-10, 9,0, 0,10, -9,0]},
    {"shape":"dot","role":2,"args":[0,0,3]}
  ]
}
```

For `polygon` write pairs of horizontal and vertical positions around the edge. For `line` put the width before the pairs. For `curve` give width, start, two control points and end. For `dot` give the centre and radius. For `ring` give radius and width. A `petal` takes the clockwise angle from the top, start and end distances, width, pointed tip (1 or 0) and centre coordinates. See `05.json` in the template.

**Replacing an older interpretation.** Keep the file position and any `term` index. Replace `drawing` and remove obsolete `versions`, `variants`, `choices`, `cutout` and `flatSmall` from that file. Update the description, sources and provenance. The exported versions preserve size, technique and calm settings. The choice lists select among the original natural variations. A simple grid or list of parts suffices for a new transcription. Three special parts calculate geometry as it changes. `spiral` takes width, centre, radius, turns, start angle and direction (1 or −1). `beads` takes an arc design number from 0 to 5. `wedges` takes an empty list and rounds adjoining wedges together.

Try `vizerunok surprise --mix blend --styles 2 --subject plants`. One selects a single historical school and Blend selects two to five. Also try `vizerunok surprise --mix free --invent true`. Free allows modern schools, any scheme and checked palettes. Check that the story distinguishes mirrored fragments from whole motifs.

## 4. Check the folder and generate the pictures

These commands read files directly. With an installed tool that includes these commands, `vizerunok validate patterns/my-key` is the short form of the first command.

```sh
dotnet run --project src/ManagedCode.Vizerunok.Cli -c Release --no-build -- validate patterns/my-key
dotnet run --project src/ManagedCode.Vizerunok.Cli -c Release --no-build -- preview patterns/my-key
dotnet run --project src/ManagedCode.Vizerunok.Cli -c Release --no-build -- tables
```

A failure gives the file and field. Fix it and repeat. Exit code 0 means the checks passed. Omit the folder after `validate` to check every entry. The colour check considers five kinds of colour vision. The tool can adjust inks to keep touching shapes legible.

Open `preview/tile.svg`, `band.svg` and `repeat.svg`. Each has a Ukrainian `.txt` and an English `.en.txt`. Lay out four copies of each band and repeat in a two-by-two square. Check that the motifs meet at both joins. A motif that reaches both side edges is a good candidate for a border. Check small tiles in both styles. Regenerate after edits.

## 5. Review and submit

From the repository root run `./eng/regenerate.sh` to rebuild the catalogue, refresh both README tables and all previews, write the SVG golden hashes and draw the documentation pictures with their stories. Review the diff, especially any changed hashes. Regeneration is separate from `validate`. Check every theme for your key after rebuilding.

```sh
dotnet run --project src/ManagedCode.Vizerunok.Cli -c Release --no-build -- check --school my-key
```

Can a reader open the sources, identify the object, date and region, and verify every name and claim in both languages? Does each transcription match the original, including empty cells and orientation? Are the repeats continuous and the small details clear? Exclude any motif resembling a swastika. Reviewers open the links and check the claims. The tool checks fields, URL format, citations, drawings and colours offline.

Open a pull request with `src/ManagedCode.Vizerunok/patterns/my-key/` including `preview/`, `README.md` and `README.uk.md`. Use the full folder path when selecting files in Git, since Git tracks the shortcut separately. Mention the strongest evidence and any uncertainties. One folder is a complete submission. Maintainers group additions for the site's four equal borders and review the reference pictures before release.
