#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
VERSION="$(tr -d '[:space:]' < "$SCRIPT_DIR/VERSION")"
ABOUT_VERSION="$(sed -n 's:.*<modVersion>\([^<]*\)</modVersion>.*:\1:p' "$SCRIPT_DIR/About/About.xml" | head -n 1)"

if ! command -v dotnet >/dev/null 2>&1
then
	echo "Error: dotnet was not found in PATH." >&2
	exit 1
fi

if [[ -z "$VERSION" || ! "$VERSION" =~ ^[0-9]+\.[0-9]+\.[0-9]+$ ]]
then
	echo "Error: VERSION must contain a semantic version such as 1.0.7." >&2
	exit 1
fi

if [[ "$ABOUT_VERSION" != "$VERSION" ]]
then
	echo "Error: VERSION ($VERSION) does not match About/About.xml ($ABOUT_VERSION)." >&2
	exit 1
fi

rm -rf "$SCRIPT_DIR/Source/bin" "$SCRIPT_DIR/Source/obj"
rm -f \
	"$SCRIPT_DIR/Assemblies/RealRim.Energy.dll" \
	"$SCRIPT_DIR/Assemblies/RealRim.Energy.pdb"

dotnet restore "$SCRIPT_DIR/RealRim.Energy.sln"
dotnet build "$SCRIPT_DIR/RealRim.Energy.sln" --configuration Release --no-restore

if [[ ! -f "$SCRIPT_DIR/Assemblies/RealRim.Energy.dll" ]]
then
	echo "Error: build completed without producing Assemblies/RealRim.Energy.dll." >&2
	exit 1
fi

echo "Built version $VERSION: $SCRIPT_DIR/Assemblies/RealRim.Energy.dll"
