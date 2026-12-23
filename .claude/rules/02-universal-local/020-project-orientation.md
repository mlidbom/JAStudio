# Project orientation

JAStudio, for Japanese-language study with **Anki**: a **.NET** program of its own, and an **Anki add-on** in Python that
talks with it over HTTP.

- **C# / .NET 11 is the primary language.** UI (Avalonia), business logic (Core) and Anki integration all live in
  `src/`. Solution: `JAStudio.slnx` at the repo root.
- **Python 3.13 is a thin integration layer with Anki only: the Anki add-on.** The project is actively porting UI/business
  logic from Python to C# — **don't expand Python functionality; prefer moving logic to C#.** Python source:
  `anki-addon/addon/`, the folder Anki loads. Tests: `anki-addon/tests/`.
- **Multiplatform: Windows, macOS and Linux.** We want JAStudio to run on all three, as Anki does, unless achieving it
  would really slow progress: it's a goal, not non-negotiable. Don't add Windows-only code where a multiplatform way
  exists, and put a platform API that can't be avoided behind a seam with an implementation per platform. What still
  ties JAStudio to Windows is tracked in `dev_docs/multiplatform.md`.
- **The Anki add-on and JAStudio talk HTTP,** each a program of its own, since the add-on stopped loading .NET
  (2026-12-02): see `dev_docs/moving-jastudio-out-of-anki.md`. `pythonnet`, which loaded JAStudio into Anki until then,
  is gone, with the type stubs it needed.
- **Compze** — a library JAStudio depends on heavily, consumed as **published NuGet packages** (from
  nuget.org; like every package's, their versions are in `src/Directory.Packages.props`, central package
  management with transitive pinning).
  Compze knows nothing about JAStudio; treat changes to Compze as Compze's own concern (separate repo,
  separate workflow). Its API is pre-1.0 and may change between versions, so bumping Compze is a deliberate
  version raise, not automatic. For its API surface use the `sherlock` MCP, not source navigation — see
  [070-csharp-code-intelligence-in-jastudio.md](070-csharp-code-intelligence-in-jastudio.md).
  - **Any project in the solution may depend on Compze.** When Compze has what you need, such as `StringBX`'s ordinal
    comparisons, add the package reference and use it. Never write it again, or use something clumsier, just to keep a
    project free of Compze (Magnus, 2026-11-12).

## Worktrees

This repo is typically used via git worktrees, `C:\Dev\_worktrees\JAStudio\<worktree>`, where Cloyt makes them since
2026-12-23. Older ones are in `C:\Dev\JAStudio.worktrees`. These rules apply to the main checkout and all such
worktrees. Don't assume the current directory is the main checkout —
prefer paths relative to the worktree root.
