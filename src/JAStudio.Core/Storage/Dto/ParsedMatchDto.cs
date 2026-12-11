using System;
using Compze.Abstractions;
using JAStudio.Core.Note.Sentences;
using MemoryPack;

namespace JAStudio.Core.Storage.Dto;

/// <summary>A <see cref="ParsedMatch"/> as the corpus stores it, in a sentence's parsing result.</summary>
[MemoryPackable]
public partial class ParsedMatchDto
{
   public string Variant { get; init; } = string.Empty;
   public int StartIndex { get; init; }

   /// <summary>The <see cref="ParsedMatch.LengthInTheSentence"/>.</summary>
   public int LengthInTheSentence { get; init; }

   public bool IsDisplayed { get; init; }
   public string ParsedForm { get; init; } = string.Empty;
   public Guid? VocabId { get; init; }

   public static ParsedMatchDto From(ParsedMatch match) =>
      new()
      {
         Variant = match.Variant,
         StartIndex = match.StartIndex,
         LengthInTheSentence = match.LengthInTheSentence,
         IsDisplayed = match.IsDisplayed,
         ParsedForm = match.ParsedForm,
         VocabId = match.VocabId?.Value,
      };

   public ParsedMatch ToParsedMatch() =>
      new(Variant, StartIndex, LengthInTheSentence, IsDisplayed, ParsedForm, VocabId.HasValue ? new EntityId(VocabId.Value) : null);
}
