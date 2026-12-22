---
name: which-harness-a-new-haigent-starts-on
description: "Magnus's setting in Cloyt picks a new haigent's harness, a design haigent starts on Claude; ask machine-manager before starting one, and before heavy load over a minute"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 4a27d720-7654-4ec8-86f8-0e5668df4fcf
  modified: 2026-12-20T12:29:40.526Z
---

**Magnus's setting in Cloyt picks a new haigent's harness** (Tools → Settings → Cloyt → New haigents start on): leave
`--harness` out of `cloyt-command pows create`, unless he asked for a harness for that work.

**A design haigent starts on Claude:** pass `--harness claude`. Magnus confirmed it on 2026-12-22: "This stays"
(lift-codex-restrictions's message).

No other order on harnesses stands. Those of 2026-12-11 and 2026-12-15 were for shortages of usage then, and Magnus had
them cleaned out on
[Codex equality 04: "raigents stay on Claude" is no standing rule](cloyt:topic?id=041201e2fcbb448fb70853008e81c233).

A haigent starts by `cloyt-command pows create --task-file <brief> --parent-pow <pow>` (or `--root-in-fproj JAStudio`)
`--new-worktree="<worktree>" --start-haigent --delegator $CLOYT_AIGENT -- "<name>"`, as the user-level rule on using
haigents says.

**Ask machine-manager** (`aigent:e0ec3d64501c4eb2a4098707b6a66b6a`) **before starting a haigent,** and before what puts
heavy, sustained load on the machine for more than a minute, as the user-level rule on machine-manager says. A full build
doesn't need it, nor does the specification suite, about 20 seconds since 2026-12-22. Each answer covers that one request at that time; nothing standing
comes of it.

From 2026-12-11 15:49 to 2026-12-14, JAStudio haigents started without asking it (Magnus, topic
0044ac2e699049d0bf9e976c8e1263c6): its recorder showed them light, about 0.4–0.8 processors with full-build.ps1 and the
whole suite.

**Why:** the machine was overloaded from 2026-12-09, which made tests flaky; JAStudio's work turned out not to be what
loaded it.
