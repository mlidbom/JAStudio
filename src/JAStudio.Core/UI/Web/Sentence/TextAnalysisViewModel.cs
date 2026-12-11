using System.Collections.Generic;
using System.Linq;
using JAStudio.Core.Configuration;
using JAStudio.Core.LanguageServices.JanomeEx.WordExtraction;
using JAStudio.Core.Note.Collection;

namespace JAStudio.Core.UI.Web.Sentence;

public class TextAnalysisViewModel
{
   public TextAnalysis Analysis { get; }
   public IReadOnlyList<CandidateWordVariantViewModel> CandidateWords { get; }

   /// <summary>The matches the breakdown displays (<see cref="MatchViewModel.IsDisplayed"/>): every match in edit mode, and for reading, the words a person reads the sentence by.</summary>
   public IReadOnlyList<MatchViewModel> DisplayedMatches { get; }

   public TextAnalysisViewModel(TextAnalysis textAnalysis, Settings settings, VocabCollection vocab, BreakdownMode mode)
   {
      Analysis = textAnalysis;
      CandidateWords = textAnalysis.IndexingWordVariants
                                   .Select(v => new CandidateWordVariantViewModel(v, settings, vocab, mode))
                                   .ToList();

      var matches = CandidateWords.SelectMany(variantVm => variantVm.Matches).ToList();
      DisplayedMatches = matches.Where(match => match.IsDisplayed).ToList();
   }
}
