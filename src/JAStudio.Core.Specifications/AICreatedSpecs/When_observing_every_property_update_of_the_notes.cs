using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using Compze.Must;
using Compze.Tessaging.TessageBus;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.KanjiTevents;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Note.Sentences.Tevents;
using JAStudio.Core.Note.Tagging;
using JAStudio.Core.Note.Tevents;
using JAStudio.Core.Note.Vocabulary;
using JAStudio.Core.Note.Vocabulary.Tevents;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs;

/// <summary>
/// An observer of <see cref="INoteTevent.PropertyUpdated"/> follows every property update of every note: a note class's own, such as<br/>
/// <see cref="IVocabTevent.PropertyUpdated.Mnemonic"/>, a part's, such as <see cref="IKanjiTevent.Readings.PropertyUpdated.On"/>, the tags every note<br/>
/// has, and a domain tevent that is also a property update, such as <see cref="IVocabTevent.Question.Renamed"/>. A tevent that updates no property,<br/>
/// such as a note's deletion, doesn't reach it.
/// </summary>
public class When_observing_every_property_update_of_the_notes : SpecificationStartingWithAnEmptyCollection, IAIGeneratedSpec
{
   /// <summary>What an observer of every property update of a note observes as <paramref name="change"/> runs, once all of it has been observed.</summary>
   protected IReadOnlyList<INoteTevent.PropertyUpdated> ThePropertyUpdatesObservedAs(Action change)
   {
      ConcurrentQueue<INoteTevent.PropertyUpdated> observed = new();
      using(GetService<IDynamicTeventObservers>().ObserveTevents(observe => observe.ForTevent<INoteTevent.PropertyUpdated>(observed.Enqueue)))
      {
         change();
         WaitUntilEveryTeventPublishedHasBeenObserved();
      }

      return [.. observed];
   }

   public class given_a_vocab_in_the_collection : When_observing_every_property_update_of_the_notes
   {
      readonly VocabNote _vocab;

      public given_a_vocab_in_the_collection() => _vocab = CreateVocab("走る", "to run", "はしる");

      public class when_its_mnemonic_is_changed : given_a_vocab_in_the_collection
      {
         readonly IReadOnlyList<INoteTevent.PropertyUpdated> _observed;

         public when_its_mnemonic_is_changed() => _observed = ThePropertyUpdatesObservedAs(() => _vocab.Edit(it => it.SetMnemonic("legs")));

         [XF] public void the_mnemonic_updated_is_observed() => _observed.Must().Satisfy(it => it is [IVocabTevent.PropertyUpdated.Mnemonic { Mnemonic: "legs" }]);
      }

      public class when_its_source_mnemonic_is_changed : given_a_vocab_in_the_collection
      {
         readonly IReadOnlyList<INoteTevent.PropertyUpdated> _observed;

         public when_its_source_mnemonic_is_changed() => _observed = ThePropertyUpdatesObservedAs(() => _vocab.Edit(it => it.SourceData.SetMnemonic("legs")));

         [XF] public void the_source_mnemonic_updated_is_observed() =>
            _observed.Must().Satisfy(it => it is [IVocabTevent.SourceData.PropertyUpdated.Mnemonic { Mnemonic: "legs" }]);
      }

      public class when_a_form_is_added : given_a_vocab_in_the_collection
      {
         readonly IReadOnlyList<INoteTevent.PropertyUpdated> _observed;

         public when_a_form_is_added() => _observed = ThePropertyUpdatesObservedAs(() => _vocab.Edit(it => it.Forms.Add("奔る")));

         [XF] public void the_form_added_is_observed() => _observed.Must().Satisfy(it => it is [IVocabTevent.Forms.PropertyUpdated.EnteredForms.Added { Form: "奔る" }]);
      }

      public class when_it_is_renamed : given_a_vocab_in_the_collection
      {
         readonly IReadOnlyList<INoteTevent.PropertyUpdated> _observed;

         public when_it_is_renamed() => _observed = ThePropertyUpdatesObservedAs(() => _vocab.Edit(it => it.Question.SetText("奔る")));

