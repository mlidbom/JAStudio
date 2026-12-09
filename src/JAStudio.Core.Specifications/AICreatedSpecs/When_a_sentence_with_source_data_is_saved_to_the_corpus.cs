using System.Text.Json;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Storage;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs;

/// <summary>
/// A sentence with what its source gave it and an answer of the corpus's own, written as the corpus's JSON and read back, as JAStudio saves and loads<br/>
/// the corpus. The source's values are kept apart, in <c>SourceData</c>; the answer and question shown aren't stored, since they follow from the others.
/// </summary>
public class When_a_sentence_with_source_data_is_saved_to_the_corpus : SpecificationStartingWithAnEmptyCollection, IAIGeneratedSpec
{
   readonly JsonElement _json;
   readonly INoteReference<SentenceNote> _readBackReference;
   /// <remarks>review-naming: SentenceReadBack was _readBack (Claude, 2026-12-09): ReadBack alone reads as a verb. It is the sentence as read back from the corpus.</remarks>
   SentenceNote SentenceReadBack => _readBackReference.Current;

   public When_a_sentence_with_source_data_is_saved_to_the_corpus()
   {
      var sentenceReference = CreateTestSentence("川に行く", "go to the river").Reference();
      sentenceReference.Current.Edit(it =>
      {
         it.SourceData.SetAnswer("I go to the river");
         it.SourceData.SetComments("A comment from the source");
         it.SourceData.SetExternalId("anime_the_garden_of_words_000000346");
         it.SetComments("A comment of the corpus's own");
      });
      var serializer = GetService<NoteSerializer>();
      var json = serializer.Serialize(sentenceReference.Current);
      _json = JsonDocument.Parse(json).RootElement;
      _readBackReference = serializer.DeserializeSentence(json).Reference();
   }

   string SourceDataProperty(string name) => _json.GetProperty("SourceData").GetProperty(name).ToString();

   [XF] public void the_source_question_is_stored_in_the_source_data() => SourceDataProperty("Question").Must().Be("川に行く");
   [XF] public void the_source_answer_is_stored_in_the_source_data() => SourceDataProperty("Answer").Must().Be("I go to the river");
   [XF] public void the_source_comments_are_stored_in_the_source_data() => SourceDataProperty("Comments").Must().Be("A comment from the source");
   [XF] public void the_external_id_is_stored_in_the_source_data() => SourceDataProperty("ExternalId").Must().Be("anime_the_garden_of_words_000000346");
   [XF] public void the_corpus_answer_is_stored_on_the_sentence() => _json.GetProperty("CorpusAnswer").ToString().Must().Be("go to the river");
   [XF] public void the_corpus_comments_are_stored_on_the_sentence() => _json.GetProperty("Comments").ToString().Must().Be("A comment of the corpus's own");
   [XF] public void the_answer_shown_is_not_stored() => _json.Must().Satisfy(it => !it.TryGetProperty("ActiveAnswer", out _));
   [XF] public void the_question_shown_is_not_stored() => _json.Must().Satisfy(it => !it.TryGetProperty("ActiveQuestion", out _));

   [XF] public void it_is_read_back_showing_the_corpus_answer() => SentenceReadBack.GetAnswer().Must().Be("go to the river");
   [XF] public void it_is_read_back_with_the_source_answer() => SentenceReadBack.SourceData.Answer.Must().Be("I go to the river");
   [XF] public void it_is_read_back_showing_the_source_question() => SentenceReadBack.GetQuestion().Must().Be("川に行く");
   [XF] public void it_is_read_back_with_its_external_id() => SentenceReadBack.SourceData.ExternalId.Must().Be("anime_the_garden_of_words_000000346");
}
