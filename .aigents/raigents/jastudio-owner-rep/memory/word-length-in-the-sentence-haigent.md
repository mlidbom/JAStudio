---
name: word-length-in-the-sentence-haigent
description: "The 食べる card bug, fixed and migrated 2026-12-09 (main 50bd21b24, corpus a130af788d6, pointer fe0fa3c5b); topic 2f4ecd2ce3f24c758aea9372b6ad5fa7 closed 2026-12-10; touching words counted as covering moved to topic da2dd69818d04da48c96787c540c8389, bug/todo, no go yet"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T11:44:25.093Z
---

**Done, 2026-12-09:** each stored match has `LengthInTheSentence`, and the cards highlight by it. The haigent
`word-length-in-the-sentence` merged 50bd21b24 and ended. I ran the rebuild on main in the headless corpus worktree
(61 s; 49,272 sentence files, only that value added, 637,156 times), committed corpus a130af788d6, fast-forwarded
Magnus's checkout with no JAStudio running (his go: "If it is not running when this starts, just go ahead"), deleted
its old load caches, pushed, recorded the pointer in fe0fa3c5b, and checked his checkout loads. Reported on
2f4ecd2ce3f24c758aea9372b6ad5fa7 at 10:08.

**Git on 49k files is slow here:** `git add -A` took 6 min 15 s (Defender, machine-manager thinks); the rebuild itself
a minute.

**Open, asked on the topic at 10:08, explained again at 12:45 on his request, recommending yes:**
`VocabSentenceMatchViewModel.YieldsTo` compares with `<=` against an EndIndex past the last character, so the displayed
word right after a hidden vocab is greyed as the word it "gave way to": 68,101 of 244,819 shaded sentence entries on
vocab cards, such as に after 返事 in 「…お返事に満足…」. `ShadedBy` has the same comparison but changes nothing in the
corpus (I first told him wrongly that it did, and corrected it). Script:
`C:\Dev\AgentTMP\a43b85ab\touching-words-on-the-cards.py <corpus>`. A haigent on his yes; no corpus change. **2026-12-10 01:30 he tagged the topic bug and todo;** at 01:30 I asked whether that is a go now, offering to do it myself on a worktree (two comparisons, a specification each). **The same minute he removed todo and closed the topic, without answering:** no go. On his request it has its own topic, da2dd69818d04da48c96787c540c8389, tagged bug and todo: open, waiting for his go. The `review:` comment in `VocabSentencesVocabSentenceViewModel.ShadedBy` holds it at the code.

**Left at the code for him:** a `review:` at `VocabMatch.StartIndexInternal`: a vocab whose question is longer than
its form (んでください) is placed with the extra part for でください and without for で下さい. And
`LengthInTheSentence` for his naming pass.
