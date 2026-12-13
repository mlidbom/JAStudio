using System.Linq;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Reservoir.Analysis;
using JAStudio.Core.Reservoir.Analysis.Numbering;
using JAStudio.Core.Specifications.LanguageServices.ParsingCases;
using Xunit;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs.Reservoir;

/// <summary>
/// A sentence's analysis kept as the reservoir keeps it (<see cref="ReservoirSentenceAnalysis"/>): the parsing case of 頑張れたというか, with the vocab<br/>
/// of the parsing cases' corpus, whose configuration rejects 頑張る and 頑張れ. The sentence breakdown displays 頑張 all the same, matched to no vocab,<br/>
/// as nothing valid covers its word.
/// </summary>
public class When_a_reservoir_sentence_is_analyzed(JAStudioWithTheParsingCasesCorpus jastudio) : IAIGeneratedSpec, IClassFixture<JAStudioWithTheParsingCasesCorpus>
{
   const string TheParsingCase = "incorrect exclusions - 頑張れたというか - incorrect matches";

   readonly ReservoirSentenceAnalysis _analysis = ReservoirSentenceAnalysis.Of(jastudio.AnalysisOf(ParsingCasesFolder.CaseNamed(TheParsingCase)), new ReservoirAnalysisNumbers([], []));

   ReservoirWord The頑張MatchedToNoVocab => _analysis.Words.Single(it => it is { StartIndex: 0, Form: "頑張", Kind: ReservoirWordKind.Missing });

   [XF] public void a_word_the_breakdown_displays_though_its_match_is_not_valid_is_kept_as_displayed() => The頑張MatchedToNoVocab.IsDisplayed.Must().BeTrue();

   [XF] public void a_word_the_breakdown_displays_though_its_match_is_not_valid_is_kept_as_not_valid() => The頑張MatchedToNoVocab.IsValid.Must().BeFalse();

   [XF] public void the_sentences_valid_matches_are_kept_as_valid() => _analysis.Words.Must().Satisfy(words => words.Any(it => it is { Kind: ReservoirWordKind.Vocab, IsValid: true }));
}
