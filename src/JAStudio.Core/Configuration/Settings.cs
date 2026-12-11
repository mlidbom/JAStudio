using JAStudio.Core.LanguageServices.JanomeEx.WordExtraction;
using JAStudio.Core.UI.Web.Sentence;

namespace JAStudio.Core.Configuration;

/// <summary>The settings of <see cref="JapaneseConfig"/> that the notes and their pages read, as configured now.</summary>
public class Settings
{
   readonly JapaneseConfig _config;

   internal Settings(JapaneseConfig config) => _config = config;

   public bool HideAllCompounds() => _config.HideAllCompounds.Value;

   /// <summary>
   /// The mode a sentence's page in the workspace shows its breakdown in, as configured now: edit mode while it's on, else for reading. The sentence<br/>
   /// card in Anki's reviewer has no edit mode: it always shows its breakdown for reading.
   /// </summary>
   public BreakdownMode SentencePageBreakdownMode() => _config.ShowSentenceBreakdownInEditMode.Value ? BreakdownMode.Edit : BreakdownMode.Reading;

   public bool LogWhenFlushingNotes() => _config.LogWhenFlushingNotes.Value;

   public bool ShowCompoundPartsInSentenceBreakdown() => _config.ShowCompoundPartsInSentenceBreakdown.Value;

   public bool ShowKanjiInSentenceBreakdown() => _config.ShowKanjiInSentenceBreakdown.Value;

   public bool ShowKanjiMnemonicsInSentenceBreakdown() => _config.ShowKanjiMnemonicsInSentenceBreakdown.Value;

   /// <summary>The options that change how a sentence parses for its sentence breakdown, as configured now.</summary>
   public BreakdownParsingOptions BreakdownParsingOptions() =>
      new(_config.HideAllCompounds.Value,
          _config.HideCompositionallyTransparentCompounds.Value,
          _config.AutomaticallyYieldLastTokenInSuruVerbCompoundsToOverlappingCompound.Value,
          _config.AutomaticallyYieldLastTokenInPassiveVerbCompoundsToOverlappingCompound.Value,
          _config.AutomaticallyYieldLastTokenInCausativeVerbCompoundsToOverlappingCompound.Value);
}
