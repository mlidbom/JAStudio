---
name: lf-line-endings-for-jastudio
description: "JAStudio's source repository checks text out with LF since 2026-12-09 (90110c0e0); the corpus repository and the specifications' corpus too since 2026-12-10 (575601d34ad, 1a2f2afe0)"
metadata:
  node_type: memory
  type: project
  originSessionId: 7c61c949-f698-4c1b-bbb3-5fb7f07ca178
  modified: 2026-12-09T12:44:36.540Z
---

**Done 2026-12-09 13:45, on Magnus's go** (his topic 8d41e0460d294da8a7ee1f1c35083a03, forwarded by tooling-with-magnus):
`.gitattributes` `* text=auto eol=lf`, batch files CRLF; `.editorconfig` `end_of_line = lf` (90110c0e0). The main
checkout rewritten with `C:/Dev/Cloyt/src/give-the-checkouts-the-line-endings-git-checks-out.ps1 -Checkout C:\Dev\JAStudio`.
Reported on the topic; machine-manager told.

**What broke, and the fix (8ea387fb6):** JAStudio writes a note's file with the platform's newline (Compze's
serializer), and `When_every_note_of_a_collection_is_kept_in_the_corpus_note_files` holds the specifications' corpus
(`src/JAStudio.Core.Specifications/LanguageServices/ParsingCases/Corpus`) to exactly what JAStudio writes. That folder
now has `text=auto !eol`, the machine's line endings.

**Left, told Magnus:**
- **The corpus repository** keeps the machine's line endings. Moving it to LF needs JAStudio to write LF everywhere,
  a change to what it writes: only if Magnus wants it.
- **The parked unidic worktree, worktree_1,** wasn't rewritten ([[the-unidic-worktree-is-parked]]). A haigent's new
  worktree is checked out with LF anyway.

**Superseded 2026-12-10:** Compze.Serialization.SystemTextJson 0.6.0 writes LF on every system, so the specifications'
corpus lost its `!eol` exception (1a2f2afe0) and the corpus repository got `* text=auto eol=lf` (575601d34ad), on
Magnus's go ([[compze-systemce-0-24-upgrade]]).
