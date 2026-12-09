using System.Linq;
using System.Text.Json;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Vocabulary;
using JAStudio.Core.Storage;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs;

/// <summary>
/// A vocab's <see cref="VocabNoteUsuallyWrittenInKana.Decision"/>, written as the corpus's JSON and read back, as JAStudio saves and loads the corpus:<br/>
/// <c>UsuallyWrittenInKana</c> is true, false, or null while it's undecided. It isn't stored as a tag.
/// </summary>
public class When_whether_a_vocab_is_usually_written_in_kana_is_saved_to_the_corpus : SpecificationStartingWithAnEmptyCollection, IAIGeneratedSpec
{
   readonly JsonElement _json;
   readonly INoteReference<VocabNote> _readBackReference;
   /// <remarks>review-naming: VocabReadBack was _readBack (Claude, 2026-12-09): ReadBack alone reads as a verb. It is the vocab as read back from the corpus.</remarks>
   VocabNote VocabReadBack => _readBackReference.Current;

   protected When_whether_a_vocab_is_usually_written_in_kana_is_saved_to_the_corpus(UsuallyWrittenInKanaDecision decision)
   {
      var vocabReference = CreateVocab("毎月", "every month", "まいつき").Reference();
      vocabReference.Current.Edit(it => it.UsuallyWrittenInKana.Decide(decision));
      var serializer = GetService<NoteSerializer>();
      var json = serializer.Serialize(vocabReference.Current);
      _json = JsonDocument.Parse(json).RootElement;
      _readBackReference = serializer.DeserializeVocab(json).Reference();
   }

   JsonValueKind Stored => _json.GetProperty("UsuallyWrittenInKana").ValueKind;
   UsuallyWrittenInKanaDecision ReadBack => VocabReadBack.UsuallyWrittenInKana.Decision;

   public class while_it_is_undecided() : When_whether_a_vocab_is_usually_written_in_kana_is_saved_to_the_corpus(UsuallyWrittenInKanaDecision.Undecided)
   {
      [XF] public void the_corpus_json_stores_null() => Stored.Must().Be(JsonValueKind.Null);
      [XF] public void it_is_read_back_undecided() => ReadBack.Must().Be(UsuallyWrittenInKanaDecision.Undecided);
   }

   public class decided_as_yes() : When_whether_a_vocab_is_usually_written_in_kana_is_saved_to_the_corpus(UsuallyWrittenInKanaDecision.Yes)
   {
      [XF] public void the_corpus_json_stores_true() => Stored.Must().Be(JsonValueKind.True);
      [XF] public void it_is_read_back_as_yes() => ReadBack.Must().Be(UsuallyWrittenInKanaDecision.Yes);
      [XF] public void the_corpus_json_stores_no_tags() =>
         //todo:compze: since Compze.Must 0.8.0-alpha, BeEmpty takes an IAssertionContext<IEnumerable<T>>, which a struct enumerable such as
         //   JsonElement.ArrayEnumerator can't be: once Compze.Must's BeEmpty accepts it again, drop the ToList.
         _json.GetProperty("Tags").EnumerateArray().ToList().Must().BeEmpty();
   }

   public class decided_as_no() : When_whether_a_vocab_is_usually_written_in_kana_is_saved_to_the_corpus(UsuallyWrittenInKanaDecision.No)
   {
      [XF] public void the_corpus_json_stores_false() => Stored.Must().Be(JsonValueKind.False);
      [XF] public void it_is_read_back_as_no() => ReadBack.Must().Be(UsuallyWrittenInKanaDecision.No);
   }
}
