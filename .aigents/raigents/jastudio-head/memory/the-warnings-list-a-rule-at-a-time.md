---
name: the-warnings-list-a-rule-at-a-time
description: "JAStudio at latest-all, 0 warnings, OFF ONLY UNTIL FIXED empty since 2026-12-09 (c13e9f767); CA1308 on again since 2026-12-10 (f3a5491ad)"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T23:51:26.982Z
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

**CA1308 (lower-casing), on again since 2026-12-10 00:50 (`f3a5491ad`):** Magnus asked Compze for a method that
lower-cases on purpose instead of suppressions (tooling-with-magnus's topic f25532c92975410c9389fb83df4923a6); SystemCE
0.26 has `ToLowerInvariantIntentional()`, and a haigent turned the rule back on with it: see
[[lower-case-on-purpose-haigent]].

**Compze wishes from this work, all three granted and used by 2026-12-10, each reported on its topic:**
23accbf92b544f3a846bf51a59437c0d (StringCE's char overloads), 2e5acf5e82244915aeeaab7d1735ae07 (`GetHashCodeOrdinal`,
renamed), f81c27583df74153bfa382b6d139576b (Must's `ContainExactlyInAnyOrder`). See [[compze-systemce-0-24-upgrade]].

**Left at the code:** a `bug:` at `CoreAppHost.StartedWith`, a host whose start fails is never disposed; a `review:` at
PrioritySpec, its frequency sets missing nf10, nf20 and nf40 (Magnus closed fd679fab with no answer on it).

**How to report to him:** a short summary, in English, no rule IDs: "I do not speak compilerese" (09:06 on 48b0b8be),
and "English please, not mysterious numbers" (af736f0a).