         [XF] public void the_rename_is_observed() => _observed.Must().Satisfy(it => it is [IVocabTevent.Question.Renamed { Text: "奔る" }]);
      }

      public class when_a_tag_is_set : given_a_vocab_in_the_collection
      {
         readonly IReadOnlyList<INoteTevent.PropertyUpdated> _observed;

         public when_a_tag_is_set() => _observed = ThePropertyUpdatesObservedAs(() => _vocab.Edit(it => it.Tags.Set(Tags.Source.Jastudio)));

         [XF] public void the_tags_updated_are_observed() =>
            _observed.Must().Satisfy(it => it is [INoteTevent.PropertyUpdated.Tags tags] && tags.Tags.Contains(Tags.Source.Jastudio));
      }

      public class when_it_is_deleted : given_a_vocab_in_the_collection
      {
         readonly IReadOnlyList<INoteTevent.PropertyUpdated> _observed;

         public when_it_is_deleted() => _observed = ThePropertyUpdatesObservedAs(() => GetService<JPCollection>().Delete(_vocab, ItsStudyNote.IsDeleted));

         [XF] public void nothing_is_observed() => _observed.Must().BeEmpty();
      }
   }

   public class given_a_kanji_in_the_collection : When_observing_every_property_update_of_the_notes
   {
      readonly KanjiNote _kanji;

      public given_a_kanji_in_the_collection() => _kanji = CreateKanji("走", "run", "ソウ", "はし.る");

      public class when_its_answer_is_changed : given_a_kanji_in_the_collection
      {
         readonly IReadOnlyList<INoteTevent.PropertyUpdated> _observed;

         public when_its_answer_is_changed() => _observed = ThePropertyUpdatesObservedAs(() => _kanji.Edit(it => it.SetCorpusAnswer("dash")));

         [XF] public void the_answer_updated_is_observed() => _observed.Must().Satisfy(it => it is [IKanjiTevent.PropertyUpdated.CorpusAnswer { CorpusAnswer: "dash" }]);
      }

      public class when_an_on_reading_is_added : given_a_kanji_in_the_collection
      {
         readonly IReadOnlyList<INoteTevent.PropertyUpdated> _observed;

         public when_an_on_reading_is_added() => _observed = ThePropertyUpdatesObservedAs(() => _kanji.Edit(it => it.Readings.On.Add("シュ")));

         [XF] public void the_on_readings_updated_are_observed() =>
            _observed.Must().Satisfy(it => it is [IKanjiTevent.Readings.PropertyUpdated.On { On: [_, { Kana: "しゅ" }] }]);
      }
   }

   public class given_a_sentence_in_the_collection : When_observing_every_property_update_of_the_notes
   {
      readonly SentenceNote _sentence;

      public given_a_sentence_in_the_collection() => _sentence = CreateSentence("家に帰る");

      public class when_its_answer_is_changed : given_a_sentence_in_the_collection
      {
         readonly IReadOnlyList<INoteTevent.PropertyUpdated> _observed;

         public when_its_answer_is_changed() => _observed = ThePropertyUpdatesObservedAs(() => _sentence.Edit(it => it.SetCorpusAnswer("I go home.")));

         [XF] public void the_answer_updated_is_observed() =>
            _observed.Must().Satisfy(it => it is [ISentenceTevent.PropertyUpdated.CorpusAnswer { CorpusAnswer: "I go home." }]);
      }

      public class when_a_word_is_highlighted : given_a_sentence_in_the_collection
      {
         readonly IReadOnlyList<INoteTevent.PropertyUpdated> _observed;

         public when_a_word_is_highlighted() => _observed = ThePropertyUpdatesObservedAs(() => _sentence.Edit(it => it.Configuration.AddHighlightedWord("家")));

         [XF] public void the_highlighted_words_updated_are_observed_first() =>
            _observed.Must().Satisfy(it => it is [ISentenceTevent.Configuration.PropertyUpdated.HighlightedWords { HighlightedWords: ["家"] }, ..]);
      }
   }
}
