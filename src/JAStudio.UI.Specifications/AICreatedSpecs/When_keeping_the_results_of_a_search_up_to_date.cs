using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.Search;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Note.Tagging;
using JAStudio.Core.Studying;
using JAStudio.Core.TestUtils;
using JAStudio.UI.ViewModels.Workspace.Navigation;
using JAStudio.UI.ViewModels.Workspace.Navigation.SearchResults;

// ReSharper disable InconsistentNaming

namespace JAStudio.UI.Specifications.AICreatedSpecs;

/// <summary>
/// The results keep showing the same notes until the search changes or is refreshed, each row showing its note as it is now.<br/>
/// A refresh keeps the rows of the notes still found, so they stay where they are and selected if they were.
/// </summary>
public class When_keeping_the_results_of_a_search_up_to_date : SpecificationUsingAWorkspace, IAIGeneratedSpec
{
   /// <remarks>review-naming: SentenceAboutHome and SentenceAboutSchool are the sentences' questions, yet their snames claim to be the sentences,<br/>
   /// so the note is <see cref="TheSentenceAboutHome"/>. TheQuestionOfTheSentenceAboutHome would tell the truth (Claude, 2026-12-09).</remarks>
   const string SentenceAboutHome = "家に帰る";
   const string SentenceAboutSchool = "学校に行く";
   static readonly TimeSpan TimeToWaitForTheSearch = TimeSpan.FromSeconds(10);

   readonly NoteSearchViewModel _search;

   /// <summary>The search, once it has caught up (<see cref="SpecificationUsingAWorkspace.OnceCaughtUp{TViewModel}"/>).</summary>
   NoteSearchViewModel TheSearch => OnceCaughtUp(_search);

   readonly INoteReference<SentenceNote> _sentenceAboutHomeReference;
   /// <remarks>review-naming: TheSentenceAboutHome was _sentenceAboutHome (Claude, 2026-12-09): the constant <see cref="SentenceAboutHome"/> is its question. When_syncing_with_the_spaced_repetition_system calls its sentence about home TheSentenceAboutHome too.</remarks>
   SentenceNote TheSentenceAboutHome => _sentenceAboutHomeReference.Current;
   readonly SentenceSearchResultViewModel _rowOfTheSentenceAboutHome;

   /// <summary>The row of the sentence about home, once it has caught up (<see cref="SpecificationUsingAWorkspace.OnceCaughtUp{TViewModel}"/>).</summary>
   SentenceSearchResultViewModel TheRowOfTheSentenceAboutHome => OnceCaughtUp(_rowOfTheSentenceAboutHome);

   int _timesTheRowToldTheGridToReadItsValuesAgain;

   protected When_keeping_the_results_of_a_search_up_to_date()
   {
      _sentenceAboutHomeReference = WithAStudyNote(CreateTaggedSentence(SentenceAboutHome)).Reference();
      TheSentenceAboutHome.SetStudyingStatus(UnsuspendedReadingCard());

      _search = Workspace.Navigation.Search;
      TheSearch.AddCondition(NoteProperties.Tags.Include("source::anime"));
      KeepRunningTheUIThreadUntil(() => !TheSearch.IsSearching && FoundSentences().Count == 1, TimeToWaitForTheSearch).Must().BeTrue();
      _rowOfTheSentenceAboutHome = FoundSentences().Single();
      TheRowOfTheSentenceAboutHome.PropertyChanged += (_, _) => Interlocked.Increment(ref _timesTheRowToldTheGridToReadItsValuesAgain);
   }

   CardStudyingStatus SuspendedReadingCard() => ReadingCard(isSuspended: true);
   CardStudyingStatus UnsuspendedReadingCard() => ReadingCard(isSuspended: false);

   CardStudyingStatus ReadingCard(bool isSuspended) =>
      new(GetService<StudyNoteIds>().RequiredStudyNoteIdOf(TheSentenceAboutHome.Id), CardTypes.Reading, isSuspended, NoteTypes.Sentence);

