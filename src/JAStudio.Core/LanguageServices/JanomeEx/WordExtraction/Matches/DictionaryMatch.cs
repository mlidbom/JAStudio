using System.Collections.Immutable;
using System.Collections.Generic;
using System.Linq;
using JAStudio.Core.LanguageServices.JamdictEx;
using JAStudio.Core.LanguageServices.JanomeEx.WordExtraction.Matches.Requirements;
using JAStudio.Core.LanguageServices.JanomeEx.WordExtraction.Matches.StateTests.Head;

namespace JAStudio.Core.LanguageServices.JanomeEx.WordExtraction.Matches;

/// <summary>A match of a candidate word to an entry in the dictionary, when no vocab decides whether the word matches.</summary>
public sealed class DictionaryMatch : Match
{
   static readonly ImmutableArray<System.Func<MatchInspector, FailedMatchRequirement?>> RequirementsList =
   [
      new Forbids("dict_match_with_dictionary_form_stem",
                  it => it.StartLocationIsDictionaryVerbInflection).ApplyTo
   ];

   static readonly ImmutableArray<System.Func<MatchInspector, FailedMatchRequirement?>> CombinedRequirements = [.. MatchPrimaryValidityRequirements, .. RequirementsList];

   public DictEntry DictionaryEntry { get; }

   internal DictionaryMatch(CandidateWordVariant wordVariant, DictEntry dictionaryEntry) : base(wordVariant) => DictionaryEntry = dictionaryEntry;

   public override string Answer => DictionaryEntry.FormatAnswer();
   public override IReadOnlyList<string> Readings => DictionaryEntry.KanaFormsText();

   protected override bool IsPrimarilyValid() => NoneFail(CombinedRequirements, Inspector);

   protected override IReadOnlyList<FailedMatchRequirement> CreatePrimaryValidityFailures() =>
      [.. CombinedRequirements.Select(requirement => requirement(Inspector)).OfType<FailedMatchRequirement>()];
}
