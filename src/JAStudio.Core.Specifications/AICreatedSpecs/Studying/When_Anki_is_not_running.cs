using System;
using System.Linq;
using Compze.Abstractions;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Note.Tagging;
using JAStudio.Core.Studying;
using JAStudio.Core.TestUtils;
using static Compze.Must.MustActions;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs.Studying;

/// <summary>
/// JAStudio while Anki isn't running: Anki is an optional studying add-on, not something JAStudio needs to run (Magnus, 2026-12-11). What needs no<br/>
/// Anki works, and what is about Anki by nature fails with why (<see cref="SRSCannotBeUsedNowException"/>), changing nothing. The sentence 家に帰る,<br/>
/// whose study-note in Anki has its reading card suspended and the tag <c>leech</c>, in a collection loaded while Anki ran.
/// </summary>
public class When_Anki_is_not_running : SpecificationStartingWithAnEmptyCollection, IAIGeneratedSpec
{
   protected JPCollection Collection { get; }
   protected PretendAnki Anki { get; }
   protected SRSSync Sync { get; }
   readonly EntityId _idOfTheSentence;

   public When_Anki_is_not_running()
   {
      Collection = GetService<JPCollection>();
      Anki = GetService<PretendAnki>();
      Sync = GetService<SRSSync>();
      var sentence = WithAStudyNote(CreateTestSentence("家に帰る", "Go home"));
      _idOfTheSentence = sentence.Id;
      Anki.SuspendTheCard(sentence, CardTypes.Reading);
      Anki.Tag(sentence, "leech");
      Collection.ReloadFromBackend();
      Anki.Close();
   }

   protected SentenceNote TheSentence => Collection.Sentences.WithIdOrNone(_idOfTheSentence) ?? throw new InvalidOperationException("The sentence is gone.");

   /// <summary>What the sentence holds of its study-note: whether it has one, whether a card of it is suspended, and its Anki tags.</summary>
   protected object WhatTheSentenceHoldsOfItsStudyNote() =>
      new { HasAStudyNote = TheSentence.HasAStudyNote(), HasSuspendedCards = TheSentence.HasSuspendedCards(), AnkiTags = TheSentence.AnkiTags.Select(it => it.Name).ToList() };

   static readonly object WhatTheSentenceHeldOfItsStudyNoteAtTheLoad = new { HasAStudyNote = true, HasSuspendedCards = true, AnkiTags = new[] { "anki::leech" }.ToList() };

   [XF] public void a_sync_cannot_run_and_says_that_Anki_is_not_running() => Sync.WhyItCannotRunNow.Must().Be("Anki isn't running, or has no profile open.");

   [XF] public void unsuspending_the_sentences_cards_fails_saying_that_Anki_is_not_running() =>
      Invoking(() => TheSentence.UnsuspendAllCards()).Must().Throw<SRSCannotBeUsedNowException>().Which.Why.Must().Be("Anki isn't running, or has no profile open.");

   [XF] public void adding_an_Anki_tag_to_the_sentence_fails_saying_that_Anki_is_not_running() =>
      Invoking(() => AnkiTagChanges.AddTo([TheSentence], Tags.Anki.For("marked"))).Must().Throw<SRSCannotBeUsedNowException>().Which.Why.Must().Be("Anki isn't running, or has no profile open.");

   protected AnkiTagChanges AnkiTagChanges => GetService<AnkiTagChanges>();

   public class after_trying_to_unsuspend_the_sentences_cards : When_Anki_is_not_running
   {
      public after_trying_to_unsuspend_the_sentences_cards() => Invoking(() => TheSentence.UnsuspendAllCards()).Must().Throw<SRSCannotBeUsedNowException>();

      [XF] public void the_sentence_still_has_its_study_note_its_suspended_card_and_its_Anki_tag() => WhatTheSentenceHoldsOfItsStudyNote().Must().DeepEqual(WhatTheSentenceHeldOfItsStudyNoteAtTheLoad);
   }

   public class after_trying_to_add_an_Anki_tag_to_the_sentence : When_Anki_is_not_running
   {
      public after_trying_to_add_an_Anki_tag_to_the_sentence() => Invoking(() => AnkiTagChanges.AddTo([TheSentence], Tags.Anki.For("marked"))).Must().Throw<SRSCannotBeUsedNowException>();

      [XF] public void the_sentence_still_has_its_study_note_its_suspended_card_and_its_Anki_tag() => WhatTheSentenceHoldsOfItsStudyNote().Must().DeepEqual(WhatTheSentenceHeldOfItsStudyNoteAtTheLoad);
   }

   public class adding_an_Anki_tag_to_a_sentence_with_no_study_note : When_Anki_is_not_running
   {
      readonly SentenceNote _sentenceWithNoStudyNote;

      public adding_an_Anki_tag_to_a_sentence_with_no_study_note()
      {
         _sentenceWithNoStudyNote = CreateTestSentence("駅に行く", "Go to the station");
         AnkiTagChanges.AddTo([_sentenceWithNoStudyNote], Tags.Anki.For("marked"));
      }

      [XF] public void needs_no_Anki_and_gives_it_no_Anki_tag() => _sentenceWithNoStudyNote.AnkiTags.Select(it => it.Name).Must().BeEmpty();
   }

   public class after_reloading_the_collection_from_disk : When_Anki_is_not_running
   {
      public after_reloading_the_collection_from_disk() => Collection.ReloadFromBackend();

      [XF] public void the_collection_is_loaded() => Collection.IsInitialized.Must().BeTrue();
      [XF] public void the_sentence_keeps_its_study_note_its_suspended_card_and_its_Anki_tag() => WhatTheSentenceHoldsOfItsStudyNote().Must().DeepEqual(WhatTheSentenceHeldOfItsStudyNoteAtTheLoad);

      public class and_once_Anki_has_started_and_its_study_note_was_deleted_there_and_a_sync_ran : after_reloading_the_collection_from_disk
      {
         public and_once_Anki_has_started_and_its_study_note_was_deleted_there_and_a_sync_ran()
         {
            Anki.Start();
            Anki.DeleteTheStudyNoteOf(TheSentence);
            Sync.Run();
         }

         [XF] public void the_sentence_has_no_study_note() => TheSentence.HasAStudyNote().Must().BeFalse();
         [XF] public void it_has_no_suspended_card() => TheSentence.HasSuspendedCards().Must().BeFalse();
         [XF] public void it_has_no_Anki_tag() => TheSentence.AnkiTags.Select(it => it.Name).Must().BeEmpty();
      }
   }
}
