---
name: the-warnings-list-a-rule-at-a-time
description: "JAStudio at latest-all, 0 warnings; haigents work the OFF ONLY UNTIL FIXED list a rule at a time; progress and calls for Magnus on topic f500bc6e8d41449f8dcb13da8a8daca8; lowercasing (CA1308) off for good by his decision"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T14:22:44.544Z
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

**Done 13:37:** CA1307, CA1305, CA1847, CA1304 and CA1862, `string-comparison-warnings` (main c6155e922), reported on
4495267673db41cfaa639547adb7fa07; machine-manager told. Its two Compze wishes went to Magnus as topics
23accbf92b544f3a846bf51a59437c0d (StringCE's char overloads, 5 `todo:compze: StringCE`) and
2e5acf5e82244915aeeaab7d1735ae07 (rename `GetHashcodeOrdinal`); on his go, they go to compze-owner-rep. Its idea on
interpolated strings' decimal commas is in `dev_docs/new_ideas_to_discuss.md`.

**Started 15:22 on machine-manager's go:** `field-like-property-renames`, `aigent:81341aef4b0e408c8474891103f589ad`,
worktree `C:\Dev\JAStudio.worktrees\field-like-property-renames`, brief
`C:\Dev\AgentTMP\a43b85ab\field-like-property-renames-brief.md` (129 properties in 68 files at 13:47). Wait for its one
report (commits, snames for Magnus's naming pass, what it left), report to Magnus on a new topic, and tell
machine-manager when it ends. At the start, the account's five-hour limit was forecast to run out at 15:49: if it
stops, bring it back with Peers' `resume_aigent`. The sweep: of 135 private properties in the specifications named like fields (`_vocab =>
_vocabReference.Current`), grep `grep -rnE "^\s+(private )?[A-Z][A-Za-z0-9]*(<[^>]*>)?\?? _[a-zA-Z0-9]+ =>" src
--include=*.cs`. Then the list's next largest.

**Left at the code:** a `bug:` at `CoreAppHost.StartedWith`, a host whose start fails is never disposed.

**How to report to him:** a short summary, in English, no rule IDs: "I do not speak compilerese" (09:06 on 48b0b8be),
and "English please, not mysterious numbers" (af736f0a).
