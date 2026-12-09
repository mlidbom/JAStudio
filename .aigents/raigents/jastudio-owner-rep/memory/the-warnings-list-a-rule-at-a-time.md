---
name: the-warnings-list-a-rule-at-a-time
description: "JAStudio at latest-all, 0 warnings, OFF ONLY UNTIL FIXED empty since 2026-12-09 (c13e9f767); open: CA1308 back on like the tooling, asked on f25532c9"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T22:13:28.567Z
---

**How it works:** JAStudio builds at `latest-all`, and `full-build.ps1` and CI's last step refuse any warning; nothing
is warnings-as-errors, which Magnus wants nowhere. A rule off for good sits in `.editorconfig` under a section naming
Magnus's decision and its topic, with the reason on its line. A rule that still has warnings, as after raising the
analysis level, goes under `OFF ONLY UNTIL FIXED` with its count, and haigents fix it a rule at a time, as
machine-manager gives places. `dev_scripts/the-warnings-of-every-sproj.ps1 -Rule <id>` lists a rule's warnings once its
line is gone. The cross-fproj strategy is tooling-with-magnus's topic af736f0aad084f69a4f84bfacd553e37.

**Done 2026-12-09:** the whole list, haigent by haigent (the reports' topics, all closed by Magnus). The last step was
mine, c13e9f767: CA1826 and CA2225 off for good; CA1031 back on, with a suppression and its reason at each of its 5
boundary catches. On CA1031, Magnus said: "When there are only a handful of needed and valid suppressions. Just make
them with the appropriate comment about the reason". That was his word on this case. It isn't a rule.

**Open, asked 22:50 on tooling-with-magnus's topic f25532c92975410c9389fb83df4923a6:** CA1308 (lower-casing), which is
off for good by his decision on f500bc6e. He asked whether JAStudio's are mostly not comparisons. My answer: about half
write lower case on purpose (about 10), about 8 only compare, and 2 are in between. I recommended doing what the tooling
does: turn the rule on, make the 8 compare while ignoring case, and suppress each of the rest with its reason. I'd do it
myself in the main checkout on his yes.
At 23:13 Magnus asked compze-owner-rep there for a SystemCE method that lower-cases on purpose instead of the
suppressions. At 23:14 I backed it, and said my plan unless he objects: once SystemCE has it, the rule goes back on, the 8
become comparisons that ignore case, and the rest use the method. Wait for that release.

**Compze wishes from this work, each a topic waiting on Magnus; on his go, they go to compze-owner-rep:**
23accbf92b544f3a846bf51a59437c0d (StringCE's char overloads, 5 `todo:compze: StringCE`),
2e5acf5e82244915aeeaab7d1735ae07 (rename `GetHashcodeOrdinal`), f81c27583df74153bfa382b6d139576b (an order-insensitive
collection assertion in Compze.Must).

**Left at the code:** a `bug:` at `CoreAppHost.StartedWith`, a host whose start fails is never disposed; a `review:` at
PrioritySpec, its frequency sets missing nf10, nf20 and nf40 (Magnus closed fd679fab with no answer on it).

**How to report to him:** a short summary, in English, no rule IDs: "I do not speak compilerese" (09:06 on 48b0b8be),
and "English please, not mysterious numbers" (af736f0a).
