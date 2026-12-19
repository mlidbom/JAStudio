---
name: cutting-the-anki-umbilical
description: "Anki optional: done 2026-12-11 (f777b7000, follow-up ef1f5d01a), CI green, topic f59dd632f6594208abde8aab4ae4fe44 closed; ui_show_tooltip/ui_refresh removed 2026-12-13 (1e3b16bd9)"
metadata:
  node_type: memory
  type: project
  originSessionId: bb1f3435-bc1b-4600-8dc7-ac18841ce509
  modified: 2026-12-13T10:07:12.751Z
---

Magnus, 2026-12-11, topic f59dd632f6594208abde8aab4ae4fe44: "JAStudio considers Anki an entirely optional studying
addon, NOT a required runtime dependency." Nothing talks to Anki but the Sync and the actions about Anki by nature
(previewer, browser, suspend, Anki tags, `anki::` renames, imports), which say "Anki can't be used right now" without
it. Settled with him: no parallel corpora (only main's corpus is used with his production profile); orphan study-notes
are deleted by a manual button in the Studying window; suspend and Anki tags keep needing Anki.

**Done 2026-12-11** by the haigent anki-optional, ended: on main c76581edf..f777b7000, follow-up ef1f5d01a (the
"fatal" types renamed to `IUnhandledExceptionHandler`, `UnhandledExceptionDialog` and siblings, with `review-naming:`
comments; a failed background task logged once). CI green on both. Not tried live with Anki closed: the trial steps are
on the topic, which Magnus closed at 16:43.

**Left for later:** `ui_show_tooltip` and `ui_refresh`, in the add-on's `functions_on_ankis_windows.py` and
`IAnkisWindows.ShowATooltip`/`Refresh`, are unused by main but kept, with `todo:` comments, because Magnus's Anki loads
the main checkout's add-on (symlink) while his JAStudio ran from worktree_1, whose older code calls them. Removed on
both sides 2026-12-13 (`1e3b16bd9`), once `unidic` reached main. Also left: an import run half done if Anki closes mid-run (importing is going away).
