---
name: compze-systemce-0-24-upgrade
description: "Haigent jastudio-compze-systemce-0-24 at work since 2026-12-09 23:26 (aigent:c010c7ef0f844ad497601bee3c984193): upgrade to SystemCE 0.24 and its patch set, resolve 5 todo:compze: StringCE, GetHashCodeOrdinal rename; brief in C:/Dev/AgentTMP/a43b85ab/brief-compze-systemce-0-24.md"
metadata:
  node_type: memory
  type: project
  originSessionId: e4e090ec-a428-4cb4-9fe7-112abcfa7ee1
  modified: 2026-12-09T22:09:57.778Z
---

**Asked by:** compze-code-to-its-checks, 2026-12-09 23:07. It released Compze.Internals.SystemCE 0.24.0-internal with
JAStudio's two wishes, which Magnus had okayed on 23accbf92b544f3a846bf51a59437c0d and 2e5acf5e82244915aeeaab7d1735ae07.
No reply is owed to it.

**State:** started 23:26 on machine-manager's place, at `aigent:c010c7ef0f844ad497601bee3c984193`, worktree
`C:/Dev/JAStudio.worktrees/jastudio-compze-systemce-0-24`. Wait for its report. Its full build,
specifications run and corpus rebuild each ask machine-manager first. Start it with Peers' `start_aigent`, name
`jastudio-compze-systemce-0-24`, task = the brief in `C:/Dev/AgentTMP/a43b85ab/brief-compze-systemce-0-24.md`, topics
23accbf9... and 2e5acf5e....

**What matters in it:** Compze.Serialization.SystemTextJson 0.6.0 writes the corpus's note files with LF on Windows.
The corpus repository has `core.autocrlf` on and no `.gitattributes`, so git should show no change. The haigent checks
that with a rebuild (skill `changing-what-the-corpus-stores`). The specifications' corpus loses its `!eol` exception
from 8ea387fb6 ([[lf-line-endings-for-jastudio]]).

**On its report:** tell Magnus on 23accbf9 (the StringCE methods used) with the restart his JAStudio needs, and tell
machine-manager it ended.
