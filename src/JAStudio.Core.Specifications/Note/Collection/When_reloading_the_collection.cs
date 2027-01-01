using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Compze.Abstractions;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.Vocabulary;
using JAStudio.Core.Storage;
using static Compze.Must.MustActions;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.Note.Collection;

/// <summary>The collection holds the vocab 行く and 来る, saved where the corpus keeps notes, before it's reloaded.</summary>
public abstract class When_reloading_the_collection : SpecificationStartingWithAnEmptyCollection
{
   protected JPCollection Collection { get; }
   protected VocabNote Vocab行く { get; }
   readonly int _teventsObservedInTheSetup;

   protected When_reloading_the_collection()
   {
      Collection = GetService<JPCollection>();
      Vocab行く = CreateVocab("行く", "to go", "いく");
      CreateVocab("来る", "to come", "くる");
      _teventsObservedInTheSetup = TeventsObservedSoFar().Count;
   }

   /// <summary>
   /// Each <see cref="ICollectionReloaded"/> observed since the setup, with the questions of the notes it added, changed and removed, in ordinal<br/>
   /// order, since the reload gives the notes in none.
   /// </summary>
   protected ReloadObserved[] ReloadsObserved() =>
      [.. TeventsObservedSoFar().Skip(_teventsObservedInTheSetup).OfType<ICollectionReloaded>().Select(it => new ReloadObserved(QuestionsOf(it.Added), QuestionsOf(it.Changed), QuestionsOf(it.Removed)))];

   ImmutableArray<string> QuestionsOf(IReadOnlyCollection<EntityId> notes) => [.. notes.Select(it => Collection.NoteFromNoteId(it)?.QuestionText ?? "<not in the collection>").Order(StringComparer.Ordinal)];

   protected record ReloadObserved(ImmutableArray<string> Added, ImmutableArray<string> Changed, ImmutableArray<string> Removed);

   protected IReadOnlyList<string> QuestionsOfTheVocabHeld() => [.. Collection.Vocab.All().Select(it => it.QuestionText).Order(StringComparer.Ordinal)];

   /// <summary>A copy of 行く, read from the text of its file, at 行く's version.</summary>
   protected VocabNote ACopyOf行く()
   {
      var serializer = GetService<NoteSerializer>();
      return serializer.DeserializeVocab(serializer.Serialize(Vocab行く));
   }

   /// <summary>Behind the collection's back, as when the corpus checkout changes on disk, 行く's file is replaced by a copy's whose answer is "to walk".</summary>
   public class after_a_notes_file_changed_on_disk : When_reloading_the_collection
   {
      readonly IReadOnlyList<JPNote> _notesChangedOnDisk;

      public after_a_notes_file_changed_on_disk()
      {
         var copy = ACopyOf行く();
         copy.SetCorpusAnswer("to walk");
         WriteTheFileOf(copy);

         _notesChangedOnDisk = Collection.ReloadFromBackend();
      }

      [XF] public void the_collection_holds_the_vocab_as_changed_on_disk() => Collection.Vocab.All().Single(it => it.Id == Vocab行く.Id).AnswerText.Must().Be("to walk");
      [XF] public void the_vocab_changed_on_disk_is_the_one_note_reported() => _notesChangedOnDisk.Select(it => it.QuestionText).Must().SequenceEqual(["行く"]);

      [XF] public void one_reload_is_observed_with_the_vocab_changed_on_disk_as_its_only_change() =>
         ReloadsObserved().Must().DeepEqual(new[] { new ReloadObserved([], ["行く"], []) });
   }

   /// <summary>
   /// Behind the collection's back, 行く's file is replaced by a copy's whose answer was changed and changed back, as when the corpus checkout gets a<br/>
   /// commit of a change that was undone: the two hold the same but for the version, which each change raised.
   /// </summary>
   public class after_only_the_version_in_a_notes_file_changed_on_disk : When_reloading_the_collection
   {
      readonly IReadOnlyList<JPNote> _notesChangedOnDisk;

      public after_only_the_version_in_a_notes_file_changed_on_disk()
      {
         var copy = ACopyOf行く();
         copy.SetCorpusAnswer("to walk");
         copy.SetCorpusAnswer(Vocab行く.CorpusAnswer);
         WriteTheFileOf(copy);

         _notesChangedOnDisk = Collection.ReloadFromBackend();
      }

      [XF] public void the_vocab_is_the_one_note_reported() => _notesChangedOnDisk.Select(it => it.QuestionText).Must().SequenceEqual(["行く"]);
      [XF] public void one_reload_is_observed_with_the_vocab_as_its_only_change() => ReloadsObserved().Must().DeepEqual(new[] { new ReloadObserved([], ["行く"], []) });
   }

   /// <summary>The reload makes a change to the corpus checkout first, which notes which vocab the collection holds while it's made.</summary>
   public class after_a_change_to_the_corpus_checkout : When_reloading_the_collection
   {
      readonly IReadOnlyList<string> _questionsOfTheVocabHeldDuringTheChange;

      public after_a_change_to_the_corpus_checkout()
      {
         IReadOnlyList<string> questionsOfTheVocabHeld = [];
         Collection.ReloadFromBackendAfter(() => questionsOfTheVocabHeld = QuestionsOfTheVocabHeld());
         _questionsOfTheVocabHeldDuringTheChange = questionsOfTheVocabHeld;
      }

      [XF] public void the_collection_holds_its_notes_as_they_were_during_the_change() => _questionsOfTheVocabHeldDuringTheChange.Must().SequenceEqual(["来る", "行く"]);
      [XF] public void the_collection_holds_the_notes_again_afterwards() => QuestionsOfTheVocabHeld().Must().SequenceEqual(["来る", "行く"]);
   }

   /// <summary>The change to the corpus checkout throws, as git's fast-forward does when git refuses it.</summary>
   public class after_a_change_to_the_corpus_checkout_that_fails : When_reloading_the_collection
   {
      readonly InvalidOperationException _failure;

      public after_a_change_to_the_corpus_checkout_that_fails() =>
         _failure = Invoking(() => Collection.ReloadFromBackendAfter(() => throw new InvalidOperationException("git refused the change"))).Must().Throw<InvalidOperationException>().Which;

      [XF] public void the_failure_reaches_the_caller() => _failure.Message.Must().Be("git refused the change");
      [XF] public void the_collection_holds_the_notes_again() => QuestionsOfTheVocabHeld().Must().SequenceEqual(["来る", "行く"]);
      [XF] public void no_reload_is_observed() => ReloadsObserved().Must().BeEmpty();
   }
}
