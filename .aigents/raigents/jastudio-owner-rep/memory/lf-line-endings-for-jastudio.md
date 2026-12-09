---
name: lf-line-endings-for-jastudio
description: "Magnus's go (topic 8d41e0460d294da8a7ee1f1c35083a03, via tooling-with-magnus 2026-12-09 13:26): switch JAStudio's working copies to LF; to do between haigents, after string-comparison-warnings ends"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T12:39:38.405Z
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

**Where it stands, 13:45:** steps 1 and 2 are on main, 90110c0e0 (the index already held every text file with LF). No
haigent of mine is at work. machine-manager said yes, but not yet: the script fails on a checkout with an empty tracked
file, and JAStudio has 13; tooling-with-magnus's haigent line-endings-script-empty-file is fixing it, and
machine-manager messages "go" once it's merged. Then, one after another in the main checkout: the script (`-WhatIf`
first), one full build, one run of the specifications; fix what breaks. Start no new haigent before it's done.

**The corpus repository is left out for now:** it has no `.gitattributes`, its 80k note files are CRLF on disk, and
JAStudio may write them with CRLF itself. Switching it would need JAStudio to write LF first, a change to what it
writes: put it to Magnus if worth it. Tell Magnus on 8d41e0460d294da8a7ee1f1c35083a03 when done.
