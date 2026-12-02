# Build and test

Always use `venv\Scripts\python.exe` (not bare `python`) — the venv is required for Anki/Qt/pythonnet.

| Task | Command |
|---|---|
| Fast .NET build (iteration) | `dotnet build JAStudio.slnx -c Debug` |
| .NET tests | `dotnet test JAStudio.slnx --verbosity quiet` |
| The specifications, keeping each failure's message and stack trace | `.\dev_scripts\run-the-specifications.ps1` (`-Times N` to hunt a flaky one) |
| Python tests | `venv\Scripts\python.exe -m pytest` |
| Lint Python (autofix) | `ruff check --fix` |
| Format Python | `ruff format` |
| Full validation (Definition of Done) | `.\full-build.ps1` |
| The add-on in a real Anki, apart from Magnus's, with a copy of a profile's collection | `.\dev_scripts\start-an-anki-of-its-own.ps1` |
| Drive that Anki with no keyboard or mouse: run Python inside it | `.\dev_scripts\run-in-the-anki-of-its-own.ps1 -Code "print(mw.state)"` |

Run the fast .NET build for iteration. Run `full-build.ps1` only when validating completion or when the .NET
API surface changed — it does .NET build → regenerate Python type stubs → run basedpyright, so stubs need
regenerating whenever the API surface changes.

## Definition of Done

A task that changes code, or anything the build or the tests read, isn't complete until:

- `.\full-build.ps1` succeeds end-to-end: .NET build clean, stubs regenerated, **0 basedpyright errors**.
- All .NET tests pass (`dotnet test JAStudio.slnx`).
- All Python tests pass (`pytest`).

A change to documents alone, or to comments alone, needs none of it.

## Python type checking

Use `.\basedpyright-wrapper.bat`, **not** bare `basedpyright` — the wrapper exists because direct
basedpyright invocation breaks IDE source navigation. Pyright runs in the IDE; basedpyright from CLI/CI.
Strict mode is on (`pyproject.toml [tool.pyright]`); don't relax it for individual files without a real
reason.
