---
name: ui-specs-only-for-real-risk
description: "Specs for UI code only where it carries significant risk; don't bend over backwards, and don't rewrite old specs unprompted"
metadata:
  node_type: memory
  type: feedback
  originSessionId: a8f7ccaa-98f8-41cc-840d-b7b815b1c2ae
  modified: 2026-11-06T12:42:09.038Z
---

Write specifications for UI code (view models, editors, the workspace) only where a bug would carry significant risk,
such as data written to notes wrongly. Don't bend over backwards to make UI code testable or to reach full coverage, and
don't rewrite existing old-style specs (like the flat `[Fact]` `MenuSpecificationTests`) as a side task.

**Why:** On 2026-11-06, after the workspace editors got their first UI specs (`SpecificationUsingAWorkspace`), Magnus
said: "Unless you think it introduces significant risks, we don't have to bend over backwards to test UI code I would
say. We also don't have to rewrite specs right now."

**How to apply:** When reporting what isn't covered, list UI coverage gaps only if they're risky; don't present missing
UI specs as a to-do by default. Core logic still gets specs as usual. Related: [[incremental-not-waterfall]]
