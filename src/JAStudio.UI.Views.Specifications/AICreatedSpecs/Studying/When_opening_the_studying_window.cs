using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Anki;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Studying;
using JAStudio.Core.TestUtils;
using JAStudio.UI.Menus;
using JAStudio.UI.ViewModels.Studying;

// ReSharper disable InconsistentNaming

namespace JAStudio.UI.Views.Specifications.AICreatedSpecs.Studying;

/// <summary>
/// The Studying window, opened as from the workspace's main menu, in a collection loaded as at startup. The sentences 家に帰る and 駅に行く each<br/>
/// have a study-note in the pretend Anki: that of 家に帰る has another question there than JAStudio writes. An Anki note of one of JAStudio's<br/>
/// note types, with the question 孤児, holds no corpus note's id. The specification renders the window.
/// </summary>
public class When_opening_the_studying_window : SpecificationOpeningWindows, IAIGeneratedSpec
{
   protected PretendAnki Anki { get; }
   readonly Window _window;

   public When_opening_the_studying_window()
   {
      var sentenceAboutHome = WithAStudyNote(CreateTestSentence("家に帰る", "Go home"));
      WithAStudyNote(CreateTestSentence("駅に行く", "Go to the station"));
      Anki = GetService<PretendAnki>();
      Anki.ChangeTheFieldOfTheStudyNoteOf(sentenceAboutHome, AnkiFieldNames.Question, "家");
      Anki.AddAStudyNoteThatHoldsNoCorpusNoteId(new Dictionary<string, string> { [AnkiFieldNames.Question] = "孤児", [AnkiFieldNames.JasNoteId] = "" });
      GetService<JPCollection>().ReloadFromBackend();

      _window = Desktop.Run(() => MainMenuWindows.Studying.Open(Services));
      Desktop.SavePicture(_window, "StudyingWindow");
   }

   StudyingWindowViewModel ViewModel => ViewModelOf<StudyingWindowViewModel>(_window);

   Button TheDeleteButton => FindControlShowing<Button>(_window, Desktop.Run(() => ViewModel.DeleteThemLabel));

   void PressSync() => Desktop.Mouse.Click(FindControlShowing<Button>(_window, "Sync"));

   [XF] public void it_says_that_no_sync_has_been_made() => Desktop.Run(() => ViewModel.WhatTheLastSyncDid).Must().SequenceEqual(["No sync has been made since JAStudio started."]);
   [XF] public void it_lists_no_study_notes_of_no_note() => Desktop.Run(() => ViewModel.StudyNotesOfNoNote.Count).Must().Be(0);
   [XF] public void its_Sync_button_is_not_marked_as_synced() => Desktop.Run(() => ViewModel.SyncButton.IsMarkedAsSynced).Must().BeFalse();

   public class then_pressing_Sync : When_opening_the_studying_window
   {
      public then_pressing_Sync()
      {
         PressSync();
         Desktop.WaitUntil(() => ViewModel is { SyncButton.IsSyncing: false, WhatTheLastSyncDid.Count: > 1 }, "the sync had finished");
         Desktop.SavePicture(_window, "StudyingWindowAfterASync");
      }

      /// <summary>What the last sync did, without its first line, which says when it finished.</summary>
      List<string> WhatTheSyncDid => Desktop.Run(() => ViewModel.WhatTheLastSyncDid.Skip(1).ToList());

      [XF] public void it_says_what_the_sync_did() =>
         WhatTheSyncDid.Must().SequenceEqual([
            "Study-notes read from Anki: 3",
            "Study-notes written, since they differed from what JAStudio writes: 1",
            "Notes whose study-note had changed in Anki, in a card's studying status, in its tags, or in being new: 0",
            "Notes whose study-note is gone from Anki: 0",
            "Study-notes in Anki that hold no corpus note's id: 1",
            "Study-notes in Anki that hold the id of a note JAStudio hasn't: 0"
         ]);

      [XF] public void it_lists_the_Anki_note_that_holds_no_corpus_note_id_saying_so() =>
         Desktop.Run(() => ViewModel.StudyNotesOfNoNote.Select(it => (it.Question, it.WhyItBelongsToNoNote)).ToList()).Must().SequenceEqual([("孤児", "It holds no corpus note's id.")]);

