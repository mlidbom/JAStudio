---
name: edit-mode-off-the-anki-card
description: "On main 2026-12-11 (ed389d76f..f5008714c), CI green, reported on 9246a76e981c4de08bd5ac793d33b232; follow-up correction asked of the haigent (comments, setting title, a rename), then it ends"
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

**16:10, on main** (ed389d76f, 155cc1f9d, c829646dc, f5008714c), CI run 48809426718 green, reported on the topic. The
host now says the mode: enum `BreakdownMode` (`Reading`, `Edit`). Correction asked: `refactor:` comments for the token
view models' home and the misnamed namespace `JAStudio.Core.UI.Web.Sentence`, `review-naming:` on `BreakdownMode.Reading`,
rename `MatchIsDisplayed` unless unidic touches it, retitle the setting; then it merges, checks CI, reports and ends.
Waiting for that report. Magnus tagged the topic closed/done at 16:19: post only one line there, the setting's new title. Told unidic-migration-worktree_1 the merge breaks
`MatchesDisplayedOutsideEditMode` (now `DisplayedMatches`). Flaky `When_describing_what_the_heap_holds`: a `bug:` comment
at `HeapCensus`; fix it if it turns CI red.
