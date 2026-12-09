---
name: ca2007-warnings-haigent-waits-for-a-place
description: "CA2007 done (main 142b13708, haigent ended); open from it: the 食べる card that fails to render, asked of Magnus on 48b0b8be3ab64039aaa34625eb1c9f58, and one CA2000 suppression waiting on Compze"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T07:57:42.415Z
---

The haigent **ca2007-warnings** finished on 2026-12-09 07:28. CA2007 is on in all library code, with 0 warnings: 107
awaits go through `caf()`, and the banned-API analyzer refuses the `ConfigureAwait`s that `caf()` replaces, in every
sproj but the specifications, JAStudio.UI and the standalone host (main 86bbcf465, 1acd048ad). Reported to Magnus on
48b0b8be3ab64039aaa34625eb1c9f58; machine-manager told it ended.

**Left from it:**
- **The 食べる vocab card fails to render:** `VocabSentenceViewModel.FormatSentence` throws on a match index past the
  end of a sentence. The stored parsing data in the corpus has it (a `bug:` comment at the code, updated in 142b13708).
  I asked Magnus whether a haigent should find and fix it, recommending yes. A fix that touches the corpus follows the
  skill `changing-what-the-corpus-stores`.
  - **Cause found 2026-12-09 08:45:** `ParsedMatch.EndIndex` is start + the stored form's length, and a base-form
    match stores the dictionary form, longer than a shortened word at a sentence's end (「…食べ」). 438 of 637,156
    stored matches end past their sentence, among 48 vocab; 14 of them surface matches, unexplained. Script:
    `C:\Dev\AgentTMP\a43b85ab\matches-past-the-sentence-end.py <corpus/sentences>`. Recommended to Magnus: store the
    word's length in the sentence and highlight by it (corpus rebuild), not a clamp. Waiting for his go.
- **Its one CA2000 suppression is gone:** Compze.Threading 0.22.0-alpha's suppressor covers it (main 73b75b0de).
- **Compze 0.40 (compze-owner-rep, 08:57):** Tessaging 0.40.0-alpha, Threading 0.24.x, Serialization.SystemTextJson
  0.4.32+. The haigent `jastudio-compze-upgrade`, brief `C:\Dev\AgentTMP\a43b85ab\compze-upgrade-0-40-brief.md`,
  waits for a place from machine-manager (asked 08:58, after generic-list-warnings). JAStudio has no exactly-once
  endpoint, so the new tommand runner locks shouldn't touch it; the brief has the haigent confirm that.

Related: [[latest-all-warnings-list-and-six-calls-for-magnus]].
