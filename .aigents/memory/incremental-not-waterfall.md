---
name: incremental-not-waterfall
description: "Don't front-load planning with long question lists; settle only what the next increment needs, defer the rest"
metadata:
  node_type: memory
  type: feedback
  originSessionId: a8f7ccaa-98f8-41cc-840d-b7b815b1c2ae
  modified: 2026-11-06T02:21:40.173Z
---

Magnus wants incremental work, not up-front planning. Ask only the questions the next concrete increment
actually needs. Defer every other decision until the work reaches it, and drop it if it no longer matters by then.

**Why:** On 2026-11-06, while planning the corpus data-model work (`dev_docs/corpus-data-model.md`), I gave him an
11-item list of detailed open questions: field lists, templates, priority, source, media and so on. His words:
"SOOOO many questions requiring tons of detailed planning and tons of decisions I'm not ready for. This is
turning into waterfall!" He wants the direction kept simple. Eliminate the need to use Anki one capability at a
time, and let what has to stay in Anki become clear from that.

**How to apply:**
- Propose the next increment concretely, with at most one or two questions, each with a default I'd go with.
- Keep deferred questions in the design doc, not in chat.
- When asked to list open questions, still group them by "blocks the next step" versus "later", and lead with
  the blocking few.

Related: [[keep-vocab-kanji-study-features]]
