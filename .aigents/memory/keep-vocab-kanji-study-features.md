---
name: keep-vocab-kanji-study-features
description: Vocab/kanji study features stay; removal ideas are welcome but must never derail the corpus data-model goal
metadata:
  node_type: memory
  type: feedback
  originSessionId: a8f7ccaa-98f8-41cc-840d-b7b815b1c2ae
  modified: 2026-11-05T02:10:42.808Z
---

Magnus studies sentences, but studying vocab and kanji stays fully supported in JAStudio: mnemonics, studying
status, primary vocab, generated tags and so on. Only the Anki notes become minimal ("study-notes"). The single
agreed removal is the complex kanji primary-readings TTS audio generation. See `dev_docs/corpus-data-model.md`.

**Why:** On 2026-11-05 I turned "don't maintain anything beyond minimal Anki notes" into an audit proposing
~1,200 lines of deletions. Magnus stopped it. He said suggesting removable code is valuable and the suggestions
weren't unreasonable. The problem was derailing from the far more urgent goal (a clean object model with matching
JSON storage) to chase code that isn't in the way.

**How to apply:** Removal candidates may be mentioned briefly or parked, but keep them off the critical path.
Remove only what is actually in the way of the refactoring at hand. When Magnus narrows something down ("X can
go"), act on exactly X.
