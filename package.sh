#!/usr/bin/env bash
set -euo pipefail

SCRIPT_DIR="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
VERSION="$(tr -d '[:space:]' < "$SCRIPT_DIR/VERSION")"
OUTPUT="${1:-$SCRIPT_DIR/../RealRimEnergyGenerators-${VERSION}.tar.xz}"

"$SCRIPT_DIR/build.sh"
rm -f "$OUTPUT"

tar \
	--create \
	--xz \
	--file "$OUTPUT" \
	--directory "$(dirname "$SCRIPT_DIR")" \
	--exclude='*/.git' \
	--exclude='*/Source/bin' \
	--exclude='*/Source/obj' \
	"$(basename "$SCRIPT_DIR")"

echo "Packaged version $VERSION: $OUTPUT"
