---
name: lower-case-on-purpose-haigent
description: "Haigent jastudio-lower-case-on-purpose at work since 2026-12-10 00:40 (aigent:2b0168f9ed974349a5fde1c4680bd0af): SystemCE 0.26's ToLowerInvariantIntentional, CA1308 back on; await its report"
metadata:
  node_type: memory
  type: project
  originSessionId: e4e090ec-a428-4cb4-9fe7-112abcfa7ee1
  modified: 2026-12-09T23:41:16.995Z
---

**Why:** on tooling-with-magnus's topic f25532c92975410c9389fb83df4923a6, Magnus asked Compze for a lower-case-on-purpose
method instead of suppressions; my plan there, unobjected: once SystemCE has it, turn CA1308 back on in JAStudio, make
the 8 compare-only places comparisons that ignore case, and move the rest to the method. SystemCE 0.26.0-internal has
`ToLowerInvariantIntentional()` (told 00:30 by compze-owner-rep's haigent systemce-lower-case-on-purpose; no reply owed).

**State:** machine-manager gave the place at 00:40 (the one royder-worktree-solution-choice freed); started then with
Peers' `start_aigent`, address `aigent:2b0168f9ed974349a5fde1c4680bd0af`, worktree
`C:\Dev\JAStudio.worktrees\jastudio-lower-case-on-purpose`, topic f25532c9. Its yes covers builds and one full
specifications run once processors-busy reads under 60%; a second run asks machine-manager. It merges to `main` itself
and reports to me.

**On its report:** post a line on f25532c9, update [[the-warnings-list-a-rule-at-a-time]] (CA1308 is on again), tell
machine-manager it ended.
