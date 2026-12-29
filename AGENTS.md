# Vizerunok Contributor Guide

## Scope

Vizerunok gives a name a Ukrainian folk pattern and explains the design in Ukrainian or English.
Keep the engine, tool, site and tests in this solution. Follows [MCAF](https://mcaf.managed-code.com/).

## Conversations (Self-Learning)

Read the latest request before starting. Fold lasting owner corrections into the relevant rule here.
Keep one-off instructions out of this guide. `CLAUDE.md` points here so both tools follow the same rules.

## Commands

Install the .NET 10 and 11 SDKs. Run the checks in order from the repository root with SDK 11. The library, its tests and the profiling harness target both frameworks. Build and test the CLI, including its Native AOT packages and framework-dependent fallback, on .NET 11. Only site publishing needs Docker with Buildx and Linux x64 support, including on Apple silicon. The worker comparison uses Node.js 24.

```sh
dotnet restore Vizerunok.slnx
dotnet format Vizerunok.slnx --verify-no-changes --no-restore
dotnet build Vizerunok.slnx -c Release --no-restore -warnaserror
dotnet run --project src/ManagedCode.Vizerunok.Cli -c Release --no-build -- validate
DOTNET_GCHeapHardLimit=C0000000 dotnet test --solution Vizerunok.slnx -c Release --no-build --max-parallel-test-modules 1 --maximum-parallel-tests 3
dotnet run --project eng/Profile.csproj -c Release --no-build -f net10.0 -- one
dotnet run --project eng/Profile.csproj -c Release --no-build -f net11.0 -- one
dotnet run --project src/ManagedCode.Vizerunok.Cli -c Release --no-build -- check
dotnet publish src/ManagedCode.Vizerunok.Site -c Release -warnaserror
dotnet run --project tests/Wasm -c Release --no-build | node tests/Wasm/compare.mjs src/ManagedCode.Vizerunok.Site/bin/Release/net10.0/publish/wwwroot
```

The local test command runs the two large test matrices in sequence, with a 3 GiB managed heap limit per process. Each profiling command draws 2,000 distinct inputs in a fresh process. Compare the SVG hashes, CPU time, bytes allocated per draw and managed heap change after collection.

Build the pages with Astro from the data and pictures that `Atlas` exports, and keep one Native AOT WebAssembly generator. Keep the compiler, runtime and Emscripten pinned. Before deploying, run the published worker and compare SVG and TXT bytes with CoreCLR for both languages, every school, mixes and all settings.

Serve `src/ManagedCode.Vizerunok.Site/bin/Release/net10.0/publish/wwwroot` on localhost or HTTPS with `application/wasm`. Check both languages, keyboard use, typing, downloads, shared links and fallback with the module blocked at the root and under `/Vizerunok/`. Review at 360, 768, 1440 and 1920 px.

## Pattern contributions

- Each school lives in one folder under `src/ManagedCode.Vizerunok/patterns`, also available as `patterns/` at the root. Copy `_template` and follow [the guide](docs/AddPattern.md) or [the Ukrainian guide](docs/AddPattern.uk.md). The build embeds the JSON automatically. Ordinary additions and transcriptions need no C# edits.
- Historical patterns are repeatable community ornaments from a documented region. Use `documented` for local use before 1950 attested by a museum object or scholarly record. A heritage listing alone is insufficient for this status. Keep traditions known from later evidence or accounts as `recorded` and give the year of the earliest record found. Both statuses participate in name selection. Exclude individual artworks, personal styles and recent inventions from this group. A revival must continue documented historical objects.
- Modern patterns (`modern`) are new or modernised repeatable designs. Credit the author, year, place and basis, and explain publication rights. Reserve `original` for modern drawings made for Vizerunok and cite the subject.
- Cite every fact and drawing. Preserve published names, mark missing names, omit unsourced meanings and distinguish interpretations from transcriptions with a precise object or plate reference. Check both languages against the original sources. Require five or more distinct, sourced motifs and two distinct non-Wikipedia pages per entry. For `recorded`, one accessible non-Wikipedia source cited in `earliest` suffices. Include a relevant Wikipedia article when available as a reading aid.
- Construct motifs with at most 48 points per polygon and 160 polygon points per motif across all versions and variants. Validate each folder. Run `./eng/regenerate.sh` to refresh both README tables, previews, golden hashes and documentation pictures with their stories. Include the generated files in the change. CI checks the folders, template and generated files.

## Preferences

### Likes

- Work, commit and push directly on `main`. Keep unrelated edits intact.
- Release the library `ManagedCode.Vizerunok` and the tool `Vizerunok` from one commit at the same version from `Directory.Build.props`. The library does not wait for Mac machines. When a Mac job finds none, the tool follows after “Re-run failed jobs”.
- Test each Native AOT tool on its own platform against the `any` fallback for identical bytes and exit codes. Publish the `Vizerunok` pointer last.
- Keep the site and both READMEs complete in Ukrainian and English. Write documentation in simple English and natural Ukrainian.
- Show real output first. Use absolute raw GitHub image URLs in the NuGet README.

### Dislikes

- Never mention competing products.
- Never use a motif that resembles a swastika.
- Avoid invented history. Cite a source for every fact about a tradition. Mark modern interpretations clearly and use “often read as” for symbols.

## Code Quality Skills

Use `.codex/skills` for the work in hand. Use `modern-csharp` for C#, `tunit` for tests, `format` for formatting, `quality-ci` for checks and `mcaf` for contributor rules. Follow `.editorconfig` and keep warnings as errors.

Use `blazing-fast-dotnet` ([Egor Bogatov’s BlazingFastDotnet](https://github.com/EgorBo/BlazingFastDotnet)) to profile hot paths and measure CPU time and allocations before and after performance changes.

## Design Rules

- The map always shows Ukraine in its internationally recognized borders, with Crimea. Export one coordinate-driven map for the generator and school index. Keep the land visible, labels transparent and leaders clear of one another and of tiles and labels. Keep schools without a single location separate.
- Pair every pin with its tile for keyboard, pointer and touch input. Keep targets at least 44 px, map tiles at least 56 px and map labels at least 12 px. Check the wide atlas and the narrow map and grid when adding schools.
- Use one spacing rhythm between sections. Keep commands copyable on one line and wrap only between complete options with their values.
- One text, one language. Keep every story, caption, tooltip and document in its chosen language. English uses transliterated motif names with their meanings and no Cyrillic. Ukrainian uses Ukrainian motif names and decimal commas. Preserve user input, Vizerunok, school keys, commands, links, color values and standard names. Language links may use their own names. Keep source titles and authors as published in the data and Ukrainian output. Use their English names when available in English output.
- Choose Ukrainian for names containing a Cyrillic letter and English otherwise, unless a language is specified. The site uses the page language for the story, download and command. Test every school, style, figure, shape and theme in both languages.
- Keep the school count divisible by four so the site can frame all four sides equally.
- A pinned version always gives a name the same pattern. Only historical schools enter automatic selection, including figure and batch choices. Select modern patterns by key. Before 1.0, adding historical schools may change the automatic choice. Changing an existing name’s output requires new golden files and a major version after 1.0.
- In a mix of two to five schools, the first sets the composition, rhythm and traditional palette. Treat partners as a set, draw each school with its own pen and credit every motif and source.
- Compose every multi-cell picture as one ornament. Start with a scheme from the lead school, give the main motif room, keep accents rhythmic on one ground and finish the edges. Describe the composition in the story and document each school's choices in both guides.
- Draw no blocks. A motif made of a few big squares, rhombuses, triangles, chevrons or cubes does not belong in the atlas. Counted motifs take 27 cells or more with an outline, an inner filling and small companions. Painted, carved and cut motifs use petals, stems and strokes.
- Review every school in both styles. Simplify small cells, keep dense grids to two or three colors and verify repeats and bands in a seamless 2 × 2 tiling.
- Every picture has a matching TXT. Keep the SVG and its story together.
- Always run the color check. Every named palette and generated harmony must pass in all five views. Keep `Color` alone stable and report primary ink adjustments in both story languages.
- Export a distinct 1200 × 630 PNG and TXT for every page from the engine artwork and bundled Fixel. Keep each PNG at most 300 KB. Use the same hashed image URL in Open Graph, Twitter and JSON-LD. Cover the card with ornaments and put a white square with the words in the middle. Both languages share the drawing and differ only in the words. The first page says “Vizerunok” or «Візерунок», and an ornament page says the name of its ornament. Check readability at 300 px and keep the logo and pattern visible in a centered square crop.
- In counted embroidery, weaving and beadwork, never put a pale tint between two neighbouring colours. Use solid contrasting inks. Check traditional, natural and managed palettes.
- Aim for the feel of a real vyshyvanka with a stylish, modern cut. Use white space and strong Fixel type. Keep the interface ink (#17120f) on white. Reserve color for patterns, swatches, the logo star and the caret. Only the shirt panel takes its color from the pattern. Check text contrast at 4.5∶1 or better.
- Start each visit and reload with an empty field and a random example in the page language. Change both name and palette each time. Use all color themes, never black and white. Stop rotation on interaction or reduced motion.
- Keep the address clean while editing. Apply shared patterns once and remove the fragment. Ignore old pattern links on reload. Carry chosen settings across language changes.
- Publish one language per page, English at `/` and Ukrainian at `/uk/`. Put every text about an ornament on the site itself: what it is, where it comes from, the evidence, the drawing of each motif and all sources. Render it in static HTML. Use only engine data for school facts. Pass the page language to `Explain`.
- Keep Figure and Format alongside Style (Abstract or Natural), Roundness (Sharp to Round) and Calm (Busy to Calm). Keep palette swatches fixed. Only the school changes the traditional swatch. Offer national and multicolor palettes and a custom color.
- One page answers one search. The home page owns “Ukrainian ornaments”, `patterns/` “Ukrainian patterns”, `create/` “pattern generator”, and each ornament its own name. Put these words in the title, the H1 and the first lines, in both languages, and never build a second page for the same search.
- `summary()` in `src/lib/site.js` writes the search description of an ornament: its name, land, look and what the page gives, within 165 characters. A folded section must show its text as soon as it opens, also before a visitor types a name.
- Keep one catalogue in the menu, “Ornaments”, with three orders (oblast, kind, drawing) and the same search in each. `patterns/` is the order by drawing. The 3D shirt always offers white and black linen through the sun and moon switch, on the first page too.
- Call the tool “generator” («генератор») everywhere. `patterns/` offers one seamless tile per ornament, the same in both languages. Look at the tile of a new ornament and sort it in `src/lib/patterns.json`.
- Keep the site static, with bundled assets and no CDN. The only outside script is Google Tag Manager in `src/layouts/Page.astro`. Never send it a name, a color or anything else a visitor types. When you add or remove a counter, a cookie or stored data, update the terms page in both languages. Change `SiteUrl` in `src/ManagedCode.Vizerunok.Site/ManagedCode.Vizerunok.Site.csproj` for a new domain. Publish regenerates the canonical URL, social metadata, JSON-LD, sitemap, robots and llms.txt. Give every page its own share picture. After each deployment `pages.yml` sends the sitemap pages to IndexNow, so keep the key file in `public`.

## Ownership Map

- `src/ManagedCode.Vizerunok` draws SVGs, checks colors and tells their stories.
- `src/ManagedCode.Vizerunok.Cli` builds the `vizerunok` .NET tool and writes file pairs.
- `src/ManagedCode.Vizerunok.Site` holds the Astro site. `Atlas` exports its data, pictures and share cards, and `src` holds the pages, components and scripts in both languages. Its worker verifies the module and creates ZIP downloads. `.github/workflows/pages.yml` deploys the static output.
- `src/ManagedCode.Vizerunok.Wasm` exports the engine through a UTF-8 buffer. Its Dockerfile builds `vizerunok.wasm` and the Emscripten loader. `tests/Wasm` compares the published worker with CoreCLR.
- `tests/ManagedCode.Vizerunok.Tests` checks the CLI and engine with TUnit.
- `patterns/` holds research, citations, labels, palettes, composition choices and drawings. Keep the background guides in `docs/Schools.md` and `docs/Schools.uk.md` and the examples in `docs/images` in sync.
