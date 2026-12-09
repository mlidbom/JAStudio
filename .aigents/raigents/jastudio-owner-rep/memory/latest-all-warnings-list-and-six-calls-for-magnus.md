---
name: latest-all-warnings-list-and-six-calls-for-magnus
description: "JAStudio builds at latest-all with 0 warnings; haigents work the OFF ONLY UNTIL FIXED list one rule at a time; six calls wait for Magnus on topic 48b0b8be3ab64039aaa34625eb1c9f58, and those rules stay out of haigents' hands"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T07:59:09.531Z
---

**Where it stands (2026-12-09 05:50):** JAStudio builds at `latest-all`, and `full-build.ps1` refuses any warning (main
145dde11c). Every rule that still has warnings is turned off by name in `.editorconfig`, under `OFF ONLY UNTIL FIXED`,
with its count. Haigents fix that list one rule at a time, as machine-manager gives places: one warnings haigent at a
time, machine-wide. `dev_scripts/the-warnings-of-every-sproj.ps1 -Rule <id>` counts a rule's warnings once its line is
gone from the list.

- **Done:** the disposal rules, CA2000, CA2213 and CA1001 (main 56c685e3d). A `bug:` is left at
  `CoreAppHost.StartedWith`: a host whose start fails is never disposed. Two new snames wait for Magnus's naming pass:
  `McpClientOverHttp` and `AsLongAsTheJAStudioRuns`.
- **Done too:** CA2007, every await through `caf()` in library code (main 142b13708,
  [[ca2007-warnings-haigent-waits-for-a-place]]).
- **Next:** the specifications' fields to properties (below), then the list from the top, the largest first.
- **The cross-fproj strategy** is tooling-with-magnus's topic af736f0aad084f69a4f84bfacd553e37: `latest-all`, zero
  warnings, the gate refusing any. tooling-with-magnus reports the fprojs' progress there; JAStudio's own progress goes
  on 48b0b8be3ab64039aaa34625eb1c9f58.

**Six calls for Magnus, on 48b0b8be3ab64039aaa34625eb1c9f58, each with a recommended yes:** asked in entry 1, and asked
again in plain words in entry 3. Until he answers, no haigent gets these rules:

1. CA1715, an interface sname must start with `I` (139): off for the tevent interface files, whose nested interfaces
   follow Compze's convention.
2. CA1724, a type's sname matches a namespace (20): off for good.
3. CA1051, visible instance fields (99): off in the specifications, the abstract BDD contexts' `protected readonly`
   fields.
4. CA1711, snames ending in "Collection" and the like (11): off for good; `KanjiCollection` takes it from the domain.
5. CA1820 and CA1845, empty-string tests and span-based concatenation (45 and 19): off, as nano-optimizations.
6. CI counting warnings: one step in `ci.yml`, `the-warnings-of-every-sproj.ps1 -Counts`. Changing CI needs his
   permission.

**Answered at 06:14, done in main 79c1b7730 and dac2adfe1:** 1, 2 and 4 are on, with suppressions at the top of each
file for 1 and 2 and on each class for 4, as he chose; 5 is off for good. Two flagged snames were renamed instead:
`TemporaryServiceLocator`, which had been `TemporaryServiceCollection`, and `SavedImportProfiles.AddAnEmptyProfile`.

**3 and 6, "yes to both" at 07:21:**
- **3, the specifications' fields become properties,** with the rule on everywhere: the haigent
  `specification-fields-to-properties`, brief `C:\Dev\AgentTMP\a43b85ab\specification-fields-to-properties-brief.md`.
  Done, main a3edf12f2 (08:46), reported to Magnus, machine-manager told. Its new snames wait for his naming pass. It
  left 135 private properties in the specifications named like fields (`_vocab => _vocabReference.Current`): a rename
  sweep for a haigent of its own, after the warnings haigent below. Its grep:
  `grep -rnE "^\s+(private )?[A-Z][A-Za-z0-9]*(<[^>]*>)?\?? _[a-zA-Z0-9]+ =>" src --include=*.cs`.
- **Next, CA1002, lists handed out (244):** the haigent `generic-list-warnings`, brief
  `C:\Dev\AgentTMP\a43b85ab\generic-list-warnings-brief.md`. machine-manager: may start at 09:00, no message needed
  at the start. Start it with the brief verbatim and no topic: Magnus tagged 48b0b8be3ab64039aaa34625eb1c9f58
  closed/done at 08:57, so the next warnings report to him opens a new topic, linked from it.
- **[[jastudio-compze-upgrade-haigent]]** may remove some of the CA2000 pragmas.
- **6, GitHub's check refuses any warning:** done, main 56bac9519. A last step in `ci.yml` runs
  `the-warnings-of-every-sproj.ps1`; its first run passed with 0 warnings on Linux. Not warnings as errors: he wants those nowhere, as they drive developers and aigents to silence a warning
  without thought just to compile.

**How to report to him here:** at 05:36 and 05:37 on af736f0aad084f69a4f84bfacd553e37, he asked for a short summary
from one aigent rather than walls of text from several, and for "English please, not mysterious numbers". On this topic,
at 06:09: "I do not speak compilerese. Use english please". So in a report to him, say what a rule does in words and
leave out its ID.
