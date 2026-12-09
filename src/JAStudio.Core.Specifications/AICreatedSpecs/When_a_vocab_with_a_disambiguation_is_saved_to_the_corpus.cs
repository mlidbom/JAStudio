using System.Text.Json;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Vocabulary;
using JAStudio.Core.Storage;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs;

/// <summary>A vocab whose question has a disambiguation, written as the corpus's JSON and read back, as JAStudio saves and loads the corpus.</summary>
public class When_a_vocab_with_a_disambiguation_is_saved_to_the_corpus : SpecificationStartingWithAnEmptyCollection, IAIGeneratedSpec
{
   readonly JsonElement _questionInTheJson;
   readonly INoteReference<VocabNote> _readBackReference;
   /// <remarks>review-naming: VocabReadBack was _readBack (Claude, 2026-12-09): ReadBack alone reads as a verb. It is the vocab as read back from the corpus.</remarks>
   VocabNote VocabReadBack => _readBackReference.Current;

   public When_a_vocab_with_a_disambiguation_is_saved_to_the_corpus()
   {
      var vocabReference = CreateVocab("入る", "to enter (after a masu stem)", "いる").Reference();
      vocabReference.Current.Edit(it => it.Question.SetDisambiguation("masu"));
      var serializer = GetService<NoteSerializer>();
      var json = serializer.Serialize(vocabReference.Current);
      _questionInTheJson = JsonDocument.Parse(json).RootElement.GetProperty("Question");
      _readBackReference = serializer.DeserializeVocab(json).Reference();
   }

   [XF] public void it_is_read_back_with_its_question() => VocabReadBack.Question.Text.Must().Be("入る");
   [XF] public void it_is_read_back_with_its_disambiguation() => VocabReadBack.Question.Disambiguation.Must().Be("masu");
   [XF] public void the_corpus_json_stores_the_question_text() => _questionInTheJson.GetProperty("Text").ToString().Must().Be("入る");
   [XF] public void the_corpus_json_stores_the_disambiguation() => _questionInTheJson.GetProperty("Disambiguation").ToString().Must().Be("masu");
}
