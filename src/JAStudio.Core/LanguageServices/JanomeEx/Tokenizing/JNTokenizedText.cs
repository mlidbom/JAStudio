using System.Collections.Generic;
using JAStudio.Core.LanguageServices.JamdictEx;
using JAStudio.Core.Note.Collection;

namespace JAStudio.Core.LanguageServices.JanomeEx.Tokenizing;

public class JNTokenizedText
{
   public string Text { get; }
   public IReadOnlyList<JNToken> Tokens { get; }
   public object RawTokens { get; } // Python-specific Janome tokens, kept as object for compatibility

   public JNTokenizedText(string text, IReadOnlyList<JNToken> tokens, object? rawTokens = null)
   {
      Text = text;
      Tokens = tokens;
      RawTokens = rawTokens ?? new object(); // Placeholder - not used in C# but maintained for API compatibility
   }

   public IReadOnlyList<IAnalysisToken> PreProcess(VocabCollection vocab, DictLookup dictLookup) =>
      new PreProcessingStage.PreProcessingStage(vocab, dictLookup).PreProcess(Tokens);
}
