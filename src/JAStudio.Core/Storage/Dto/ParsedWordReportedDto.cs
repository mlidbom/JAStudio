using System;
using Compze.Abstractions;
using JAStudio.Core.Note.Sentences;
using MemoryPack;

namespace JAStudio.Core.Storage.Dto;

/// <summary>
/// A <see cref="ParsedWordReported"/> as the corpus stores it, in a parsing case's expected result: with its vocab by its id alone, and its<br/>
/// variant as a <see cref="ParsedMatchDto"/> has it.
/// </summary>
[MemoryPackable]
public partial class ParsedWordReportedDto
{
   /// <summary><see cref="ParsedMatch.SurfaceVariant"/> or <see cref="ParsedMatch.BaseVariant"/>.</summary>
   public string Variant { get; init; } = string.Empty;

   public int StartIndex { get; init; }
   public bool IsDisplayed { get; init; }
   public string ParsedForm { get; init; } = string.Empty;
   public Guid? VocabId { get; init; }

   public static ParsedWordReportedDto From(ParsedWordReported word) =>
      new()
      {
         Variant = word.IsMatchedByItsSurface ? ParsedMatch.SurfaceVariant : ParsedMatch.BaseVariant,
         StartIndex = word.StartIndex,
         IsDisplayed = word.IsDisplayed,
         ParsedForm = word.Form,
         VocabId = word.VocabId != null ? EntityId.Parse(word.VocabId).Value : null
      };

   public ParsedWordReported ToParsedWordReported() =>
      new(ParsedForm,
          StartIndex,
          Variant switch
          {
             ParsedMatch.SurfaceVariant => ParsedWordReported.SurfaceVariant,
             ParsedMatch.BaseVariant => ParsedWordReported.BaseVariant,
             _ => throw new InvalidOperationException($"The parsed word {ParsedForm} at {StartIndex} has the variant \"{Variant}\": it is \"{ParsedMatch.SurfaceVariant}\" or \"{ParsedMatch.BaseVariant}\".")
          },
          IsDisplayed,
          Vocab: null,
          VocabId.HasValue ? new EntityId(VocabId.Value).ToString() : null);
}
