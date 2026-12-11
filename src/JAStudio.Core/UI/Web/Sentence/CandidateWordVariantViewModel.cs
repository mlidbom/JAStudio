using System.Collections.Generic;
using System.Linq;
using JAStudio.Core.Configuration;
using JAStudio.Core.LanguageServices.JanomeEx.WordExtraction;
using JAStudio.Core.Note.Collection;

namespace JAStudio.Core.UI.Web.Sentence;

public class CandidateWordVariantViewModel
{
   public CandidateWordVariant CandidateWord { get; }
   public bool IsDisplayWord { get; }

   /// <summary>The variant's matches, those whose <see cref="MatchViewModel.Match"/> the analysis displays first.</summary>
   public IReadOnlyList<MatchViewModel> Matches { get; }

   public CandidateWordVariantViewModel(CandidateWordVariant variant, Settings settings, VocabCollection vocab, BreakdownMode mode)
   {
      CandidateWord = variant;
      IsDisplayWord = variant.Word.Analysis.DisplayWordVariants.Contains(variant);
      Matches = variant.Matches.Select(match => new MatchViewModel(this, match, settings, vocab, mode))
                       .OrderBy(it => it.Match.IsDisplayed ? 0 : 1)
                       .ToList();
   }

   public override string ToString()
   {
      var flags = new List<string> { CandidateWord.Form };
      if(IsDisplayWord) flags.Add("display_word");
      return string.Join(" ", flags);
   }
}
