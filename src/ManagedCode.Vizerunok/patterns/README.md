# Add a pattern

[English guide](../../../docs/AddPattern.md) · [Українською](../../../docs/AddPattern.uk.md)

1. Copy [`_template`](_template) to a new folder. Use the same short lowercase key for the folder and `pattern.json`.
2. Cite the place. For `documented`, show local use before 1950. For `recorded`, give the year of the later record or account. For `modern`, give the author, year, basis and publication rights. Cite two distinct pages besides Wikipedia, or one accessible page for `recorded`.
3. Put five or more drawings in `motifs/`. Use one JSON file per motif, with a grid or a list of parts, source IDs and provenance.
4. From the repository root run `vizerunok validate patterns/my-key` and `./eng/regenerate.sh`. The guide also shows how to use the local copy of the tool.
5. Check the tile, band, repeat and both stories. Include the folder and generated README tables in your pull request.

The root shortcut `patterns` points here. Git stores the files under `src/ManagedCode.Vizerunok/patterns` so that the library and WebAssembly builds read the same data.
