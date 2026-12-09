using System.Text.Json.Serialization;
using Compze.Abstractions;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.SysUtils;

namespace JAStudio.Core.Note.Sentences;

/// <summary>
/// One of a sentence's parsed words, a <see cref="ParsedMatch"/>, written out for a human to read: with how it's matched spelled out, and the<br/>
/// vocab it's matched to by its question as well as its id. As <see cref="ParsedWordsChange"/> reports it, and as a parsing case, the<br/>
/// specifications' <c>ParsingCase</c>, expects it.
/// </summary>
/// <param name="Form">The word as it's parsed: <see cref="ParsedMatch.ParsedForm"/>.</param>
/// <param name="StartIndex">Where in the sentence the word starts, in characters.</param>
/// <param name="Variant">
/// "surface" for a word matched by its form as the sentence has it, <see cref="ParsedMatch.SurfaceVariant"/>; "base" for one matched by its<br/>
/// dictionary form, <see cref="ParsedMatch.BaseVariant"/>.
/// </param>
/// <param name="IsDisplayed">Whether the sentence displays the word.</param>
/// <param name="Vocab">The question of the vocab the word is matched to. Null when it's matched to no vocab, or to a vocab the collection doesn't have.</param>
/// <param name="VocabId">The id of the vocab the word is matched to. Null when it's matched to no vocab, but only to the dictionary.</param>
public record ParsedWordReported(string Form, int StartIndex, string Variant, bool IsDisplayed, string? Vocab, string? VocabId)
{
   /// <summary>The <see cref="Variant"/> of a word matched by its form as the sentence has it.</summary>
   public const string SurfaceVariant = "surface";

   /// <summary>The <see cref="Variant"/> of a word matched by its dictionary form.</summary>
   public const string BaseVariant = "base";

   /// <summary><paramref name="word"/> written out to read, naming the vocab it's matched to by its question in <paramref name="collection"/>.</summary>
   public static ParsedWordReported Of(ParsedMatch word, JPCollection collection) => NotNamingItsVocab(word).NamingItsVocabIn(collection);

   /// <summary><paramref name="word"/> written out with the vocab it's matched to by its id alone, as a result the corpus stores has it.</summary>
   public static ParsedWordReported NotNamingItsVocab(ParsedMatch word) =>
      new(word.ParsedForm,
          word.StartIndex,
          word.Variant == ParsedMatch.SurfaceVariant ? SurfaceVariant : BaseVariant,
          word.IsDisplayed,
          Vocab: null,
          word.VocabId?.ToString());

   /// <summary>This word, naming the vocab it's matched to by the question it has in <paramref name="collection"/>.</summary>
   public ParsedWordReported NamingItsVocabIn(JPCollection collection) =>
      this with { Vocab = VocabId != null ? collection.NoteFromNoteId(EntityId.Parse(VocabId))?.GetQuestion() : null };

   /// <summary>Whether the word is matched by its form as the sentence has it, not by its dictionary form.</summary>
   [JsonIgnore] public bool IsMatchedByItsSurface => Variant == SurfaceVariant;

   /// <summary>The word on one line, such as <c>いただけない at 7, surface, displayed, vocab いただけない (460bb083-0019-4dc6-8591-0bdfcaec4ce8)</c>.</summary>
   public override string ToString() => $"{Form} at {StartIndex}, {Variant}, {(IsDisplayed ? "displayed" : "not displayed")}, {VocabMatched}";

   string VocabMatched => VocabId == null ? "no vocab" : $"vocab {Vocab ?? "the collection doesn't have"} ({VocabId})";
}
