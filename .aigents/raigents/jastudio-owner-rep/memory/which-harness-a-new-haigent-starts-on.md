---
name: which-harness-a-new-haigent-starts-on
description: "New JAStudio haigents start on Codex since 2026-12-11 19:55, while Claude's usage is out; they don't ask machine-manager for a place, but timings, all-core runs, suite loops and corpus rebuilds still ask it first"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 4a27d720-7654-4ec8-86f8-0e5668df4fcf
  modified: 2026-12-14T04:51:03.593Z
---

**Since 2026-12-11 19:55, new haigents start on Codex:** Peers' `start_aigent` with `agentCli: "codex"`. Magnus's word
for all heads, forwarded by cloyt-owner-rep from topic b46bcf8f17c8456c8d0d5e76ce88b597: "Time to switch to Codex
haigents right NOW. Claude is running out, both 5 hour limit, in less than 30 minutes, and then for more than a day once
the current account is out of usage. Meanwhile the codex account just reset again and we have a full week of
unthrottled usage there..." Sharpened at 19:57, forwarded the same way: "raigents and coordinates stay claude. But all
haigents should be asked to commit and stop wherever possible so that a codex agent can take over in the same pow." So I
stay on Claude; a Claude haigent at work commits, leaves a handoff and stops, and a Codex haigent starts in its worktree
(`start_aigent` with `worktree` and `agentCli: "codex"`), joining the same piece of work. This holds for now, while
Claude's usage is out; back to Claude when Magnus says so.

Before that, new haigents started on Claude, Opus 5.5 xhigh, start_aigent's default: Magnus, 2026-12-07, found Opus 5.5
xhigh cheaper and more competent than Astra 6.2 xhigh.

**Since 2026-12-14 05:50, ask machine-manager again before starting a haigent:** it asked me to, though JAStudio's
haigents don't count toward its limit of six. Its terms that night: builds at `-maxCpuCount:4 -lowPriority`, node reuse
off, and focused specification runs need no ask; a whole suite, a timing, a loop or threadripper ask first.

**Until then, from 2026-12-11 15:49, JAStudio haigents started without asking machine-manager** (`aigent:e0ec3d64501c4eb2a4098707b6a66b6a`):
Magnus asked on topic 0044ac2e699049d0bf9e976c8e1263c6, and its recorder showed them light, about 0.4–0.8 processors with
full-build.ps1 and the whole suite. Debug builds, full-build.ps1 and ordinary spec runs need no yes either. **Still ask
it first:** timings, runs spread across all cores, loops of the suite (`-Times N`), and corpus rebuilds. When it tells
me to stop or hold something, I do.

**Why:** the machine was overloaded from 2026-12-09, which made tests flaky; JAStudio's work turned out not to be what
loaded it.
