using System;
using System.Collections.Generic;
using Compze.SystemCE.ReactiveCE;
using Compze.Tessaging.TessageBus;

namespace JAStudio.Core.Configuration;

public class JapaneseConfig
{
   readonly ConfigurationStore _store;
   readonly IIndependentTeventPublisher _tevents;

   // Configuration value properties
   public ConfigurationValue<double> BoostFailedCardAllowedTimeByFactor { get; }

   public ConfigurationValue<double> AutoadvanceVocabStartingSeconds { get; }
   public ConfigurationValue<double> AutoadvanceVocabHiraganaSeconds { get; }
   public ConfigurationValue<double> AutoadvanceVocabKatakanaSeconds { get; }
   public ConfigurationValue<double> AutoadvanceVocabKanjiSeconds { get; }

   public ConfigurationValue<double> AutoadvanceSentenceStartingSeconds { get; }
   public ConfigurationValue<double> AutoadvanceSentenceHiraganaSeconds { get; }
   public ConfigurationValue<double> AutoadvanceSentenceKatakanaSeconds { get; }
   public ConfigurationValue<double> AutoadvanceSentenceKanjiSeconds { get; }

   public ConfigurationValue<double> MinimumTimeViewingQuestion { get; }
   public ConfigurationValue<double> MinimumTimeViewingAnswer { get; }

   public ConfigurationValue<long> TimeboxVocabRead { get; }
   public ConfigurationValue<long> TimeboxVocabListen { get; }
   public ConfigurationValue<long> TimeboxSentenceRead { get; }
   public ConfigurationValue<long> TimeboxSentenceListen { get; }
   public ConfigurationValue<long> TimeboxKanjiRead { get; }
   public ConfigurationValue<long> DecreaseFailedCardIntervalsInterval { get; }

   // Misc toggles
   public ConfigurationValue<bool> BoostFailedCardAllowedTime { get; }
   public ConfigurationValue<bool> YomitanIntegrationCopyAnswerToClipboard { get; }
   public ConfigurationValue<bool> DecreaseFailedCardIntervals { get; }
   public ConfigurationValue<bool> PreventDoubleClicks { get; }

   // Sentence view toggles
   public ConfigurationValue<bool> ShowCompoundPartsInSentenceBreakdown { get; }
   public ConfigurationValue<bool> ShowKanjiInSentenceBreakdown { get; }
   public ConfigurationValue<bool> ShowKanjiMnemonicsInSentenceBreakdown { get; }

   /// <summary>
   /// Whether a sentence's page in the workspace shows its breakdown in edit mode (<see cref="UI.Web.Sentence.BreakdownMode.Edit"/>). The sentence card<br/>
   /// in Anki's reviewer has no edit mode: it always shows its breakdown for reading.
   /// </summary>
   public ConfigurationValue<bool> ShowSentenceBreakdownInEditMode { get; }

   public ConfigurationValue<bool> AutomaticallyYieldLastTokenInSuruVerbCompoundsToOverlappingCompound { get; }
   public ConfigurationValue<bool> AutomaticallyYieldLastTokenInPassiveVerbCompoundsToOverlappingCompound { get; }
   public ConfigurationValue<bool> AutomaticallyYieldLastTokenInCausativeVerbCompoundsToOverlappingCompound { get; }
   public ConfigurationValue<bool> HideCompositionallyTransparentCompounds { get; }
   public ConfigurationValue<bool> HideAllCompounds { get; }

   /// <summary>
   /// The toggles of how sentences' breakdowns are shown, which a sentence's View menu lists and the breakdown's title shows those on of. The sentence<br/>
   /// card in Anki's reviewer honors all but <see cref="ShowSentenceBreakdownInEditMode"/>: only a sentence's page in the workspace has edit mode.
   /// </summary>
   public IReadOnlyList<ConfigurationValue<bool>> SentenceViewToggles { get; }

   /// <summary>
   /// Whether a sentence's page in the workspace shows the breakdown its parsing case expects beside the one the sentence displays, when the two<br/>
   /// differ in any way. Not one of the <see cref="SentenceViewToggles"/>: the cards have no such view.
   /// </summary>
   public ConfigurationValue<bool> ShowWhatAParsingCaseExpectsBesideTheBreakdown { get; }

   // Performance toggles
   public ConfigurationValue<bool> PreCacheCardStudyingStatus { get; }
   public ConfigurationValue<bool> LoadStudioInForeground { get; }
   public ConfigurationValue<long> ReanalysisThreads { get; }

   /// <summary>The name <see cref="ReanalysisThreads"/> is stored under in the configuration, as <see cref="ConfigurationValue{T}.Name"/> gives it.</summary>
   public const string ReanalysisThreadsName = "reanalysis_threads";

