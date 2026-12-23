---
name: the-unidic-worktree-is-parked
description: "C:\\Dev\\JAStudio.worktrees\\worktree_1, branch unidic, the UniDic trial: active again 2026-12-11, main merged in, Magnus runs his JAStudio from it; not mine, leave it alone"
metadata:
  node_type: memory
  type: project
  originSessionId: bb1f3435-bc1b-4600-8dc7-ac18841ce509
  modified: 2026-12-13T10:07:18.354Z
---

`C:\Dev\JAStudio.worktrees\worktree_1` holds the branch `unidic`, the trial of UniDic as the tokenizer's dictionary. Idle
from 2026-12-03 to 12-09; on 2026-12-11 it was active again: main merged in at 11:28 (200 commits), commits up to 14:30,
and Magnus ran his standalone JAStudio from it (topic 3ba4ae12cae3483e875d6d0b8fd68169). Which aigent works there I don't
know; not one of mine.

**How to apply:** leave it alone. A bug Magnus reports from it is fixed on `main` when the code is main's too, and
reaches it with the next merge of main. Before building on it or removing it, ask Magnus.
`dev_docs/new_ideas_to_discuss.md` mentions comparing its parses with main's.

**On main, 2026-12-13:** its aigent (unidic-migration-worktree_1, aigent:827eadb2ca3700000000000000000000) fast-forwarded
main to `d04790695` on Magnus's go, with the rebuilt corpus `3aa059c9ebb`; the tokenizer reads UniDic, downloaded on first
use; the reservoir's analyses are at version 2 (`ReservoirFile.AnalysesVersion`). Magnus is to switch back to the
JAStudio his Start menu starts.

**One commit of mine there, 2026-12-12 23:50:** `dd0c84075` removed three links to rules and skills the shared catalog
had deleted, which made Codex's setup refresh fail machine-wide (cloyt-owner-rep asked). Not pushed; main has the same
removal (`83d71b6b1`), so the next merge of main is clean.

**When it goes, 2026-12-23:** `C:\Dev\JAStudio.worktrees\worktree_1.worktrees\headless-corpus` goes with it, a worktree of
its corpus clone from 2026-11-12 that no code uses any more: clean, and nothing unpushed, on 2026-12-23. New worktrees are
made in `C:\Dev\_worktrees\JAStudio`, and the main checkout's headless corpus is in `C:\Dev\_worktrees\corpus` (4d8eee248).
