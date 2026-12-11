---
name: edit-mode-off-the-anki-card
description: "Magnus's go 2026-12-11 13:36 to remove edit mode from the Anki sentence card only; haigent edit-mode-off-the-anki-card at work since 15:55, reports to me"
metadata:
  node_type: memory
  type: project
  originSessionId: bb1f3435-bc1b-4600-8dc7-ac18841ce509
  modified: 2026-12-11T12:38:01.994Z
---

**Magnus's go, 2026-12-11 13:36, topic 9246a76e981c4de08bd5ac793d33b232:** remove edit mode from the sentence card Anki's
reviewer shows (Blazor, `JAStudio.Web`). Not from the workspace's sentence page: "The parsing tab is not yet anywhere
good enough to take over." So the setting `ShowSentenceBreakdownInEditMode`, the `k` shortcut, the Options checkbox and the
workspace page's edit mode stay. Matches `dev_docs/jastudio-workspace.md`: the reviewer's Blazor pages stay for reading.

**Started 2026-12-11 15:55:** haigent `edit-mode-off-the-anki-card` (`aigent:18b3c14c09ae48d48957d58bc1064373`), worktree `C:\Dev\JAStudio.worktrees\edit-mode-off-the-anki-card`; it reports to me, I report on the topic.

**What the brief must say** (found 2026-12-11):
- The card's edit-mode parts: `SentenceTokens.razor` and `SentenceTokenTable.razor` (in `SentenceBreakdown.razor`),
  `SentenceInvalidForDisplay.razor` (in `SentenceBreakdownEntry.razor`), the `<wbr>` tags in `SentenceExpression.razor`,
  the EM badge (`SentenceViewToggleViewModel`, shown by `SentenceViewSettings.razor`), `sentence.scss` line ~81.
- The design point: Core's shared view models (`MatchViewModel`, `TextAnalysisViewModel`) read
  `Settings.ShowBreakdownInEditMode()` themselves, so the card must render as outside edit mode whatever the setting:
  whether a breakdown is in edit mode becomes the host's to say, the card always no, the workspace page the setting.
- The `k` shortcut is in `NoteViewShortcuts`, which Anki binds too (`EndpointsForTheAnkiAddOn`): haigent's judgment.
- Not a corpus change: display only.

Told Magnus on the topic what goes and what stays. Related: [[a-worktree-for-each-separate-piece-of-work]].
