---
name: word-length-in-the-sentence-haigent
description: "The 食べる card bug, fixed and migrated 2026-12-09 (main 50bd21b24, corpus a130af788d6, pointer fe0fa3c5b); one question open for Magnus on topic 2f4ecd2ce3f24c758aea9372b6ad5fa7: touching words counted as covering"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T09:07:03.758Z
---

**Done, 2026-12-09:** each stored match has `LengthInTheSentence`, and the cards highlight by it. The haigent
`word-length-in-the-sentence` merged 50bd21b24 and ended. I ran the rebuild on main in the headless corpus worktree
(61 s; 49,272 sentence files, only that value added, 637,156 times), committed corpus a130af788d6, fast-forwarded
Magnus's checkout with no JAStudio running (his go: "If it is not running when this starts, just go ahead"), deleted
its old load caches, pushed, recorded the pointer in fe0fa3c5b, and checked his checkout loads. Reported on
2f4ecd2ce3f24c758aea9372b6ad5fa7 at 10:08.

**Git on 49k files is slow here:** `git add -A` took 6 min 15 s (Defender, machine-manager thinks); the rebuild itself
a minute.

**Open, asked on the topic at 10:08, recommending yes:** `VocabSentenceMatchViewModel.ShadedBy` and `YieldsTo` compare
with `<=` against an EndIndex past the last character, so a word only touching another counts as covered by it. A fix
changes what some cards shade; a haigent on his yes, no corpus change needed.

**Left at the code for him:** a `review:` at `VocabMatch.StartIndexInternal`: a vocab whose question is longer than
its form (んでください) is placed with the extra part for でください and without for で下さい. And
`LengthInTheSentence` for his naming pass.
