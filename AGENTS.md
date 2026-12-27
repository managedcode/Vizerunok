# Vizerunok

Vizerunok gives a name a Ukrainian folk pattern and explains the design in English and Ukrainian.

## Layout

- `src/ManagedCode.Vizerunok` draws SVGs and tells their stories.
- `src/ManagedCode.Vizerunok.Cli` builds the `vizerunok` .NET tool.
- `src/ManagedCode.Vizerunok.Site` runs the WebAssembly website.
- `tests/ManagedCode.Vizerunok.Tests` checks the CLI and the engine with TUnit.

## Local checks

Run these commands from the repository root with the .NET 10 SDK.

```sh
dotnet restore Vizerunok.slnx
dotnet format Vizerunok.slnx --verify-no-changes --no-restore
dotnet build Vizerunok.slnx -c Release --no-restore
dotnet test --solution Vizerunok.slnx -c Release --no-build
dotnet run --project src/ManagedCode.Vizerunok.Cli -c Release --no-build -- check
```

## Rules

- One name gets one pattern forever. Changing an existing name's output requires a major version and new golden files.
- Every picture must have a matching text file. Keep the SVG and its story together.
- Every palette must pass the color check for every kind of color vision.
- Cite a source for every fact about a tradition.
- Never use a motif that resembles a swastika.
- Write documentation in simple English.