   // Developer only toggles
   public ConfigurationValue<bool> TrackInstancesInMemory { get; }
   public ConfigurationValue<bool> EnableTraceMalloc { get; }
   public ConfigurationValue<bool> LogWhenFlushingNotes { get; }

   internal Dictionary<string, string> ReadingsMappingsDict { get; private set; }

   static class To
   {
      public static readonly Func<object, long> Long = it => (long)it;
      public static readonly Func<object, double> Double = it => (double)it;
      public static readonly Func<object, bool> Bool = it => (bool)it;
   }

   internal JapaneseConfig(ConfigurationStore store, IIndependentTeventPublisher tevents)
   {
      _store = store;
      _tevents = tevents;
      var configDict = _store.GetConfigDict();

      BoostFailedCardAllowedTimeByFactor = Add(New("boost_failed_card_allowed_time_by_factor", "Boost Failed Card Allowed Time Factor", 1.5f, To.Double));

      AutoadvanceVocabStartingSeconds = Add(New("autoadvance_vocab_starting_seconds", "Starting Seconds", 3.0f, To.Double));
      AutoadvanceVocabHiraganaSeconds = Add(New("autoadvance_vocab_hiragana_seconds", "Hiragana Seconds", 0.7f, To.Double));
      AutoadvanceVocabKatakanaSeconds = Add(New("autoadvance_vocab_katakana_seconds", "Katakana Seconds", 0.7f, To.Double));
      AutoadvanceVocabKanjiSeconds = Add(New("autoadvance_vocab_kanji_seconds", "Kanji Seconds", 1.5f, To.Double));

      AutoadvanceSentenceStartingSeconds = Add(New("autoadvance_sentence_starting_seconds", "Starting Seconds", 3.0f, To.Double));
      AutoadvanceSentenceHiraganaSeconds = Add(New("autoadvance_sentence_hiragana_seconds", "Hiragana Seconds", 0.7f, To.Double));
      AutoadvanceSentenceKatakanaSeconds = Add(New("autoadvance_sentence_katakana_seconds", "Katakana Seconds", 0.7f, To.Double));
      AutoadvanceSentenceKanjiSeconds = Add(New("autoadvance_sentence_kanji_seconds", "Kanji Seconds", 1.5f, To.Double));

      MinimumTimeViewingQuestion = Add(New("minimum_time_viewing_question", "Minimum time viewing question", 0.5f, To.Double));
      MinimumTimeViewingAnswer = Add(New("minimum_time_viewing_answer", "Minimum time viewing answer", 0.5f, To.Double));

      TimeboxVocabRead = Add(New("time_box_length_vocab_read", "Vocab Read", 15, To.Long));
      TimeboxVocabListen = Add(New("time_box_length_vocab_listen", "Vocab Listen", 15, To.Long));
      TimeboxSentenceRead = Add(New("time_box_length_sentence_read", "Sentence Read", 15, To.Long));
      TimeboxSentenceListen = Add(New("time_box_length_sentence_listen", "Sentence Listen", 15, To.Long));
      TimeboxKanjiRead = Add(New("time_box_length_kanji", "Kanji", 15, To.Long));
      DecreaseFailedCardIntervalsInterval = Add(New("decrease_failed_card_intervals_interval", "Failed card again seconds for next again", 60, To.Long));

      // misc toggles
      BoostFailedCardAllowedTime = Add(New("boost_failed_card_allowed_time", "Boost failed card allowed time", true, To.Bool));
      YomitanIntegrationCopyAnswerToClipboard = Add(New("yomitan_integration_copy_answer_to_clipboard", "Yomitan integration: Copy reviewer answer to clipboard", false, To.Bool));
      DecreaseFailedCardIntervals = Add(New("decrease_failed_card_intervals", "Decrease failed card intervals", false, To.Bool));
      PreventDoubleClicks = Add(New("prevent_double_clicks", "Prevent double clicks", true, To.Bool));

      // sentence_view_toggles
      ShowCompoundPartsInSentenceBreakdown = Add(New("show_compound_parts_in_sentence_breakdown", "Show compound parts in sentence breakdown", true, To.Bool));
      ShowKanjiInSentenceBreakdown = Add(New("show_kanji_in_sentence_breakdown", "Show kanji in sentence breakdown", true, To.Bool));
      ShowKanjiMnemonicsInSentenceBreakdown = Add(New("show_kanji_mnemonics_in_sentence_breakdown", "Show kanji mnemonics in sentence breakdown", true, To.Bool));
      ShowSentenceBreakdownInEditMode = Add(New("show_sentence_breakdown_in_edit_mode", "Show sentence breakdown in edit mode (the workspace's sentence page only)", false, To.Bool));
      AutomaticallyYieldLastTokenInSuruVerbCompoundsToOverlappingCompound = Add(New("automatically_yield_last_token_in_suru_verb_compounds_to_overlapping_compound", "Automatically yield last token in suru verb compounds to overlapping compounds (Ctrl+Shift+Alt+s)", true, To.Bool));
      AutomaticallyYieldLastTokenInPassiveVerbCompoundsToOverlappingCompound = Add(New("automatically_yield_last_token_in_passive_verb_compounds_to_overlapping_compound", "Automatically yield last token in passive verb compounds to overlapping compounds (Ctrl+Shift+Alt+h)", true, To.Bool));
      AutomaticallyYieldLastTokenInCausativeVerbCompoundsToOverlappingCompound = Add(New("automatically_yield_last_token_in_causative_verb_compounds_to_overlapping_compound", "Automatically yield last token in causative verb compounds to overlapping compounds (Ctrl+Shift+Alt+t)", true, To.Bool));

      HideCompositionallyTransparentCompounds = Add(New("hide_compositionally_transparent_compounds", "Hide compositionally transparent compounds", true, To.Bool));
      HideAllCompounds = Add(New("hide_all_compounds", "Hide all compounds", false, To.Bool));

      SentenceViewToggles =
      [
         ShowKanjiInSentenceBreakdown,
         ShowCompoundPartsInSentenceBreakdown,
         ShowKanjiMnemonicsInSentenceBreakdown,
         HideCompositionallyTransparentCompounds,
         AutomaticallyYieldLastTokenInSuruVerbCompoundsToOverlappingCompound,
         AutomaticallyYieldLastTokenInPassiveVerbCompoundsToOverlappingCompound,
         AutomaticallyYieldLastTokenInCausativeVerbCompoundsToOverlappingCompound,
         HideAllCompounds,
         ShowSentenceBreakdownInEditMode
      ];

      ShowWhatAParsingCaseExpectsBesideTheBreakdown = Add(New("show_what_a_parsing_case_expects_beside_the_breakdown", "Show what a parsing case expects beside the sentence breakdown", true, To.Bool));

      // performance toggles
      PreCacheCardStudyingStatus = Add(New("pre_cache_card_studying_status", "Cache card studying status on startup. Only disable for dev/testing purposes. [Requires restart]", false, To.Bool));
      LoadStudioInForeground = Add(New("load_studio_in_foreground", "Load Studio in foreground. Makes it clear when done. Anki will be responsive when done. But you can't use anki while loading.", true, To.Bool));
      ReanalysisThreads = Add(New(ReanalysisThreadsName, "Reanalysis threads (number of threads to use when reanalysing sentences and updating the notes' generated data and tags). 1 = sequential.", 4, To.Long));

      // developer only toggles
      TrackInstancesInMemory = Add(New("track_instances_in_memory", "Track instances in memory. [Requires restart.. Only useful to developers and will use extra memory.]", false, To.Bool));
      EnableTraceMalloc = Add(New("enable_trace_malloc", "Enable tracemalloc. Will show memory usage in logs and increase memory usage A LOT. [Requires restart]", false, To.Bool));
      LogWhenFlushingNotes = Add(New("log_when_flushing_notes", "Log when flushing notes to backend.", false, To.Bool));

      ReadingsMappingsDict = _store.GetReadingsMappings();

      return;

      ConfigurationValue<T> New<T>(string name, string title, T defaultValue, Func<object, T> converter)
         => new(name, title, defaultValue, converter, configDict);

      ConfigurationValue<T> Add<T>(ConfigurationValue<T> value)
      {
         value.Changed.Subscribe(_ =>
         {
            _store.WriteConfigDict();
            AnnounceTheChange();
         });
         return value;
      }
   }

