---
name: which-harness-a-new-haigent-starts-on
description: "New non-design JAStudio haigents start on Codex until about 2026-12-16 01:00 or Magnus's word, as Claude's usage runs out; raigents stay on Claude; ask machine-manager before starting one, and before heavy load over a minute"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 4a27d720-7654-4ec8-86f8-0e5668df4fcf
  modified: 2026-12-20T12:29:40.526Z
---

**Since 2026-12-15 01:20, Magnus's setting in Cloyt picks a new haigent's harness** (Tools → Settings → Cloyt → New
haigents start on), cloyt-owner-rep said: leave the harness out of the start, unless Magnus asked for a harness for
that work; then pass `--harness claude` or `--harness codex` to `cloyt-command pows create`.

**From 2026-12-15 00:45, until about 2026-12-16 01:00 or Magnus's word: every new non-design haigent starts on Codex.** Magnus, on topic 669eb477616d4f21acfbd0230856d98e ("We'll be preferring codex for any non-design
haigent for a while again"), forwarded by cloyt-owner-rep: "We are on track to run out claude usage in about 8 hours, one
day and 15 hours before the next account resets giving us more usage. So for at least the next 24 hours, new haigents
started will be codex unless I request something else." A design haigent may still start on Claude.

**The same happened 2026-12-11 19:55** (topic b46bcf8f17c8456c8d0d5e76ce88b597): "raigents and coordinates stay claude.
But all haigents should be asked to commit and stop wherever possible so that a codex agent can take over in the same
pow." So I stay on Claude; a Claude haigent at work could commit, leave a handoff and stop, and a Codex haigent start in
its worktree, joining the same piece of work.

Otherwise new haigents start on Claude, Opus 5.5 xhigh: Magnus, 2026-12-07, found Opus 5.5 xhigh cheaper and more
competent than Astra 6.2 xhigh. A haigent starts by `cloyt-command pows create --task-file <brief> --parent-pow <pow>`
(or `--root-in-fproj JAStudio`) `--new-worktree="<worktree>" --start-haigent --delegator $CLOYT_AIGENT -- "<name>"`, as
the user-level rule on using haigents says (the spellings since Cloyt's renaming-overhaul publish, 2026-12-20).

**Ask machine-manager** (`aigent:e0ec3d64501c4eb2a4098707b6a66b6a`) **before starting a haigent,** and before what puts
heavy, sustained load on the machine for more than a minute, as the user-level rule on machine-manager says: the
specification suite asks, a full build alone doesn't. Each answer covers that one request at that time; nothing standing
comes of it.

From 2026-12-11 15:49 to 2026-12-14, JAStudio haigents started without asking it (Magnus, topic
0044ac2e699049d0bf9e976c8e1263c6): its recorder showed them light, about 0.4–0.8 processors with full-build.ps1 and the
whole suite.

**Why:** the machine was overloaded from 2026-12-09, which made tests flaky; JAStudio's work turned out not to be what
loaded it.
