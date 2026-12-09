using System;
using System.Collections.Concurrent;
using Compze.Abstractions;
using JAStudio.Core.LanguageServices.JanomeEx.WordExtraction.Matches;

namespace JAStudio.Core.Note.Sentences;

/// <summary>
/// A match a sentence's stored parsing result holds: a word of the sentence, where it starts and how long it is there, by which variant it<br/>
/// matched, whether the sentence breakdown displays it, and the vocab it matched, if any. A value: two with the same parts are equal.
/// </summary>
/// <remarks>
/// A sentence holds about 13, and the corpus over 600,000, so what they repeat is shared: <see cref="Variant"/> is one of the two constants,<br/>
/// and <see cref="ParsedForm"/> one string for each form (<see cref="TheStringOfEachParsedForm"/>). Loaded, each held its own copies: 31 MB of<br/>
/// strings (2026-11-12).
/// </remarks>
public sealed record ParsedMatch
{
   /// <summary>The <see cref="Variant"/> of a word matched by its surface form, as the sentence has it.</summary>
   public const string SurfaceVariant = "S";

   /// <summary>The <see cref="Variant"/> of a word matched by its base form, the dictionary form of the inflected word the sentence has.</summary>
   public const string BaseVariant = "B";

   /// <summary>
   /// The one string of each <see cref="ParsedForm"/>, which every match of that form shares: a pool of its own rather than <see cref="string.Intern"/>,<br/>
   /// whose one lock the threads of a load, which restore sentences at once, all waited on. In a profile of a load from the load cache, 3.1 of its<br/>
   /// 6.3 processor seconds of restoring went to <see cref="string.Intern"/> (2026-12-07).
   /// </summary>
   static readonly ConcurrentDictionary<string, string> TheStringOfEachParsedForm = new(StringComparer.Ordinal);

   public int StartIndex { get; }

   /// <summary>
   /// How many characters of the sentence the match covers, from <see cref="StartIndex"/>: the word as the sentence has it, which isn't<br/>
   /// <see cref="ParsedForm"/> when the word is matched by its dictionary form, as 食べ is by 食べる, or shown as its vocab's question.
   /// </summary>
   /// <remarks>review-naming: LengthInTheSentence, here and as the corpus stores it, is a name Claude chose (2026-12-09).</remarks>
   public int LengthInTheSentence { get; }

   public bool IsDisplayed { get; }
   public string Variant { get; }
   public string ParsedForm { get; }
   public EntityId? VocabId { get; }

   public ParsedMatch(string variant, int startIndex, int lengthInTheSentence, bool isDisplayed, string word, EntityId? vocabId)
   {
      StartIndex = startIndex;
      LengthInTheSentence = lengthInTheSentence;
      IsDisplayed = isDisplayed;
      Variant = TheConstantFor(variant);
      ParsedForm = TheStringOfEachParsedForm.GetOrAdd(word, word);
      VocabId = vocabId;
   }

   /// <summary>Where the match ends in the sentence: the index of the character after the last it covers.</summary>
   public int EndIndex => StartIndex + LengthInTheSentence;

   /// <summary>Whether the characters the match covers are all characters of <paramref name="sentence"/>.</summary>
   public bool LiesWithin(string sentence) => StartIndex >= 0 && LengthInTheSentence >= 0 && EndIndex <= sentence.Length;

   public static ParsedMatch FromMatch(Match match) =>
      new(
         match.Variant.IsSurface ? SurfaceVariant : BaseVariant,
         match.StartIndex,
         match.EndIndex - match.StartIndex,
         match.IsValidForDisplay,
         match.ParsedForm,
         match is VocabMatch vocabMatch ? vocabMatch.Vocab.Id : null
      );

   /// <summary>The match on one line, such as <c>食べる at 9, 2 long, B, displayed, vocab 5118b117-8c7a-4921-a78b-2b4717227e32</c>.</summary>
   public override string ToString() =>
      $"{ParsedForm} at {StartIndex}, {LengthInTheSentence} long, {Variant}, {(IsDisplayed ? "displayed" : "not displayed")}, {(VocabId != null ? $"vocab {VocabId}" : "no vocab")}";

   static string TheConstantFor(string variant) => variant switch
   {
      SurfaceVariant => SurfaceVariant,
      BaseVariant => BaseVariant,
      _ => throw new ArgumentException($"A parsed match's variant is {SurfaceVariant} or {BaseVariant}, not '{variant}'.", nameof(variant))
   };
}
