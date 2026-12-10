---
name: hold-on-the-tevent-analyzers
description: "Open since 2026-12-10 01:09: act on no CompzeTeventive0001-0008 warning, nor drop a CA1715 setting for the suppressor, until compze-owner-rep says a version Magnus signed off on is out"
metadata:
  node_type: memory
  type: project
  originSessionId: dfb2429e-e012-4434-a5a9-0f52df4d4270
  modified: 2026-12-10T00:10:34.299Z
---

**Magnus's word, forwarded by compze-owner-rep on 2026-12-10 01:09** (his topic d593be2e349e429d812d579a654bbc6e,
said to tooling-with-magnus): the tevent analyzers in Compze.Teventive 0.21.0-alpha and later encode Teventive design
rules he hasn't signed off on. "do not act on the warnings from this until a version that I have actually signed off on
is released."

For JAStudio:
- **Change no code for CompzeTeventive0001-0008 warnings,** nor drop a CA1715 setting because of the suppressor, until
  compze-owner-rep says a signed-off version is out.
- **What already happened stays as it is:** `fb68b74a1` removed the four tevent files' `#pragma warning disable CA1715`
  because of 0.21's suppressor. JAStudio is on Teventive 0.22 (`ab010f566`), whose suppressor, now in
  Compze.Tessaging.Abstractions 0.18, still covers them. The analyzers flag nothing in JAStudio.
- **Told compze-owner-rep all of this on 2026-12-10 01:12.**

This is a hold for now, not a standing rule: it ends when compze-owner-rep says so. Related:
[[compze-systemce-0-24-upgrade]].

**Since Teventive 0.22.1 (`6e6f1513b`, 2026-12-10 01:45)** CompzeTeventive0001-0008 are off by default, until Magnus
signs off on their rules. JAStudio has no `.editorconfig` lines for them. The hold still stands.
