---
name: compze-systemce-0-24-upgrade
description: "Done 2026-12-10 00:17: Compze SystemCE 0.25 and its set on main (1a2f2afe0..80e553a3e), corpus to LF (corpus 575601d34ad, source 3b80d2236); next: Compze.Teventive 0.21's tevent analyzers"
metadata:
  node_type: memory
  type: project
  originSessionId: e4e090ec-a428-4cb4-9fe7-112abcfa7ee1
  modified: 2026-12-09T23:16:44.537Z
---

**Done 2026-12-10 00:17,** by haigent `jastudio-compze-systemce-0-24` and me: SystemCE 0.25, Serialization.SystemTextJson
0.7.0, TypeIdentifiers 0.9.0, Must 0.15.0 and the patch set (`1a2f2afe0`), StringCE's char methods (`e5bd2298c`), Must's
`ContainExactlyInAnyOrder` (`80e553a3e`): 7 `todo:compze:` resolved. The corpus repository got `* text=auto eol=lf`
(`575601d34ad`, Magnus's go on 193db4554392418b8cba2a24a614b697, pointer in `3b80d2236`), since the serializer writes LF
on every system. His checkout, the headless-corpus worktree and the source's specifications' corpus were rewritten to
LF with `~/.claude/src/give-the-checkouts-the-line-endings-git-checks-out.ps1`. Checked: the old code's full rebuild
changed nothing; the new code's `save_every_note` and `full_rebuild` left git status empty. Reported on 193db455 (closed
by me) and on the three wish topics. Magnus was told to start JAStudio again.

**Left at the code by the haigent:** 2 `todo:compze:` for Must's `BeEmpty` needing `ToList()` on
`JsonElement.ArrayEnumerator`, and 2 in `When_describing_what_the_heap_holds` for `Must().Be` comparing a long and an
int as boxed objects.

**Next, not started:** tevent-analyzers (Compze) said at 00:13 that Compze.Teventive 0.21.0-alpha adds analyzers
CompzeTeventive0001-0008 on the tevent hierarchies (INoteTevent, IVocabTevent, IKanjiTevent, ISentenceTevent), and that
the `#pragma warning disable CA1715` lines in those four files can go. It needs an upgrade and fixes for whatever the
analyzers flag, as full-build refuses warnings: a haigent's work, with machine-manager's place.
