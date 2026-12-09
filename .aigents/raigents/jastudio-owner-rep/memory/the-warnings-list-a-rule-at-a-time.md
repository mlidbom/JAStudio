---
name: the-warnings-list-a-rule-at-a-time
description: "JAStudio at latest-all, 0 warnings; haigents work the OFF ONLY UNTIL FIXED list a rule at a time; each report on a new topic linked from the last; lowercasing (CA1308) off for good by his decision"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T17:46:56.617Z
---

**How it works:** JAStudio builds at `latest-all`, and `full-build.ps1` and CI's last step refuse any warning; nothing
is warnings-as-errors, which Magnus wants nowhere. Every rule that still has warnings is off by name in `.editorconfig`
under `OFF ONLY UNTIL FIXED`, with its count. Haigents fix it a rule at a time, the largest first, related rules
together, as machine-manager gives places. `dev_scripts/the-warnings-of-every-sproj.ps1 -Rule <id>` counts a rule once
its line is gone. The cross-fproj strategy is tooling-with-magnus's topic af736f0aad084f69a4f84bfacd553e37.

**Topics:** 48b0b8be3ab64039aaa34625eb1c9f58 held Magnus's six calls, all done, and he tagged it closed at 08:57.
f500bc6e8d41449f8dcb13da8a8daca8 (opened 09:28) he closed at 09:36 too. Each new report or call opens a new topic,
linked from the last; the latest is fd679fab703346d3a7c6fcd33a611a0d.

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

**Done 18:31:** `type-and-member-design-warnings`, 11 rules (main 357c3856b), reported on
4bf3f2593fad47b4a147d28488cbeaaf, with an option for Magnus: CA2225 off for good instead of its one suppression at
`Condition`'s `operator !`. My calls on it: `ConditionGroup`'s two members public, marked `review:matching:`.

**Done 18:46:** `last-warnings`, 11 more rules (main 299bb8274), reported on fd679fab703346d3a7c6fcd33a611a0d, with a
question for Magnus: PrioritySpec's frequency sets miss nf10, nf20 and nf40 (a `review:` there). machine-manager told.

**The list now holds only two lines, waiting on Magnus** on 9f2330840e9d44539dec4f5e5525403b (asked 18:38,
recommending off for good): CA1826 (9, `.FirstOrDefault()` on lists) and CA1031 (5, boundary catches the code standard
asks for). On his answer I edit `.editorconfig` myself: move each line to the off-for-good section with its reason
(CA1826 for CA1860's reason). Then the list is empty, and this memory can shrink to how it works.

**At work, on machine-manager's go:** `heap-census-flake`, `aigent:f576c202101a4dc7ae4dd35cb5c06524`, started 18:19:
the MCP's `When_describing_what_the_heap_holds` undercounts under load (6+ failures, 3 on 2026-12-09); find the cause,
fix it in `HeapCensus` if the tool undercounts too. Brief `C:\Dev\AgentTMP\a43b85ab\heap-census-flake-brief.md`. Its
looped runs ask machine-manager each time; machine-manager arranges the load. last-warnings put CA1823 pragmas around
its two static fields, so its rebase may conflict there. Report it on a new topic linked from fd679fab; tell
machine-manager when it ends. The account's five-hour limit was forecast at 18:32 to run out at 21:19, resetting
22:39: if it stops, bring it back then with Peers' `resume_aigent`.

**Left at the code:** a `bug:` at `CoreAppHost.StartedWith`, a host whose start fails is never disposed.

**How to report to him:** a short summary, in English, no rule IDs: "I do not speak compilerese" (09:06 on 48b0b8be),
and "English please, not mysterious numbers" (af736f0a).
