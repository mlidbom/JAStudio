using System.Collections.Generic;
using System.Linq;
using JAStudio.Core.Configuration;
using JAStudio.Core.LanguageServices;
using JAStudio.Core.LanguageServices.JanomeEx.WordExtraction.Matches;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.Vocabulary;

namespace JAStudio.Core.UI.Web.Sentence;

public class MatchViewModel
{
   readonly Settings _settings;
   readonly BreakdownMode _mode;
   readonly List<string> _metaTags;

   /// <summary>
   /// The vocab's form as the breakdown shows it: the form it matched by, or in edit mode, the form an exclusion of the match names. The breakdown<br/>
   /// shows it beside the word when it isn't the word as parsed (<see cref="FormShownBesideTheWord"/>).
   /// </summary>
   readonly string _vocabForm;

   public Match Match { get; }
   public bool MatchIsDisplayed { get; }
   public VocabMatch? VocabMatch { get; }
   public CandidateWordVariantViewModel WordVariantVm { get; }
   public bool IsDisplayWord { get; }
   public string ParsedForm { get; }
   public string Answer { get; }
   public IReadOnlyList<CompoundPartViewModel> CompoundParts { get; }
   public bool IsHighlighted { get; }
   public string Readings { get; }
   public string MetaTagsHtml { get; }

   /// <summary>The meta tags of the vocab matched, as <see cref="MetaTagsHtml"/> shows them; none for a match of no vocab.</summary>
   public IReadOnlyList<VocabMetaTag> MetaTags { get; }
   public bool MatchOwnsForm { get; }
   public bool DisplayReadings { get; }

   public MatchViewModel(CandidateWordVariantViewModel wordVariantVm, Match match, Settings settings, VocabCollection vocab, BreakdownMode mode)
   {
      Match = match;
      _settings = settings;
      _mode = mode;
      MatchIsDisplayed = match.IsDisplayed;
      VocabMatch = match as VocabMatch;
      var config = wordVariantVm.CandidateWord.Word.Analysis.Configuration;
      WordVariantVm = wordVariantVm;
      IsDisplayWord = wordVariantVm.IsDisplayWord;
      ParsedForm = match.ParsedForm;
      Answer = match.Answer;
      _vocabForm = IsInEditMode ? match.ExclusionForm : match.MatchForm;
      CompoundParts = [];
      IsHighlighted = config.HighlightedWords.Contains(ParsedForm) || config.HighlightedWords.Contains(_vocabForm);
      Readings = string.Join(", ", match.Readings);
      MetaTagsHtml = string.Empty;
      MetaTags = [];
      _metaTags = [];
      MatchOwnsForm = ParsedForm == _vocabForm;
      DisplayReadings = ParsedForm != Readings;

      if(VocabMatch != null)
      {
         CompoundParts = CompoundPartViewModel.GetCompoundPartsRecursive(this, VocabMatch.Vocab, config, settings, vocab);
         _metaTags = VocabMatch.Vocab.GetMetaTags().ToList();
         MetaTagsHtml = VocabMatch.Vocab.MetaData.MetaTagsHtml(displayExtendedSentenceStatistics: false);
         MetaTags = VocabMatch.Vocab.MetaData.MetaTags(displayExtendedSentenceStatistics: false);
         MatchOwnsForm = VocabMatch.Vocab.Forms.IsOwnedForm(ParsedForm);
         if(ParsedForm != _vocabForm)
            DisplayReadings = DisplayReadings && _vocabForm != Readings;
      }
   }

   bool IsInEditMode => _mode is BreakdownMode.Edit;

   public string MetaTagsString => string.Join(" ", MetaTagsList);

   public IReadOnlyList<string> MetaTagsList
   {
      get
      {
         var result = new List<string>(_metaTags);
         if(IsHighlighted) result.Add("highlighted");
         return result;
      }
   }

   public IReadOnlyList<string> IncorrectReasons => Match.FailureReasons;

   public IReadOnlyList<string> HidingReasons => Match.HidingReasons;

   /// <summary>
   /// Whether the breakdown displays the match: in edit mode every match, and for reading those that are one of the words a person reads the sentence<br/>
   /// by.
   /// </summary>
   public bool IsDisplayed => IsInEditMode || (IsDisplayWord && Match.IsDisplayed);

   /// <summary>
   /// The form the breakdown shows beside the word, when it isn't the word as it's parsed: for reading, the vocab's form, such as う for る; in edit mode,<br/>
   /// the form an exclusion of the match names. Null when it shows none.
   /// </summary>
   public string? FormShownBesideTheWord => ParsedForm != _vocabForm ? _vocabForm : null;

   /// <summary>Whether the breakdown shows why the match is incorrect (<see cref="IncorrectReasons"/>) or hidden (<see cref="HidingReasons"/>): in edit mode.</summary>
   public bool ShowReasons => IsInEditMode;

   public bool ShowKanji => Kanji.Any() && !IsInEditMode && _settings.ShowKanjiInSentenceBreakdown();

   public bool ShowKanjiMnemonics => _settings.ShowKanjiMnemonicsInSentenceBreakdown();

   public bool ShowCompoundParts => CompoundParts.Any() && !IsInEditMode;

   public IReadOnlyList<string> Kanji
   {
      get
      {
         var kanjiChars = KanaUtils.ExtractKanji(ParsedForm + _vocabForm);
         return kanjiChars.Distinct().ToList();
      }
   }

   public override string ToString()
   {
      var flags = new List<string> { ParsedForm };
      if(IsDisplayWord) flags.Add("is_display_word");
      if(IsDisplayed) flags.Add("displayed");
      return string.Join(" ", flags);
   }
}
