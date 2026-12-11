---
name: a-worktree-for-each-separate-piece-of-work
description: "Each meaningful separate piece of JAStudio work goes on a worktree of its own, not on the main checkout"
metadata:
  type: feedback
  originSessionId: 64205878-4f21-40e4-8201-434ec2a97446
---

Each meaningful separate piece of work gets a worktree of its own, on its own branch. Magnus, 2026-12-02, after moving
the hsession of the move out of Anki from the main checkout to `C:\Dev\JAStudio.worktrees\no-anki-dotnet`: "The tooling
now makes having a worktree per meaningful separate work trivially easy, so leaving you on the main checkout seemed
silly."

It replaces the memory of 2026-11-11, which kept work on the main checkout because Magnus then followed the code only in
the Rider that had it open, and couldn't see a worktree's.

**Why:** separate pieces of work don't share a working tree, and the tooling makes worktrees cheap.

**How to apply:**
- Start meaningful separate work in a worktree of its own, and say where it is.
- Get it onto `main` by bringing the main checkout's `main` to it and pushing `main` from there (the collaboration rules,
  "Commit and push whenever it helps").
- A worktree's hsession doesn't commit to the corpus repository without asking (the rule on committing with the corpus
  repository).
