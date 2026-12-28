# Add a pattern

[English guide](../../../docs/AddPattern.md) · [Українською](../../../docs/AddPattern.uk.md)

1. Copy [`_template`](_template) to a new folder. Use the same short lowercase key for the folder and `pattern.json`.
2. Describe the tradition, place, history, technique, objects, colours and composition in Ukrainian and English. Cite at least two sources, including evidence of regional use before 1950.
3. Put five or more drawings in `motifs/`. Use one JSON file per motif, with a grid or a list of parts, source IDs and provenance.
4. From the repository root run `vizerunok validate patterns/my-key`, `vizerunok preview patterns/my-key` and `vizerunok tables`. The guide also shows how to use the local copy of the tool.
5. Check the tile, band, repeat and both stories. Include the folder and generated README tables in your pull request.

The root shortcut `patterns` points here. Git stores the files under `src/ManagedCode.Vizerunok/patterns` so that the library and WebAssembly builds read the same data.
