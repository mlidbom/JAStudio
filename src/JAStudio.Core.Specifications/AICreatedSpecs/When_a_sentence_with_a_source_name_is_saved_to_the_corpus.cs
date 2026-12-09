using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Storage;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs;

/// <summary>A sentence whose source name is set, written as the corpus's JSON and read back, as JAStudio saves and loads the corpus.</summary>
public class When_a_sentence_with_a_source_name_is_saved_to_the_corpus : SpecificationStartingWithAnEmptyCollection, IAIGeneratedSpec
{
   readonly INoteReference<SentenceNote> _readBackReference;
   /// <remarks>review-naming: SentenceReadBack was _readBack (Claude, 2026-12-09): ReadBack alone reads as a verb. It is the sentence as read back from the corpus.</remarks>
   SentenceNote SentenceReadBack => _readBackReference.Current;

   public When_a_sentence_with_a_source_name_is_saved_to_the_corpus()
   {
      var sentence = CreateTestSentence("ありがとう", "Thank you");
      sentence.Edit(it => it.SetSourceName("Shirokuma Cafe"));
      var serializer = GetService<NoteSerializer>();
      _readBackReference = serializer.DeserializeSentence(serializer.Serialize(sentence)).Reference();
   }

   [XF] public void it_is_read_back_with_its_source_name() => SentenceReadBack.SourceName.Must().Be("Shirokuma Cafe");
}
