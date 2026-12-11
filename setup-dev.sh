#!/usr/bin/env bash
# Development environment setup for Linux (used by CI and coding agents).
# Creates a Python venv, installs dependencies, and builds the .NET solution.
#
# Usage:
#   ./setup-dev.sh              # full setup
#   ./setup-dev.sh --skip-build # skip the .NET build step

set -euo pipefail
cd "$(dirname "$0")"

SKIP_BUILD=false
for arg in "$@"; do
  case "$arg" in
    --skip-build) SKIP_BUILD=true ;;
  esac
done

# ── Python venv ──────────────────────────────────────────────────────────────
if [ ! -d venv ]; then
  echo "=== Creating Python venv ==="
  python3 -m venv venv
fi

echo "=== Installing Python dependencies ==="
# shellcheck disable=SC1091
source venv/bin/activate

pip install --quiet --upgrade pip

# Install the packages the Python tests need (pytest, beartype, etc.), which the .NET specifications that run the
# add-on's own code with the venv's Python need too: anki is Anki's own library, without its window, which the
# specifications of the Anki add-on's HTTP server open a collection file with, at the version requirements.txt pins
pip install --quiet \
  pytest \
  "$(grep -E '^anki==' requirements.txt)" \
  beartype \
  typing_extensions \
  deepdiff \
  pyperclip \
  autoslot

# ── .NET build ───────────────────────────────────────────────────────────────
if [ "$SKIP_BUILD" = false ]; then
  echo "=== Building .NET solution ==="
  dotnet build JAStudio.slnx -c Debug
fi

echo "=== Setup complete ==="
echo "To run .NET tests:    pwsh ./dev_scripts/run-the-specifications.ps1"
echo "To run Python tests:  source venv/bin/activate && pytest anki-addon/tests"
