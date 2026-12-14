---
name: specification-temp-folders-haigent
description: "Haigent specification-temp-folders (Codex, aigent:b1dc862b005949cc84c7dc2e7bc3c197), started 2026-12-14 05:52 on Magnus's go: specifications' temp folders under one root, removed by a normal run; I wait for its report"
metadata:
  node_type: memory
  type: project
  originSessionId: 58bc2ae3-4907-4918-9ceb-dba35f527122
  modified: 2026-12-14T04:50:50.146Z
---

**In flight since 2026-12-14 05:52:** the haigent `specification-temp-folders`, on Codex, in
`C:\Dev\JAStudio.worktrees\specification-temp-folders`, address `aigent:b1dc862b005949cc84c7dc2e7bc3c197`.

Magnus, topic c028a178cbe64dcd804b177b8e53b685: "only one root folder in the temp folder, the rest exist under it" and
"test runs to remove that folder unless the run crashes"; his go at 05:49. The design I put to him: one class every
specification asks for its folder; root `%TEMP%\JAStudio.Specifications\`, a folder per test process under it; each
specification deletes its own, the process deletes its folder on a normal end; the add-on's Python tests use pytest's
`tmp_path`. `AnkiPackageDatabase`'s temp copy is the product and stays.

**How to apply:** the haigent merges to main itself and reports to me. Then I check its report, run pytest in the main
checkout if its worktree had no venv, report on c028a178, and remove its worktree from outside
(`ClaudeTooling.exe worktree remove <worktree> --delete-branch`), since it's a Codex haigent.