      [XF] public void the_question_of_the_sentence_about_home_is_in_Anki_as_JAStudio_writes_it() =>
         Anki.ReadAll().Select(it => it.Fields[AnkiFieldNames.Question]).Must().ContainExactlyInAnyOrder(["孤児", "家に帰る", "駅に行く"]);

      [XF] public void its_Sync_button_is_marked_as_synced() => Desktop.Run(() => ViewModel.SyncButton.IsMarkedAsSynced).Must().BeTrue();
      [XF] public void its_Sync_button_no_longer_shows_a_sync_under_way() => Desktop.Run(() => ViewModel.SyncButton.IsSyncing).Must().BeFalse();
      [XF] public void its_delete_button_says_how_many_it_deletes() => Desktop.Run(() => ViewModel.DeleteThemLabel).Must().Be("Delete the 1 study-note whose note is gone");

      public class and_then_pressing_the_delete_button : then_pressing_Sync
      {
         public and_then_pressing_the_delete_button()
         {
            Desktop.Mouse.Click(TheDeleteButton);
            Desktop.WaitUntil(() => ViewModel is { IsDeleting: false, StudyNotesOfNoNote.Count: 0 }, "the study-note was deleted");
            Desktop.SavePicture(_window, "StudyingWindowAfterDeletingTheStudyNotesOfNoNote");
         }

         [XF] public void the_Anki_note_that_holds_no_corpus_note_id_is_gone_from_Anki() =>
            Anki.ReadAll().Select(it => it.Fields[AnkiFieldNames.Question]).Must().ContainExactlyInAnyOrder(["家に帰る", "駅に行く"]);
         [XF] public void it_no_longer_lists_a_study_note_of_no_note() => Desktop.Run(() => ViewModel.StudyNotesOfNoNote.Count).Must().Be(0);
         [XF] public void it_says_how_many_it_deleted() => Desktop.Run(() => ViewModel.WhatTheLastDeletionDid).Must().StartWith("Deleted 1 study-note whose note is gone, at ");
         [XF] public void its_delete_button_can_not_be_pressed() => Desktop.Run(() => TheDeleteButton.IsEffectivelyEnabled).Must().BeFalse();
      }
   }

   /// <summary>A sync the window didn't start, as the workspace's Sync button or JAStudio's MCP server starts one.</summary>
   public class then_a_sync_started_elsewhere_finishes : When_opening_the_studying_window
   {
      public then_a_sync_started_elsewhere_finishes()
      {
         GetService<SRSSync>().Run();
         Desktop.WaitUntil(() => ViewModel is { SyncButton.IsSyncing: false, WhatTheLastSyncDid.Count: > 1 }, "the sync had finished");
      }

      [XF] public void it_says_how_many_study_notes_the_sync_read() => Desktop.Run(() => ViewModel.WhatTheLastSyncDid[1]).Must().Be("Study-notes read from Anki: 3");
      [XF] public void its_Sync_button_is_marked_as_synced() => Desktop.Run(() => ViewModel.SyncButton.IsMarkedAsSynced).Must().BeTrue();
   }

   public class then_pressing_Sync_while_Ankis_own_sync_is_under_way : When_opening_the_studying_window
   {
      public then_pressing_Sync_while_Ankis_own_sync_is_under_way()
      {
         Anki.StartItsOwnSync();
         PressSync();
         Desktop.WaitUntil(() => ViewModel is { SyncButton.IsSyncing: false, SyncButton.WhyTheSyncDidNotRun.Length: > 0 }, "the window said why the sync didn't run");
      }

      [XF] public void it_says_that_the_sync_cannot_run_since_Anki_is_syncing() => Desktop.Run(() => ViewModel.SyncButton.WhyTheSyncDidNotRun).Must().Be("The sync can't run now: Anki is syncing.");
      [XF] public void it_still_says_that_no_sync_has_been_made() => Desktop.Run(() => ViewModel.WhatTheLastSyncDid).Must().SequenceEqual(["No sync has been made since JAStudio started."]);
      [XF] public void its_Sync_button_is_still_not_marked_as_synced() => Desktop.Run(() => ViewModel.SyncButton.IsMarkedAsSynced).Must().BeFalse();
      [XF] public void its_Sync_button_shows_no_sync_under_way() => Desktop.Run(() => ViewModel.SyncButton.IsSyncing).Must().BeFalse();
   }
}
