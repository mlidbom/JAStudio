---
name: review-matching-comments-instead-of-waiting
description: "In the matching-condition work, make naming/design calls myself and mark each with a comment: //review-naming:matching: for a name, //review:matching: for the rest; Magnus polishes names at the end"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 80ff4358-fe71-4a05-a6ee-db79fe1e71f5
  modified: 2026-11-14T05:18:54.176Z
---

During the matching-configuration redesign, don't stop for Magnus's naming or design-taste pass. Rename where I'm
confident a name is clearly better, and put each question for his pass in a comment at the code it concerns:
`//review-naming:matching:` for one that is only about a name (a rename I made, a name I doubt), and `//review:matching:`
for the rest, such as a design call he may not share. Questions not tied to code go in
`dev_docs/matching-configuration.md` (its open questions). He polishes the ubiquitous language at the end of the work.

The `review-naming:` tag is from the rule on tagged todo comments (Magnus, 2026-11-14: "Any review comment that is only
about the name of something would use this new tag"). It applies to naming calls in any work, with the work's own area
after it. The comments written before 2026-11-14 are all `//review:matching:`, whichever kind they are.

**Why:** Magnus (2026-11-10): "You are so incredibly much faster than me that if we wait for me to catch up progress
will slow to a halt." He'd read ~40% of the design doc while increment 1 was built. He proposed the comment format.

**How to apply:** commit increments whenever it helps, without asking: work toward an agreed goal needs no go-ahead
to commit (Magnus, 2026-11-11); list the comments of both tags added in each report (`grep -rnE "review(-naming)?:matching:" src`). The
format is described in the doc's section "Naming and design questions: `review:matching:` comments". Related:
[[matching-configuration-will-become-a-tree]].
