# Repository structure

The root holds JAStudio's .NET source, the Anki add-on beside it, and the corpus beside both (since 2026-12-03).

- `src/` — JAStudio, the .NET program: a folder for each sproj. Solution: `JAStudio.slnx` at the root
- `anki-addon/` — the Anki add-on, in Python: `addon/` is exactly what Anki loads, `tests/` its tests
- `corpus/` — the corpus repository, a submodule
- `user-files/` — JAStudio's user files, each checkout's own, which git ignores: the configuration, the window places
  and the workspace's state. The standalone JAStudio makes the folder when it starts on a checkout
- `dev_docs/`, `dev_scripts/` — the documents and the tools for developing JAStudio
- The repository's Python environment at the root: `venv/`, `pyproject.toml`, `pytest.ini`, `requirements.txt`,
  `typings/` and the basedpyright wrapper. It serves the add-on, its tests, the Python dev scripts and the Anki of its own

## .NET — a folder for each sproj under `src/`, side by side

The solution folders of `JAStudio.slnx` group the sprojs by concept, as below; on disk each sproj is a folder of `src/`.

- Hosts — the programs
  - `JAStudio.StandaloneHost/` — the standalone JAStudio, the JAStudio Magnus works in: JAStudio with its workspace
    window, as a program of its own, started on a source checkout. It calls the Anki that runs beside it over HTTP (see
    `dev_docs/standalone-jastudio.md`)
  - `JAStudio.HeadlessHost/` — the headless JAStudio: JAStudio without Anki or a screen, serving JAStudio's MCP server
    (see `dev_docs/jastudio-mcp.md`)
  - `JAStudio.SourceCheckouts/` — `SourceCheckout`, the one place in the code that knows where things are in a source
    checkout, such as the corpus checkout and the user files. The hosts, the MCP gateway and the specifications ask it
    rather than spell out a path
- `JAStudio.Core/` — pure domain logic; no UI / Anki / Python dependencies
- `JAStudio.UI/` — Avalonia UI (Views in `.axaml`, ViewModels in `.cs`)
- `JAStudio.Web/` — in-process Kestrel/Blazor card-rendering server (see `dev_docs/web-rendering-architecture.md`)
- `JAStudio.Anki/` — C#-side Anki integration: Anki's functions, called over HTTP, and Anki's collection database
- `JAStudio.Dictionary/` — Japanese dictionary integration
- Audio
  - `JAStudio.TextToSpeech/` — JAStudio's own TTS: the tts-providers (Azure, Google), voices and settings (see
    `dev_docs/text-to-speech.md`)
  - `JAStudio.Audio/` — decoding, comparing and playing audio, with SoundFlow, for the UI
  - `Mp3LoudnessNormalization/` — brings MP3 files to ReplayGain's reference loudness as mp3gain does, byte for byte;
    knows nothing of JAStudio (see `dev_docs/mp3-loudness-normalization.md`)
- Mcp — JAStudio's MCP server (`JAStudio.Mcp/`), how the running JAStudios announce themselves
  (`JAStudio.Mcp.Discovery/`), and Claude's gateway to them (`JAStudio.Mcp.Gateway/`)
- `*.Specifications/` sprojs, each beside the sproj it specifies (`JAStudio.Core.Specifications/`,
  `JAStudio.UI.Specifications/`, …) — xUnit v3 black-box specs
- `JAStudio.UI.Views.Specifications/` — specs that open the windows themselves, on Avalonia's headless platform
  (`SpecificationOpeningWindows`). Each window a spec renders lands in `RenderedWindows/<name>.png` in its output folder:
  render a window you built and read the image to see it. A process of its own, since the headless platform takes over
  the UI dispatcher that `JAStudio.UI.Specifications` relies on.

## Python — the Anki add-on

- Source: `anki-addon/addon/`, the folder Anki loads: its packages `jastudio/` and `jaspythonutils/`
- Tests: `anki-addon/tests/`

## Generated / third-party / off-limits — do not hand-edit

- `typings/` — type stubs for the Python libraries that ship none: `autoslot`'s
- `anki-addon/addon/_lib/` — bundled third-party Python libs, which `anki-addon/copy_libraries.ps1` copies from the venv,
  excluded from lint/typecheck
- `corpus/` — **the corpus repository** (`JAStudioData`), a submodule: the corpus notes, the import profiles, the
  readings mappings and the media layer, itself with the media submodules `media/commercial-01` and `media/commercial-02`.
  Excluded from lint/typecheck/search. It's JAStudio's own data, which the code reads and writes, not third-party code.
  Change it only as part of work that changes what the code expects of it, and commit it with that work: see
  [045-committing-with-the-corpus-repository.md](045-committing-with-the-corpus-repository.md). Its submodule's name is
  still `src/jas_database`, the path it had until 2026-12-03: git keeps each clone of it under `.git/modules/<name>`
- `.github/workflows/` — CI configuration; don't modify without explicit permission
- Build artifacts: `bin/`, `obj/`, `venv/`, `.vs/`, `CopilotIndices/`
