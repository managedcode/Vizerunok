#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")/.."

tests=tests/ManagedCode.Vizerunok.Tests
catalogue=src/ManagedCode.Vizerunok/patterns
cli=(dotnet src/ManagedCode.Vizerunok.Cli/bin/Release/net11.0/ManagedCode.Vizerunok.Cli.dll)

# Rebuild the embedded catalogue before drawing any examples.
dotnet build "$tests" -c Release -warnaserror
"${cli[@]}" tables
for folder in "$catalogue"/*/; do
  if [[ "$folder" != "$catalogue/_template/" ]]; then
    "${cli[@]}" preview "$folder"
  fi
done

# One target writes the shared reference file.
VIZERUNOK_UPDATE_GOLDENS=1 dotnet test --project "$tests" -c Release --no-build \
  --framework net10.0 --treenode-filter '/*/*/GoldenTests/SvgHashesAreStable'
dotnet run --file docs/DrawExamples.cs -c Release
