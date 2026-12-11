using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Compze.SystemCE.ReactiveCE;
using JAStudio.Core;
using JAStudio.Core.Studying;
using JAStudio.Core.TaskRunners;

namespace JAStudio.UI.ViewModels.Studying;

/// <summary>
/// The Studying window: a <see cref="SyncButton"/>, as the workspace has, which starts JAStudio's sync with Anki (<see cref="SRSSync"/>), all<br/>
/// that the last sync did, and the study-notes in Anki that belong to no note, as the last sync found them, which a person can delete there.
/// </summary>
/// <remarks>
/// It shows the last sync whoever started it, such as the workspace's Sync button or JAStudio's MCP server, and when the window opens: the sync<br/>
/// keeps what it last did (<see cref="SRSSync.LastReport"/>), and notifies each sync (<see cref="SRSSync.Completed"/>).
/// </remarks>
partial class StudyingWindowViewModel : ObservableObject, IDisposable
{
   readonly ISRSWindows _ankisWindows;
   readonly SRSSync _sync;
   readonly BackgroundTaskManager _backgroundTaskManager;
   readonly IUIThreadDispatcher _uiThread;
   readonly IDisposable _followingTheSyncs;

#pragma warning disable CS8618 // For the XAML designer, which needs no services.
   [Obsolete("For the XAML designer/previewer only")]
   public StudyingWindowViewModel() {}
#pragma warning restore CS8618

   /// <param name="services">The services the window resolves the sync from.</param>
   public StudyingWindowViewModel(TemporaryServiceLocator services)
   {
      _sync = services.Resolve<SRSSync>();
      _ankisWindows = services.SRSWindows;
      _backgroundTaskManager = services.BackgroundTaskManager;
      _uiThread = services.Resolve<IUIThreadDispatcher>();
      SyncButton = new SyncButtonViewModel(services);

      _followingTheSyncs = _sync.Completed.Subscribe(report => _uiThread.PostToUIThread(() => Show(report)));
      if(_sync.LastReport is {} lastReport) Show(lastReport);
   }

   /// <summary>The window's Sync button: one click runs a sync, as the workspace's does.</summary>
   public SyncButtonViewModel SyncButton { get; }

   /// <summary>What the last sync did, a line for each thing, or that none has been made.</summary>
   [ObservableProperty] public partial IReadOnlyList<string> WhatTheLastSyncDid { get; set; } = ["No sync has been made since JAStudio started."];

   /// <summary>The study-notes in Anki that belong to no note, as the last sync found them: those that hold no corpus note's id first.</summary>
   [ObservableProperty]
   [NotifyCanExecuteChangedFor(nameof(ShowThemInAnkisBrowserCommand))]
   [NotifyCanExecuteChangedFor(nameof(DeleteThemCommand))]
   [NotifyPropertyChangedFor(nameof(DeleteThemLabel))]
   public partial IReadOnlyList<StudyNoteOfNoNoteRow> StudyNotesOfNoNote { get; set; } = [];

   /// <summary>Whether the study-notes of no note are being deleted: nothing else is asked of them meanwhile.</summary>
   [ObservableProperty]
   [NotifyCanExecuteChangedFor(nameof(ShowThemInAnkisBrowserCommand))]
   [NotifyCanExecuteChangedFor(nameof(DeleteThemCommand))]
   public partial bool IsDeleting { get; set; }

   /// <summary>What the last deletion of the study-notes of no note did, or empty when none has been made since the window opened.</summary>
   [ObservableProperty] public partial string WhatTheLastDeletionDid { get; set; } = "";

   /// <summary>The delete button's text, which says how many it deletes: "Delete the 3 study-notes whose note is gone".</summary>
   public string DeleteThemLabel => $"Delete the {StudyNotesCounted(StudyNotesOfNoNote.Count)} whose note is gone";

   bool ThereAreStudyNotesOfNoNoteAndNoneAreBeingDeleted() => StudyNotesOfNoNote.Count > 0 && !IsDeleting;

   /// <summary>Opens Anki's browser on the study-notes that belong to no note, to look at them there, and to delete or mend them.</summary>
   [RelayCommand(CanExecute = nameof(ThereAreStudyNotesOfNoNoteAndNoneAreBeingDeleted))]
   void ShowThemInAnkisBrowser() => _ankisWindows.OpenTheBrowserOn([.. StudyNotesOfNoNote.Select(it => it.AnkiNoteId)]);

   /// <summary>
   /// Deletes from Anki the study-notes listed as belonging to no note, with their cards and review history, in the background: those of them that<br/>
   /// still belong to no note (<see cref="SRSSync.DeleteTheStudyNotesOfNoNote"/>). The list a person sees is what guards it: nothing else asks.
   /// </summary>
   /// <remarks>Magnus, 2026-12-11: "Maybe make deleting orphans a manual step".</remarks>
   [RelayCommand(CanExecute = nameof(ThereAreStudyNotesOfNoNoteAndNoneAreBeingDeleted))]
   void DeleteThem()
   {
      List<long> theListed = [.. StudyNotesOfNoNote.Select(it => it.AnkiNoteId)];
      IsDeleting = true;
      _backgroundTaskManager.Run(() =>
      {
         try
         {
            var deleted = _sync.DeleteTheStudyNotesOfNoNote(theListed);
            _uiThread.PostToUIThread(() => ShowTheDeletion(deleted));
         }
         finally
         {
            _uiThread.PostToUIThread(() => IsDeleting = false);
         }
      });
   }

   void ShowTheDeletion(int deleted)
   {
      if(_sync.LastReport is {} lastReport) Show(lastReport);
      WhatTheLastDeletionDid = $"Deleted {StudyNotesCounted(deleted)} whose note is gone, at {DateTime.Now:HH:mm:ss}.";
   }

   static string StudyNotesCounted(int count) => count == 1 ? "1 study-note" : $"{count:N0} study-notes";

   void Show(SRSSyncReport report)
   {
      WhatTheLastSyncDid =
      [
         $"The last sync finished at {report.FinishedAt:HH:mm:ss} on {report.FinishedAt:yyyy-MM-dd}.",
         $"Study-notes read from Anki: {report.StudyNotesRead:N0}",
         $"Study-notes written, since they differed from what JAStudio writes: {report.NotesWhoseStudyNoteWasWritten.Count:N0}",
         $"Notes whose study-note had changed in Anki, in a card's studying status, in its tags, or in being new: {report.NotesWhoseStudyNoteHadChanged.Count:N0}",
         $"Notes whose study-note is gone from Anki: {report.NotesWhoseStudyNoteIsGone.Count:N0}",
         $"Study-notes in Anki that hold no corpus note's id: {report.StudyNotesThatHoldNoNotesId.Count:N0}",
         $"Study-notes in Anki that hold the id of a note JAStudio hasn't: {report.StudyNotesWhoseNoteTheCollectionHasNot.Count:N0}"
      ];
      StudyNotesOfNoNote =
      [
         .. report.StudyNotesThatHoldNoNotesId.Select(it => StudyNoteOfNoNoteRow.Of(it, "It holds no corpus note's id.")),
         .. report.StudyNotesWhoseNoteTheCollectionHasNot.Select(it => StudyNoteOfNoNoteRow.Of(it, "JAStudio has no note with the id it holds."))
      ];
   }

   public void Dispose()
   {
      _followingTheSyncs.Dispose();
      SyncButton.Dispose();
   }
}
