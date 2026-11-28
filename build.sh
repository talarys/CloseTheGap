#!/usr/bin/env bash
# Build Close the Gap and package it for Unity Mod Manager.
#
# Usage:
#   WrathPath="/path/to/Pathfinder Wrath of the Righteous - Enhanced Edition" ./build.sh
#   ./build.sh --install
#
# WrathPath must point to the game folder that contains Wrath_Data.
# --install also copies the built mod into <WrathPath>/Mods/CloseTheGap.

set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
INSTALL=0

for arg in "$@"; do
    case "$arg" in
        --install|-i) INSTALL=1 ;;
        -h|--help)
            sed -n '2,11p' "${BASH_SOURCE[0]}"
            exit 0
            ;;
        *)
            echo "Unknown argument: $arg" >&2
            exit 1
            ;;
    esac
done

if [[ -z "${WrathPath:-}" ]]; then
    echo "WrathPath is not set." >&2
    echo "Set it to the game folder containing Wrath_Data, for example:" >&2
    echo '  export WrathPath="/mnt/s/Games/Pathfinder Wrath of the Righteous - Enhanced Edition"' >&2
    exit 1
fi

if [[ ! -d "$WrathPath/Wrath_Data" ]]; then
    echo "WrathPath does not look like the game folder: $WrathPath" >&2
    echo "Expected to find $WrathPath/Wrath_Data" >&2
    exit 1
fi

if command -v msbuild >/dev/null 2>&1; then
    MSBUILD=msbuild
elif command -v xbuild >/dev/null 2>&1; then
    MSBUILD=xbuild
else
    echo "MSBuild was not found in PATH." >&2
    echo "Install MSBuild or Mono, or run inside an environment that provides it." >&2
    exit 1
fi

export WrathPath
"$MSBUILD" "$ROOT/CloseTheGap.sln" /t:Build /p:Configuration=Release /v:minimal

OUT="$ROOT/CloseTheGap/bin/Release"
INFO="$ROOT/CloseTheGap/Info.json"
VERSION="$(sed -n 's/.*"Version"[[:space:]]*:[[:space:]]*"\([^"]*\)".*/\1/p' "$INFO" | head -n 1)"

if [[ -z "$VERSION" ]]; then
    echo "Could not read the version from $INFO" >&2
    exit 1
fi

mkdir -p "$ROOT/PublishOutput"
ZIP="$ROOT/PublishOutput/CloseTheGap-$VERSION.zip"
rm -f "$ZIP"

if command -v zip >/dev/null 2>&1; then
    (cd "$OUT" && zip -9 -j "$ZIP" CloseTheGap.dll CloseTheGap.pdb Info.json)
    echo "Package: $ZIP"
else
    echo "zip was not found; skipping package creation." >&2
    echo "Build output: $OUT" >&2
fi

if [[ "$INSTALL" -eq 1 ]]; then
    MODS_DIR="$WrathPath/Mods/CloseTheGap"
    mkdir -p "$MODS_DIR"
    cp -f "$OUT/CloseTheGap.dll" "$OUT/CloseTheGap.pdb" "$OUT/Info.json" "$MODS_DIR/"
    rm -f "$MODS_DIR"/*.cache "$MODS_DIR"/*.cache.pdb
    echo "Installed: $MODS_DIR"
fi

echo "Built Close the Gap $VERSION"
