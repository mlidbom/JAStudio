---
name: ca2007-warnings-haigent-waits-for-a-place
description: "CA2007 done (main 142b13708, haigent ended); open from it: the 食べる card that fails to render, asked of Magnus on 48b0b8be3ab64039aaa34625eb1c9f58, and one CA2000 suppression waiting on Compze"
metadata:
  type: project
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
- **Its one CA2000 suppression is gone:** Compze.Threading 0.22.0-alpha's suppressor covers it (main 73b75b0de). The
  rest of Compze's newer releases, Tessaging 0.39.0-alpha and the Teventive family with it, are not taken yet:
  compze-owner-rep said no hurry, and that JAStudio compiles against them unchanged. Run the upgrade report first
  (the skill `upgrading-compze-packages`).

Related: [[latest-all-warnings-list-and-six-calls-for-magnus]].
