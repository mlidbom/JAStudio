# Build and test

Always use `venv\Scripts\python.exe` (not bare `python`) — the venv is required for Anki and Qt.

| Task | Command |
|---|---|
| Fast .NET build (iteration) | `dotnet build JAStudio.slnx -c Debug` |
| .NET tests | `dotnet test JAStudio.slnx --verbosity quiet` |
| The specifications, keeping each failure's message and stack trace | `.\dev_scripts\run-the-specifications.ps1` (`-Times N` to hunt a flaky one) |
| Python tests | `venv\Scripts\python.exe -m pytest` |
| Lint Python (autofix) | `venv\Scripts\ruff.exe check --fix` |
| Full validation (Definition of Done) | `.\full-build.ps1` |
| The add-on in a real Anki, apart from Magnus's, with a copy of a profile's collection | `.\dev_scripts\start-an-anki-of-its-own.ps1` |
| Drive that Anki with no keyboard or mouse: run Python inside it | `.\dev_scripts\run-in-the-anki-of-its-own.ps1 -Code "print(mw.state)"` |

Run the fast .NET build for iteration, and `full-build.ps1` when validating completion: it builds every sproj, then
runs basedpyright and `ruff check`.

Don't run `ruff format`: it rewrites the code's own style, such as a statement on the line of its `if` or `def`, which
the lint configuration allows on purpose (E701).

## Definition of Done

A task that changes code, or anything the build or the tests read, isn't complete until:

- `.\full-build.ps1` succeeds end-to-end: .NET build clean, **0 basedpyright errors**, `ruff check` clean.
- All .NET tests pass (`dotnet test JAStudio.slnx`).
- All Python tests pass (`pytest`).

A change to documents alone, or to comments alone, needs none of it.

## Python type checking

Use `.\basedpyright-wrapper.bat`, **not** bare `basedpyright` — the wrapper exists because direct
basedpyright invocation breaks IDE source navigation. Pyright runs in the IDE; basedpyright from CLI/CI.
Strict mode is on (`pyproject.toml [tool.pyright]`); don't relax it for individual files without a real
reason.
