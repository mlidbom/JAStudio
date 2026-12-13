using System.Linq;
using Compze.Must;
using Xunit;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.LanguageServices.ParsingCases;

/// <summary>
/// The everyday mode of the parsing cases: each case (<see cref="ParsingCaseFile"/>) parsed against the parsing cases' corpus<br/>
/// (<see cref="ParsingCasesFolder.Corpus"/>), which parses it as the corpus checkout (<see cref="CorpusFolder.OfTheSourceCheckout"/>) did when<br/>
/// the full mode last refreshed it (<see cref="In_the_full_mode"/>). A case fails when its parsing result differs from the expected one in any<br/>
/// way, and says how its words differ.
/// </summary>
public class Each_parsing_case(JAStudioWithTheParsingCasesCorpus jastudio) : IClassFixture<JAStudioWithTheParsingCasesCorpus>
{
   readonly JAStudioWithTheParsingCasesCorpus _jastudio = jastudio;

   public static TheoryData<string> CaseNames => [.. ParsingCasesFolder.AllCases().Select(it => it.Name)];

   [Theory, MemberData(nameof(CaseNames))]
   public void parses_against_the_parsing_cases_corpus_exactly_as_the_case_expects(string caseName)
   {
      var parsingCase = ParsingCasesFolder.CaseNamed(caseName);
      parsingCase.HowTheResultDiffersFromTheExpected(_jastudio.Parse(parsingCase), _jastudio.Collection).Must().BeEmpty();
   }

   [Theory, MemberData(nameof(CaseNames))]
   public void its_file_holds_exactly_what_JAStudio_writes_of_it(string caseName)
   {
      var parsingCase = ParsingCasesFolder.CaseNamed(caseName);
      parsingCase.TheTextOfItsFile.Must().Be(parsingCase.TheTextJAStudioWritesOfIt);
   }
}
