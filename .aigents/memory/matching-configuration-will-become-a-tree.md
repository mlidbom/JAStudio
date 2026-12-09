---
name: matching-configuration-will-become-a-tree
description: "The vocab matching configuration is being redesigned into a tree of conditions (match-conditions), increments recorded in dev_docs/matching-configuration.md; the goal is sentences that parse right without corrections on the sentence"
metadata:
  node_type: memory
  type: project
  originSessionId: 80ff4358-fe71-4a05-a6ee-db79fe1e71f5
  modified: 2026-11-10T23:51:43.890Z
---

Magnus (2026-11-08): the vocab matching configuration is being refactored into a flexible tree of conditions, like the
note search's. Magnus (2026-11-10): "to not use hardcoded conditions that only support AND conditions via checkboxes".
Goal, clarified (2026-11-11): sentences that parse right with no corrections on the sentence; hand-made conditions on
vocab are expected.

**Where it stands (2026-11-12):** increments 1 to 5 built: the condition model, matching through it, the corpus
migrated to stored match-conditions (`matching.condition`), the tree editor on the Matching tab, and conditions shown as code with a missing token as the empty token. Magnus chose the
tree editor before the yardstick: he wants to see and edit the tree while he studies. Next (agreed 2026-11-12): shared-conditions, the five small-tree rules among them,
with the rule editors going (6), then the yardstick, including Magnus's idea of the highlighted course words as tens of thousands of test samples, and
confirmed parses as regression tests (`dev_docs/improving-parsing.md`). Each increment's as-built design is in `dev_docs/matching-configuration.md`; read it
rather than this.

The earlier discussion from the summer of 2026 (branch `flexible-requires-forbids-rules`) is lost: transcripts are
deleted after 30 days, and no document from it exists. Don't search for it again.

**Why:** the doc is long and detailed; this memory is the pointer and the goal, so a new session starts from the right
frame.

**How to apply:** read the doc's as-built sections before touching matching. Naming questions go in `//review:matching:`
comments ([[review-matching-comments-instead-of-waiting]]). Related: [[incremental-not-waterfall]].
