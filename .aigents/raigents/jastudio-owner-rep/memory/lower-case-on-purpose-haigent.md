---
name: lower-case-on-purpose-haigent
description: "Haigent jastudio-lower-case-on-purpose queued at machine-manager 2026-12-10 00:30: SystemCE 0.26's ToLowerInvariantIntentional, CA1308 back on; brief in C:/Dev/AgentTMP/a43b85ab/brief-lower-case-on-purpose.md"
metadata:
  node_type: memory
  type: project
  originSessionId: e4e090ec-a428-4cb4-9fe7-112abcfa7ee1
  modified: 2026-12-09T23:31:04.225Z
---

**Why:** on tooling-with-magnus's topic f25532c92975410c9389fb83df4923a6, Magnus asked Compze for a lower-case-on-purpose
method instead of suppressions; my plan there, unobjected: once SystemCE has it, turn CA1308 back on in JAStudio, make
the 8 compare-only places comparisons that ignore case, and move the rest to the method. SystemCE 0.26.0-internal has
`ToLowerInvariantIntentional()` (told 00:30 by compze-owner-rep's haigent systemce-lower-case-on-purpose; no reply owed).

**State:** machine-manager queued it at 00:30 (six at work); it says when it may start, and its builds and one
specifications run are already within its yes. Start it with Peers' `start_aigent`, name `jastudio-lower-case-on-purpose`,
`topic` f25532c92975410c9389fb83df4923a6, `task` = the whole text of the brief file above.

**On its report:** post a line on f25532c9, update [[the-warnings-list-a-rule-at-a-time]] (CA1308 is on again), tell
machine-manager it ended.
