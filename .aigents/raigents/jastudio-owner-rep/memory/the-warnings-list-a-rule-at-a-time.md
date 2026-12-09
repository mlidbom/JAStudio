---
name: the-warnings-list-a-rule-at-a-time
description: "JAStudio at latest-all, 0 warnings; haigents work the OFF ONLY UNTIL FIXED list a rule at a time; each report on a new topic linked from the last; lowercasing (CA1308) off for good by his decision"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T17:20:15.666Z
---

**How it works:** JAStudio builds at `latest-all`, and `full-build.ps1` and CI's last step refuse any warning; nothing
is warnings-as-errors, which Magnus wants nowhere. Every rule that still has warnings is off by name in `.editorconfig`
under `OFF ONLY UNTIL FIXED`, with its count. Haigents fix it a rule at a time, the largest first, related rules
together, as machine-manager gives places. `dev_scripts/the-warnings-of-every-sproj.ps1 -Rule <id>` counts a rule once
its line is gone. The cross-fproj strategy is tooling-with-magnus's topic af736f0aad084f69a4f84bfacd553e37.

**Topics:** 48b0b8be3ab64039aaa34625eb1c9f58 held Magnus's six calls, all done, and he tagged it closed at 08:57.
f500bc6e8d41449f8dcb13da8a8daca8 (opened 09:28) he closed at 09:36 too. Each new report or call opens a new topic,
linked from the last; the latest is f2ead9722b56493d99d7a6c7d0d9c87f.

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

**Done 15:34:** `field-like-property-renames`, the specifications' 129 private properties named like fields (main
6817d339e), reported on 51fd287cea04434d8b87e11817bba167; machine-manager told. Its new snames carry `review-naming:`.

**Done 18:02:** `array-warnings`, CA1861, CA1819 and CA1814 (main 2674c2836), reported on
5ea516e9bc5b4a1a80d450193d938db2 with one call for Magnus (named tuples lose their labels in three DeepEqual failure
diffs; I recommended leaving it); machine-manager told. Its Compze wish, an order-insensitive collection assertion in
Compze.Must (checked: 0.14 has only `SequenceEqual`), is topic f81c27583df74153bfa382b6d139576b; on his go, to
compze-owner-rep.

**Done 18:13:** `json-uri-and-http-warnings`, CA2026, CA2234, CA1056, CA1055 and CA5399 (main 4ddc3e375), reported on
f2ead9722b56493d99d7a6c7d0d9c87f; machine-manager told.

**At work, both on machine-manager's go:**
1. `type-and-member-design-warnings`, `aigent:5a4b29016c7c4a4db32e9507149f6fad`, started 18:15: CA1725, CA1033,
   CA2227, CA1024, CA1721, CA1052 (outside the specifications), CA1003, CA1028, CA1036, CA2225, CA1065 (about 37),
   brief `C:\Dev\AgentTMP\a43b85ab\type-and-member-design-warnings-brief.md`.
2. `heap-census-flake`, `aigent:f576c202101a4dc7ae4dd35cb5c06524`, started 18:19: the MCP's
   `When_describing_what_the_heap_holds` undercounts under load (6+ failures, 3 on 2026-12-09); find the cause, fix it
   in `HeapCensus` if the tool undercounts too. Brief `C:\Dev\AgentTMP\a43b85ab\heap-census-flake-brief.md`. Its looped
   runs ask machine-manager each time; machine-manager arranges the load.
Wait for each one's report; report each to Magnus on a new topic linked from the last; tell machine-manager when each
ends. The account's five-hour limit was forecast at 18:19 to run out at 22:08, resetting 22:39: if one stops, bring it
back then with Peers' `resume_aigent`.

**Then the last group, about 44, which empties the list:** CA1826, CA1031, CA2100, CA1812, CA1810, CA1854, CA5392,
CA1508, CA1823, CA5394, CA1507, CA1875, CA2025. CA1031 (catching every exception) clashes with the code standard that
boundaries catch everything: a brief must say those are for Magnus to turn off for good where the standard asks for
the catch, and CA2100 (SQL) needs a look at what the queries take.

**Left at the code:** a `bug:` at `CoreAppHost.StartedWith`, a host whose start fails is never disposed.

**How to report to him:** a short summary, in English, no rule IDs: "I do not speak compilerese" (09:06 on 48b0b8be),
and "English please, not mysterious numbers" (af736f0a).
