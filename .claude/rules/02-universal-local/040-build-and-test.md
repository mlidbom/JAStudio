# Build and test

Always use `venv\Scripts\python.exe` (not bare `python`) — the venv is required for Anki and Qt.

| Task | Command |
|---|---|
| Fast .NET build (iteration) | `dotnet build JAStudio.slnx -c Debug` |
| .NET tests: the specifications, keeping each failure's message and stack trace | `.\dev_scripts\run-the-specifications.ps1` (`-Times N` to hunt a flaky one) |
| Python tests | `venv\Scripts\python.exe -m pytest` |
| Lint Python (autofix) | `venv\Scripts\ruff.exe check --fix` |
| Full validation (Definition of Done) | `.\full-build.ps1` |
| The build's warnings by rule and sproj, every sproj compiled, as `full-build.ps1` counts them | `.\dev_scripts\the-warnings-of-every-sproj.ps1` (`-Rule CA2000`, `-Counts`) |
| CI's run on a pushed commit: waits for it, and on a failure says which step failed and why the specifications failed | `.\dev_scripts\wait-for-ci.ps1` (`-Commit <sha>`, default HEAD) |
| The add-on in a real Anki, apart from Magnus's, with a copy of a profile's collection | `.\dev_scripts\start-an-anki-of-its-own.ps1` |
| Drive that Anki with no keyboard or mouse: run Python inside it | `.\dev_scripts\run-in-the-anki-of-its-own.ps1 -Code "print(mw.state)"` |

Run the fast .NET build for iteration, and `full-build.ps1` when validating completion: it builds every sproj, then
runs basedpyright and `ruff check`.

Don't run `ruff format`: it rewrites the code's own style, such as a statement on the line of its `if` or `def`, which
the lint configuration allows on purpose (E701).

## Definition of Done

A task that changes code, or anything the build or the tests read, isn't complete until:

- `.\full-build.ps1` succeeds end-to-end: .NET build with **0 warnings**, **0 basedpyright errors**, `ruff check` clean.
  The .NET build is at the strictest analysis level; the rules off, for good or until fixed, are in `.editorconfig`.
- All .NET tests pass (`.\dev_scripts\run-the-specifications.ps1`).
- All Python tests pass (`pytest`).
- **Work that reaches `main`: Magnus's JAStudio is built from it,** so he can use it at once. Magnus, 2026-12-11: "DOD
  needs to include a compiled deployed usable JASTudio". In the main checkout, after `main` moves, `dotnet build
  src\JAStudio.StandaloneHost\JAStudio.StandaloneHost.csproj -c Debug`: its output is what he starts, with Rider's run
  configuration or without, and Rider may be closed. A build can't replace the files of a JAStudio that runs: then ask him
  to close it, under the restart heading, and build once he has. The Anki add-on needs no build: his Anki loads the main
  checkout's `anki-addon/addon`.

A change to documents alone, or to comments alone, needs none of it.

Don't run the .NET tests as `dotnet test JAStudio.slnx`: when a project's specifications fail, it never runs the projects
that reference that project, and says nothing of them. One failure in Core's specifications hid UI's, UI.Views', Web's and
Mcp's, 1,053 specifications (2026-12-04). `run-the-specifications.ps1` runs each project in a `dotnet test` of its own,
as CI does.

## Python type checking

Use `.\basedpyright-wrapper.bat`, **not** bare `basedpyright` — the wrapper exists because direct
basedpyright invocation breaks IDE source navigation. Pyright runs in the IDE; basedpyright from CLI/CI.
Strict mode is on (`pyproject.toml [tool.pyright]`); don't relax it for individual files without a real
reason.
