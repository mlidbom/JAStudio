using System.Collections.Generic;
using System.Linq;
using Compze.Abstractions;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Note.Vocabulary;

namespace JAStudio.Core.UI.Web.Vocab;

public class VocabSentenceMatchViewModel
{
   public ParsedMatch Match { get; }
   public VocabSentenceViewModel SentenceViewModel { get; }

   public VocabSentenceMatchViewModel(ParsedMatch match, VocabSentenceViewModel sentenceViewModel)
   {
      Match = match;
      SentenceViewModel = sentenceViewModel;
   }

   public bool IsDisplayed => Match.IsDisplayed;
   public int StartIndex => Match.StartIndex;
   public int EndIndex => Match.EndIndex;

   public bool IsPrimaryFormOf(VocabNote vocab) => Match.ParsedForm == vocab.Question.WithoutNoiseCharacters;

   public ParsedMatch? ShadedBy
   {
      get
      {
         var allParsedWords = SentenceViewModel.Result.ParsedWords.ToList();
         allParsedWords.Reverse();
         //review: EndIndex is the index after a match's last character, so StartIndex <= match.EndIndex counts a displayed match that ends
         //   right where this one starts as shading it. YieldsTo's match.StartIndex <= EndIndex likewise counts one starting right after this
         //   one ends as overlapping it. Probably meant as < in both, from when the end was taken to be the last character; not changed, since
         //   it changes what the vocab card shows.
         var shading = allParsedWords
                      .Where(match => match.IsDisplayed && match.StartIndex <= StartIndex && StartIndex <= match.EndIndex)
                      .ToList();

         return shading.Any() ? shading[0] : null;
      }
   }

   public ParsedMatch? YieldsTo
   {
      get
      {
         var yieldsTo = SentenceViewModel.Result.ParsedWords
                                         .Where(match => match.IsDisplayed &&
                                                         StartIndex < match.StartIndex &&
                                                         match.StartIndex <= EndIndex &&
                                                         EndIndex < match.EndIndex)
                                         .ToList();

         return yieldsTo.Any() ? yieldsTo[0] : null;
      }
   }

   public override string ToString() => Match.ToString();
}

public class VocabSentenceViewModel
{
   public VocabNote Vocab { get; }
   public SentenceNote Sentence { get; }
   public ParsingResult Result { get; }
   public IReadOnlyList<VocabSentenceMatchViewModel> Matches { get; }
   public IReadOnlyList<VocabSentenceMatchViewModel> DisplayedMatches { get; }
   public HashSet<SentenceNote> HighlightedSentences { get; }
   public IReadOnlyList<VocabSentenceMatchViewModel> ShadedMatches { get; }
   public HashSet<EntityId> MatchedVocabIds { get; }

   public VocabSentenceViewModel(VocabNote vocabNote, SentenceNote sentenceNote)
   {
      Vocab = vocabNote;
      Sentence = sentenceNote;
      Result = sentenceNote.GetParsingResult();
      Matches = Result.ParsedWords
                      .Where(match => match.VocabId == vocabNote.Id)
                      .Select(match => new VocabSentenceMatchViewModel(match, this))
                      .ToList();
      DisplayedMatches = Matches.Where(match => match.IsDisplayed).ToList();
      HighlightedSentences = vocabNote.Sentences.Highlighted().ToHashSet();
      ShadedMatches = Matches.Where(match => !match.IsDisplayed).ToList();
      MatchedVocabIds = Result.ParsedWords.Where(match => match.VocabId != null).Select(match => match.VocabId!).ToHashSet();
   }

   public VocabSentenceMatchViewModel PrimaryMatch =>
      DisplayedMatches.Any() ? DisplayedMatches[0] : Matches[0];

   public string FormatSentence()
   {
      var result = Result;
      var match = PrimaryMatch;
      var isPrimary = match.IsPrimaryFormOf(Vocab) ? "primary" : "secondary";
      var matchClass = $"{isPrimary}FormMatch";

      if(match.IsDisplayed)
      {
         var head = result.Sentence.Substring(0, match.StartIndex);
         var matchRange = result.Sentence.Substring(match.StartIndex, match.EndIndex - match.StartIndex);
         var tail = result.Sentence.Substring(match.EndIndex);
         return $"{head}<span class=\"vocabInContext {matchClass}\">{matchRange}</span>{tail}";
      } else
      {
         var shadingMatch = match.ShadedBy;

         var shadingStartIndex = shadingMatch?.StartIndex ?? match.StartIndex;
         var shadingEndIndex = shadingMatch?.EndIndex ?? match.EndIndex;

         var preCoveringMatchClass = shadingMatch != null && shadingMatch.VocabId != null && Vocab.RelatedNotes.InCompoundIds().Contains(shadingMatch.VocabId)
                                        ? "compound"
                                        : "shadingMatch";
         var postCoveringMatchClass = preCoveringMatchClass;

         var yieldsTo = match.YieldsTo;
         if(yieldsTo != null)
         {
            shadingEndIndex = yieldsTo.EndIndex;
            postCoveringMatchClass = "yieldsTo";
         }

         var sentenceText = result.Sentence;
         var minStart = System.Math.Min(shadingStartIndex, match.StartIndex);
         var maxEnd = System.Math.Max(shadingEndIndex, match.EndIndex);

         var head = sentenceText.Substring(0, minStart);
         var shadingPreRange = sentenceText.Substring(System.Math.Min(shadingStartIndex, match.StartIndex), System.Math.Max(0, match.StartIndex - shadingStartIndex));
         var matchRange = sentenceText.Substring(match.StartIndex, match.EndIndex - match.StartIndex);
         var shadingPostRange = sentenceText.Substring(match.EndIndex, System.Math.Max(0, shadingEndIndex - match.EndIndex));
         var tail = sentenceText.Substring(maxEnd);

         return string.Concat(
            head,
            $"<span class=\"vocabInContext {matchClass} {preCoveringMatchClass}\">{shadingPreRange}</span>",
            $"<span class=\"vocabInContext {matchClass}\">{matchRange}</span>",
            $"<span class=\"vocabInContext {matchClass} {postCoveringMatchClass}\">{shadingPostRange}</span>",
            tail);
      }
   }

   public bool IsHighlighted() => HighlightedSentences.Contains(Sentence);

   public bool VocabIsDisplayed => DisplayedMatches.Any();

   public string SentenceClasses()
   {
      var classes = "";
      if(HighlightedSentences.Contains(Sentence)) classes += "highlighted ";
      classes += string.Join(" ", Sentence.GetMetaTags());
      return classes;
   }

   public bool ContainsPrimaryForm()
   {
      return DisplayedMatches.Any(match => match.IsPrimaryFormOf(Vocab));
   }
}
