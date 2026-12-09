using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Vocabulary;
using JAStudio.Core.Note.Vocabulary.Matching;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Grouping;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Rules;
using JAStudio.Core.Storage;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs;

/// <summary>
/// A vocab with matching rules in its match-condition, a require/forbid rule outside it, a matching flag and a register, written as the corpus's<br/>
/// JSON and read back, as JAStudio saves and loads the corpus. They're stored as the vocab's own data, not as tags.
/// </summary>
public class When_a_vocab_with_matching_configuration_and_a_register_is_saved_to_the_corpus : SpecificationStartingWithAnEmptyCollection, IAIGeneratedSpec
{
   readonly INoteReference<VocabNote> _vocabReference;
   VocabNote Vocab => _vocabReference.Current;
   readonly JsonElement _json;
   readonly INoteReference<VocabNote> _readBackReference;
   /// <remarks>review-naming: VocabReadBack was _readBack (Claude, 2026-12-09): ReadBack alone reads as a verb. It is the vocab as read back from the corpus.</remarks>
   VocabNote VocabReadBack => _readBackReference.Current;

   public When_a_vocab_with_matching_configuration_and_a_register_is_saved_to_the_corpus()
   {
      _vocabReference = CreateVocab("あれる", "get-_/is-_", "あれる").Reference();
      Vocab.Edit(it =>
      {
         it.MatchingConfiguration.SetMatchCondition(ConditionGroup.AllOf(MatchingRules.Irrealis.WhenRequired, MatchingRules.GodanPotential.WhenForbidden));
         it.MatchingConfiguration.RequiresForbids.DictionaryFormStart.Choose(RequireForbidChoice.Forbidden);
         it.MatchingConfiguration.Flags.IsInflectingWord.SetTo(true);
         it.Register.Humble.SetTo(true);
      });
      var serializer = GetService<NoteSerializer>();
      var json = serializer.Serialize(Vocab);
      _json = JsonElement.Parse(json);
      _readBackReference = serializer.DeserializeVocab(json).Reference();
   }

   /// <remarks>
   /// review-naming: MatchingInTheJson was Matching (Claude, 2026-12-09): it's the vocab's matching as the corpus's JSON stores it, and the JSON<br/>
   /// key "Matching" beside a property of that sname read to CA1507 as a nameof.
   /// </remarks>
   JsonElement MatchingInTheJson => _json.GetProperty("Matching");

   [XF] public void the_corpus_json_stores_the_match_condition_as_an_all_of_the_rules_conditions() =>
      JsonNode.DeepEquals(JsonNode.Parse(MatchingInTheJson.GetProperty("Condition").GetRawText()),
                          JsonNode.Parse("""
                                         {"allOf": [
                                            {"precedingToken": {"fact": "irrealis"}},
                                            {"not": {"firstToken": {"anyOf": [{"fact": "godanPotentialStem"}, {"fact": "godanPotentialInflection"}]}}}
                                         ]}
                                         """))
              .Must().BeTrue();

   [XF] public void the_corpus_json_stores_only_the_require_forbid_rules_outside_the_match_condition_that_are_set() =>
      MatchingInTheJson.GetProperty("RequiredOrForbidden").EnumerateObject().Select(it => $"{it.Name}: {it.Value}").Must().SequenceEqual(["dictionaryFormStart: forbidden"]);

   [XF] public void the_corpus_json_stores_the_names_of_the_matching_flags_that_are_set() => MatchingInTheJson.GetProperty("Flags").EnumerateArray().Select(it => it.ToString()).Must().SequenceEqual(["isInflectingWord"]);
   [XF] public void the_corpus_json_stores_no_rules_in_the_format_from_before_match_conditions() => MatchingInTheJson.Must().Satisfy(it => !it.TryGetProperty("Rules", out _));
   [XF] public void the_corpus_json_stores_the_names_of_the_registers() => _json.GetProperty("Register").EnumerateArray().Select(it => it.ToString()).Must().SequenceEqual(["humble"]);
   [XF] public void the_corpus_json_stores_no_tags() =>
      //todo:compze: since Compze.Must 0.8.0-alpha, BeEmpty takes an IAssertionContext<IEnumerable<T>>, which a struct enumerable such as
      //   JsonElement.ArrayEnumerator can't be: once Compze.Must's BeEmpty accepts it again, drop the ToList.
      _json.GetProperty("Tags").EnumerateArray().ToList().Must().BeEmpty();

   [XF] public void it_is_read_back_with_the_same_match_condition() => VocabReadBack.MatchingConfiguration.MatchCondition.Must().Be(Vocab.MatchingConfiguration.MatchCondition);
   [XF] public void it_is_read_back_forbidding_dictionary_form_start() => VocabReadBack.MatchingConfiguration.RequiresForbids.DictionaryFormStart.Choice.Must().Be(RequireForbidChoice.Forbidden);
   [XF] public void it_is_read_back_with_the_matching_flag_set() => VocabReadBack.MatchingConfiguration.Flags.IsInflectingWord.IsSet().Must().BeTrue();
   [XF] public void it_is_read_back_with_the_other_matching_flags_unset() => VocabReadBack.MatchingConfiguration.Flags.IsPoisonWord.IsSet().Must().BeFalse();
   [XF] public void it_is_read_back_in_the_register() => VocabReadBack.Register.Humble.IsSet().Must().BeTrue();
   [XF] public void it_is_read_back_in_no_other_register() => VocabReadBack.Register.Polite.IsSet().Must().BeFalse();
}
