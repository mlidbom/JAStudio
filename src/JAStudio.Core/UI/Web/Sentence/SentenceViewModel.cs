using System.Collections.Generic;
using JAStudio.Core.Configuration;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.Sentences;

namespace JAStudio.Core.UI.Web.Sentence;

/// <summary>
/// A sentence's breakdown: the matches it displays in the <see cref="BreakdownMode"/> given, as the sentence card in Anki's reviewer and a<br/>
/// sentence's page in the workspace both show it.
/// </summary>
/// <remarks>
/// refactor: the namespace <c>JAStudio.Core.UI.Web.Sentence</c> says its view models are the web card's, but a sentence's page in the workspace, in<br/>
///   Avalonia, is built from them too. A truer name, such as <c>JAStudio.Core.UI.Sentences</c>, for the breakdown's view models both use.
/// </remarks>
public class SentenceViewModel
{
   public SentenceNote Sentence { get; }
   public TextAnalysisViewModel Analysis { get; }
   public IReadOnlyList<MatchViewModel> DisplayedMatches { get; }

   public SentenceViewModel(SentenceNote sentence, Settings settings, VocabCollection vocab, BreakdownMode mode)
   {
      Sentence = sentence;
      Analysis = new TextAnalysisViewModel(sentence.CreateBreakdownAnalysis(settings.BreakdownParsingOptions()), settings, vocab, mode);
      DisplayedMatches = Analysis.DisplayedMatches;
   }
}
