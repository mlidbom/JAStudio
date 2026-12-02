---
paths:
  - "**/*.py"
---

# Python code conventions for JAStudio

Python is a thin Anki-integration layer being ported to C# — **don't expand Python functionality; prefer
moving logic to C#** (see [020-project-orientation.md](../../02-universal-local/020-project-orientation.md)).

## Type safety
- **Every function has complete type hints** (parameters and return). Use `typing` / `collections.abc` for
  generics.
- Satisfy basedpyright by fixing the code — never suppress (see
  [080-never-suppress-diagnostics.md](../../02-universal-local/080-never-suppress-diagnostics.md)).
- **Every file must start with `from __future__ import annotations`** — enforced by ruff
  (`isort.required-imports` in `pyproject.toml`). Missing it fails lint and can hide other type warnings.

## Asking JAStudio
- The add-on doesn't call C#: it asks Anki's primary JAStudio over HTTP (`jastudio.primary_jastudio`, from Anki's hooks
  through `jastudio.ui.asking_jastudio`), and JAStudio calls the add-on's server (`jastudio.anki_http`). What the two
  sides must agree on is their contract (`jastudio.contract_with_jastudio`, C#'s `AnkiAddOnContract`).

## Testing
- Tests are in `anki-addon/tests/`: `jaspythonutils_tests/`, and `jastudio_tests/` for the Anki add-on's own code that needs
  neither .NET nor Anki's window, such as its HTTP server for JAStudio. Follow existing pytest patterns; type-hint test
  code too. Run: `pytest`.
- Anki's modules import each other in a circle, which only resolves when `anki.collection` is the first of them to be
  imported: a package that uses Anki's library without Anki's window imports it in its `__init__.py`
  (`jastudio/anki_http/__init__.py`).

## Style
- PEP 8, 4-space indentation, line length effectively unlimited (`line-length = 320`). f-strings;
  comprehensions over `map`/`filter` where readable. **ruff** is the sole linter (`ruff check --fix`).
- Don't add comments unless they match existing style or explain genuinely complex logic; prefer
  self-documenting code; update comments when changing code.
