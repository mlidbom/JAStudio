---
name: cutting-the-anki-umbilical
description: "Anki optional: on main 2026-12-11 (f777b7000), CI green, reported on f59dd632f6594208abde8aab4ae4fe44 with trial steps; follow-up asked of the haigent (fatal names, double logging, comments), then it ends"
metadata:
  node_type: memory
  type: project
  originSessionId: bb1f3435-bc1b-4600-8dc7-ac18841ce509
  modified: 2026-12-11T14:27:24.074Z
---

Magnus, 2026-12-11, topic f59dd632f6594208abde8aab4ae4fe44: "Nothing is supposed to sync to anki without clicking sync.
[...] JAStudio considers Anki an entirely optional studying addon, NOT a required runtime dependency." It replaced topic
3ba4ae12cae3483e875d6d0b8fd68169 (the TTS Use crash with Anki closed). Plan posted at 15:10, **waiting for his go**; then
one haigent, behind [[edit-mode-off-the-anki-card]] in machine-manager's queue unless he says otherwise.

**The survey (a subagent, read-only, verified by reading the code with Royder):**
- Should not need Anki: TTS Use and batch TTS (`UsingASpeech.Use` → `AnkisMediaFolder.Add` → `media_add_file`; the
  Sync copies no media today); "Reparse matching sentences" (`ShowAPassingMessage` → Anki's tooltip); "Reload the
  collection from disk" and the MCP reloads (`LoadFromBackendAfter` → `ReadAll` returns nothing: statuses, Anki tags and
  study-note ids wiped until the next Sync); "Delete with the Anki note" (`JPCollection.Delete` → `notes_delete` after the
  commit: half done); the headless JAStudio needs an Anki profile folder (`AnkiProfiles.CollectionFileOf`).
- About Anki by nature, crash today: open in previewer (menu, Ctrl+click on a card: HTTP 500), open in Anki's browser,
  suspend/unsuspend, Anki tags (tag editor, search results), renaming or deleting an `anki::` branch (UI thread, before
  the dialog), Import profiles (window constructor), import run Check/Run; MCP study-note tools.
- The Sync: `SRSSync.WhyItCannotRunNow` runs on the UI thread, ~1 s with a stale access file; `AnkiOverHttp.WhatHindersACallNow`
  catches only three exception types. `SRSAvailability.IsAvailable` is always true in the standalone.
- The cause of the crashes: `Program.EndAtOnceOnAnExceptionNothingHandled` FailFasts; Avalonia's
  `Dispatcher.UIThread.UnhandledException` catches input-event failures (checked in `Dispatcher.Send`), so the
  standalone can show them through `IFatalErrorHandler` instead, as the headless does (`FailuresNoCallWaitedFor`).

**15:20, Magnus:** suspend and Anki tags keep needing Anki ("OK"); "Delete with the Anki note" shouldn't exist, deleting
leftovers is the Sync's job. Answered: a delete records that its study-note is to go, the next Sync deletes it (the Sync
alone can't tell a leftover from another JAStudio's study-note); asked whether he ever wants the Anki note kept. Told him
the haigent gets the whole plan with that unless he objects; queued at machine-manager behind the edit-mode one.

**15:27, settled with Magnus:** no parallel corpora: only main's corpus is used with his production profile, and "the
study-notes are normal with several JAStudios" in `moving-jastudio-out-of-anki.md` was an aigent's assumption, to go.
Deleting orphan study-notes (both kinds: note not in the corpus, no note id) is a manual step: the Sync lists them, the
Studying view has a button "Delete the N study-notes whose note is gone". "Delete with the Anki note" goes; a delete
touches only JAStudio. No tombstones.

**Proposed:** the Sync copies the media its study-notes refer to; the reparse message in JAStudio; reload keeps the last
Sync's study-note data; delete-with-Anki-note refuses up front without Anki; headless starts without a profile; the
UI-thread boundary with "Anki isn't running" as a message, not "state can't be trusted". Suspend and Anki tags keep
needing Anki (his call, asked).

**Started 2026-12-11 15:56:** haigent `anki-optional` (`aigent:54bc906602874b79b14a4c320e356172`), worktree
`C:\Dev\JAStudio.worktrees\anki-optional`, with the whole plan above; it reports to me, I report on the topic.

**16:40, on main** (c76581edf..f777b7000), CI run 48815228303 green, reported on the topic with trial steps for Magnus
(not tried live: the haigent opened no windows on his desktop). Correction asked: rename `IFatalErrorHandler`,
`AvaloniaFatalErrorHandler`, `FatalErrorDialog` (review-naming comments), log a failed background task once, and a tagged
comment at `ui_show_tooltip`/`ui_refresh` (both sides): unused by main, but kept until `unidic` merges main, since
Magnus's Anki loads the main checkout's add-on (symlink) and his JAStudio ran from worktree_1. Then it merges, checks CI,
reports and ends. Magnus tagged the topic closed/done at 16:43: post there only if the follow-up changes what he sees. Left: import runs half-done if Anki closes mid-run
(importing is going away); `When_what_the_UI_thread_does_fails` builds its handler itself.