   /// <summary>Whether the row told the grid to read its values again, once every tevent published so far has been observed.</summary>
   bool TheRowToldTheGridToReadItsValuesAgain
   {
      get
      {
         WaitUntilEveryTeventPublishedHasBeenObserved();
         return Volatile.Read(ref _timesTheRowToldTheGridToReadItsValuesAgain) > 0;
      }
   }

   SentenceNote CreateTaggedSentence(string question)
   {
      var sentence = CreateTestSentence(question, "an answer");
      sentence.Edit(it => it.Tags.Set(Tag.FromName("source::anime")));
      return sentence.Reference().Current;
   }

   List<SentenceSearchResultViewModel> FoundSentences() => [..TheSearch.Results.Sentences.Results];

   void Refresh()
   {
      TheSearch.RefreshCommand.Execute(null);
      KeepRunningTheUIThreadUntil(() => !TheSearch.IsSearching, TimeToWaitForTheSearch).Must().BeTrue();
   }

   public class after_another_matching_sentence_is_created : When_keeping_the_results_of_a_search_up_to_date
   {
      public after_another_matching_sentence_is_created() => CreateTaggedSentence(SentenceAboutSchool);

      [XF] public void the_results_do_not_show_it_yet() => FoundSentences().Select(it => it.Question).Must().SequenceEqual([SentenceAboutHome]);

      public class and_refreshing_the_results : after_another_matching_sentence_is_created
      {
         public and_refreshing_the_results() => Refresh();

         [XF] public void the_results_show_both_sentences() => FoundSentences().Select(it => it.Question).Order().Must().SequenceEqual(new[] { SentenceAboutHome, SentenceAboutSchool }.Order());
         [XF] public void the_sentence_found_before_keeps_its_row() => FoundSentences().Select(it => new { Sentence = it.Note.GetQuestion(), IsTheRowFoundBefore = ReferenceEquals(it, TheRowOfTheSentenceAboutHome) }).Must().Satisfy(rows => rows.Any(it => it.IsTheRowFoundBefore));
      }
   }

   /// <summary>The student suspended the card in Anki, and JAStudio then reads the study-notes from Anki again, as its sync with Anki does.</summary>
   public class after_reading_the_study_notes_from_Anki_again_finds_the_reading_card_of_a_found_sentence_suspended : When_keeping_the_results_of_a_search_up_to_date
   {
      public after_reading_the_study_notes_from_Anki_again_finds_the_reading_card_of_a_found_sentence_suspended()
      {
         GetService<PretendAnki>().SuspendTheCard(TheSentenceAboutHome, CardTypes.Reading);
         GetService<JPCollection>().ReadTheStudyNotesFromTheSRSAgain();
      }

      [XF] public void the_row_tells_the_grid_to_read_its_values_again() => TheRowToldTheGridToReadItsValuesAgain.Must().BeTrue();
      [XF] public void the_row_shows_the_sentence_as_no_longer_studying_reading() => TheRowOfTheSentenceAboutHome.IsStudyingReading.Must().BeFalse();
   }

   public class after_the_studying_status_of_a_found_sentence_changes_without_any_notification : When_keeping_the_results_of_a_search_up_to_date
   {
      public after_the_studying_status_of_a_found_sentence_changes_without_any_notification() => TheSentenceAboutHome.SetStudyingStatus(SuspendedReadingCard());

      [XF] public void the_row_does_not_tell_the_grid_to_read_its_values_again() => TheRowToldTheGridToReadItsValuesAgain.Must().BeFalse();

      public class and_refreshing_the_results : after_the_studying_status_of_a_found_sentence_changes_without_any_notification
      {
         public and_refreshing_the_results() => Refresh();

         [XF] public void the_row_tells_the_grid_to_read_its_values_again() => TheRowToldTheGridToReadItsValuesAgain.Must().BeTrue();
      }
   }
}
