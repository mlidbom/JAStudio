---
name: shared-condition-names-say-what-it-is-for
description: "a shared-condition's name says its domain meaning in Japanese (what it is for), never what it tests; research the vocab and sentences before proposing one"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 80ff4358-fe71-4a05-a6ee-db79fe1e71f5
  modified: 2026-11-12T15:48:05.268Z
---

A shared-condition's name must say what the condition is for, its meaning in Japanese grammar, not what it tests. Names
read off the code, such as `Token.EndsInN` for `Surface.EndsWithOneOf("ん")` or `Word.StartsInATeFormAfterN`, don't help.

**Why:** Magnus, 2026-11-12, on the candidates `find_the_conditions_vocab_share` found: "They need me or you to research
their domain meaning, what they are for, rather than what they do. Those names are not helpful". He put naming them off.

**How to apply:** before proposing a name for a condition vocab share, study what it's for: the vocab holding it, the
sentences they match in, and the grammar, such as which verb form a word follows and why. Propose only a name that says
that. If the research isn't done, say the condition needs it rather than offering a mechanical name. Relates to
[[review-matching-comments-instead-of-waiting]] and [[matching-configuration-will-become-a-tree]].
