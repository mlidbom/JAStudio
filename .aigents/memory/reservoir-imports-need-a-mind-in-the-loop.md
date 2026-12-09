---
name: reservoir-imports-need-a-mind-in-the-loop
description: Every deck or source imported into the sentence reservoir is looked at by a mind (Claude or Magnus) with tooling; never a fully automatic bulk import
metadata:
  node_type: memory
  type: feedback
  originSessionId: 7a91545c-d922-45c0-b583-910856eba2c4
  modified: 2026-11-12T01:19:08.926Z
---

Importing into the sentence reservoir is never fully automatic: every deck gets a mind in the loop, Claude or Magnus,
working with good tooling. Is it essentially a duplicate? Does it hold data the automatic import doesn't handle? Are its
columns mapped right? Does some data need adjusting to fit what's imported already? A problematic deck is set aside for
discussion, not imported in a way that may be wrong. Detection only proposes.

**Why:** Magnus, 2026-11-12, after the first reservoir runs imported about 1,400 decks by detection alone: "I think I
want a mind in the loop for every import." About a thousand decks one at a time is reasonable work given tooling.

**How to apply:** when working on the reservoir's import, build tooling that helps a reviewer decide per deck, and a
place for decks set aside, rather than more automation that imports unseen. Sentence value is to be judged by the
rarity of raw tokenizer tokens and of the full parse's matches. The direction and measurements are in
`dev_docs/todo/expanding-the-sentence-corpus.md` ("Magnus's direction for importing").