   public void ToggleAllSentenceDisplayAutoYieldFlags(bool? value = null)
   {
      var actualValue = value ?? !AutomaticallyYieldLastTokenInSuruVerbCompoundsToOverlappingCompound.Value;
      AutomaticallyYieldLastTokenInCausativeVerbCompoundsToOverlappingCompound.Value = actualValue;
      AutomaticallyYieldLastTokenInSuruVerbCompoundsToOverlappingCompound.Value = actualValue;
      AutomaticallyYieldLastTokenInPassiveVerbCompoundsToOverlappingCompound.Value = actualValue;
   }

   /// <summary>
   /// Saves the readings mappings, which the default kanji mnemonics are made with, and announces the change (<see cref="IConfigurationChanged"/>),<br/>
   /// so that pages showing default mnemonics are reloaded with the new mappings.
   /// </summary>
   public void SaveMappings(string mappings)
   {
      _store.SaveMappings(mappings);
      ReadingsMappingsDict = _store.GetReadingsMappings();
      AnnounceTheChange();
   }

   /// <summary>Publishes that a value or the readings mappings changed, once the change is written to its file (<see cref="IConfigurationChanged"/>).</summary>
   void AnnounceTheChange() => _tevents.Publish(new ConfigurationChanged());

   public string ReadReadingsMappingsFile() => _store.ReadReadingsMappingsFile();
}
