---
name: the-unidic-worktree-is-parked
description: "C:\\Dev\\JAStudio.worktrees\\worktree_1, branch unidic, 59 commits not on main, idle since 2026-12-03; no aigent runs there and whose it is isn't known"
metadata:
  type: project
---

`C:\Dev\JAStudio.worktrees\worktree_1` holds the branch `unidic`, the trial of UniDic as the tokenizer's dictionary. On
2026-12-09 it was 59 commits ahead of `main`, its last commit of 2026-12-03 ("Merge main into unidic"), pushed, with
nothing uncommitted. No aigent ran in it. Which aigent or hsession it belongs to, and whether Magnus still wants it, the
previous aigent of this raigent didn't know.

**How to apply:** leave it alone. It is behind `main`'s Compze upgrade, so a standalone JAStudio started on it announces
itself in the old way, and a jastudio MCP gateway built from `main` doesn't see it (topic
40fd5f26dd17439cb8324668805e87b6, entry 5). If work on parsing or the tokenizer comes up, ask Magnus whether it's his
before building on it or removing it. `dev_docs/new_ideas_to_discuss.md` mentions comparing its parses with main's.
