---
name: commit-by-path-with-a-pathspec
description: "git commit without a pathspec commits everything staged, a git mv included; end the commit command with -- <paths>"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 64205878-4f21-40e4-8201-434ec2a97446
  modified: 2026-11-15T14:33:53.659Z
---

`git add -A -- <paths>` followed by a plain `git commit` commits the whole index, not only those paths. Whatever else is
staged goes along: a `git mv` stages its move at once.

Claude's own lesson, 2026-11-15, not Magnus's words: commit `5ad63ee29` in JAStudio took a file's `git mv` along without
the namespace change that completed the move, so that commit doesn't build by itself, and it was pushed before Claude
noticed.

**How to apply:** give the commit itself the paths, `git add -A -- <paths> && git commit -q -F - -- <paths>`, and read
`git status --short` before committing when anything was staged by `git mv` or `git rm`.

**A deleted path goes in the commit's paths only, never in `git add`'s:** `git add -A -- <path>` fails ("pathspec did not
match any files") on a file whose `git rm` is staged, and on a folder gone from disk. Its `&&` then skips that commit,
and a later commit in the same command still runs. Claude's own lesson, 2026-11-15: increment 3's documents were pushed
before its code that way.
