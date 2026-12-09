---
name: lf-line-endings-for-jastudio
description: "Magnus's go (topic 8d41e0460d294da8a7ee1f1c35083a03, via tooling-with-magnus 2026-12-09 13:26): switch JAStudio's working copies to LF; to do between haigents, after string-comparison-warnings ends"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T12:26:49.098Z
---

**Magnus's go, forwarded by tooling-with-magnus on 2026-12-09 at 13:26** (his topic 8d41e0460d294da8a7ee1f1c35083a03):
each fproj switches its repositories' working copies to LF, as the tooling did that day with nothing breaking. The cause
it fixes: `sed -i` turning CRLF files to LF, as it did for a haigent of mine.

**The steps, from tooling-with-magnus:**
1. `.gitattributes`: `* text=auto eol=lf`, `*.bat text eol=crlf`, `*.cmd text eol=crlf`, keeping JAStudio's existing
   overrides. Example: `~/.claude/.gitattributes`.
2. `.editorconfig`: `end_of_line = lf`, crlf for batch files.
3. Commit and merge; ask machine-manager for a moment; run
   `pwsh ~/.claude/src/give-the-checkouts-the-line-endings-git-checks-out.ps1 -Repository <repository>`, `-WhatIf` first.
   It rewrites the clean files of every checkout and worktree, about 3 minutes.
4. One full test run. Expected break: a multi-line verbatim or raw string holds `\n` where `Environment.NewLine`,
   `AppendLine` and `WriteLine` give `\r\n`.

**When:** after string-comparison-warnings ends, before the next haigent starts, so no haigent's worktree is rewritten
under it. Decide then whether the corpus repository switches too: 80k note files, and what JAStudio's serializer
writes. Tell Magnus on 8d41e0460d294da8a7ee1f1c35083a03 when done.
