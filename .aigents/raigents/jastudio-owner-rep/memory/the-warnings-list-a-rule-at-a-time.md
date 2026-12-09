---
name: the-warnings-list-a-rule-at-a-time
description: "JAStudio at latest-all, 0 warnings; haigents work the OFF ONLY UNTIL FIXED list a rule at a time; progress and calls for Magnus on topic f500bc6e8d41449f8dcb13da8a8daca8; lowercasing (CA1308) off for good by his decision"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T08:28:21.911Z
---

**How it works:** JAStudio builds at `latest-all`, and `full-build.ps1` and CI's last step refuse any warning; nothing
is warnings-as-errors, which Magnus wants nowhere. Every rule that still has warnings is off by name in `.editorconfig`
under `OFF ONLY UNTIL FIXED`, with its count. Haigents fix it a rule at a time, the largest first, related rules
together, as machine-manager gives places. `dev_scripts/the-warnings-of-every-sproj.ps1 -Rule <id>` counts a rule once
its line is gone. The cross-fproj strategy is tooling-with-magnus's topic af736f0aad084f69a4f84bfacd553e37.

**Topics:** 48b0b8be3ab64039aaa34625eb1c9f58 held Magnus's six calls, all done, and he tagged it closed at 08:57.
f500bc6e8d41449f8dcb13da8a8daca8 (opened 09:28) he closed at 09:36 too. Each new report or call opens a new topic, linked from the last.

**Done (2026-12-09):** disposal rules (56c685e3d); CA2007 via `caf()` (142b13708); his six calls (79c1b7730,
dac2adfe1, 56bac9519); CA1051, the specifications' fields to properties (a3edf12f2); CA1002, read-only lists
(fd1f2b1f7: also deleted the unused EnglishDictionary and JsonReader). New snames from these wait for his naming pass.

**Decided on f500bc6e 09:33, "yes", done in cc7c72973:** CA1308 (uppercase over lowercase, 24) off for good: they
lowercase file extensions, HTML names, romaji, key gestures and the stored voice gender.

**Queued with machine-manager (09:27), behind four others:**
- `jastudio-compze-upgrade` ([[jastudio-compze-upgrade-haigent]]);
- `string-comparison-warnings`, CA1307, CA1305, CA1847, CA1304 and CA1862 together (139), brief
  `C:\Dev\AgentTMP\a43b85ab\string-comparison-and-culture-warnings-brief.md`; leaves CA1308 alone.
- Start each with its brief verbatim and no topic, when machine-manager says; tell it when each ends.

**Later:** a rename sweep of 135 private properties in the specifications named like fields (`_vocab =>
_vocabReference.Current`), grep `grep -rnE "^\s+(private )?[A-Z][A-Za-z0-9]*(<[^>]*>)?\?? _[a-zA-Z0-9]+ =>" src
--include=*.cs`. Then the list's next largest.

**Left at the code:** a `bug:` at `CoreAppHost.StartedWith`, a host whose start fails is never disposed.

**How to report to him:** a short summary, in English, no rule IDs: "I do not speak compilerese" (09:06 on 48b0b8be),
and "English please, not mysterious numbers" (af736f0a).
