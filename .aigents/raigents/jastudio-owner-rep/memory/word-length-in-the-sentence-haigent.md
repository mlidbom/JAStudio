---
name: word-length-in-the-sentence-haigent
description: "The 食べる card bug: stored matches measure words by their dictionary form; Magnus's go on topic 2f4ecd2ce3f24c758aea9372b6ad5fa7; haigent word-length-in-the-sentence waits for a place, then I rebuild Magnus's corpus on main"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T08:28:25.469Z
---

**The bug:** `ParsedMatch.EndIndex` is start + the stored form's length, and a base-form match stores the dictionary
form. A shortened word at a sentence's end (「…好きなだけ食べ」) then ends past the sentence, and
`VocabSentenceViewModel.FormatSentence` throws, failing the vocab's whole card. 438 of 637,156 stored matches (corpus
8f74b683), among 48 vocab; 14 of them surface matches, unexplained. Count script:
`C:\Dev\AgentTMP\a43b85ab\matches-past-the-sentence-end.py <corpus>\sentences`.

**Magnus's go, 2026-12-09 08:57:** "Create a new topic for this please, and start work on it when you get a slot", on
my recommendation: store each word's length in the sentence and highlight by it. Topic:
2f4ecd2ce3f24c758aea9372b6ad5fa7, where I report.

**The haigent `word-length-in-the-sentence`,** brief `C:\Dev\AgentTMP\a43b85ab\word-length-in-the-sentence-brief.md`
(plus a note that its first rebuild checks fd1f2b1f7 changed no parsing): started 09:27 at
`aigent:cb4b47060e30427584f97ef4904beb34`, with the topic. It rebuilds only its worktree's corpus, asking
machine-manager before each rebuild, and commits nothing there. Waiting for its report; tell machine-manager when it
ends.

**After it merges, mine to do:** the corpus change on `main`, by the skill `changing-what-the-corpus-stores`'s last
section: full rebuild in the headless JAStudio's corpus worktree, check against the haigent's report, commit corpus and
pointer, fast-forward Magnus's checkout. Magnus, 09:01 on the topic: he isn't using JAStudio now and will say if he
starts; "If it is not running when this starts, just go ahead and do the migration". So check that no JAStudio of his
runs (`list_the_running_jastudios`), and if none, go ahead without asking; if one runs, ask him on the topic. End with
the restart notice either way.
