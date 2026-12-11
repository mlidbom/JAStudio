using System.Collections.Immutable;
using MemoryPack;

namespace JAStudio.Core.Storage.Dto;

/// <summary>A vocab's related vocab (<see cref="Note.Vocabulary.RelatedVocab.RelatedVocab"/>) as the corpus stores them: word-references, each in a fixed order.</summary>
[MemoryPackable]
public partial class VocabRelatedDto
{
   public ImmutableArray<WordReferenceDto> ErgativeTwins { get; init; } = [];

   /// <summary>The word the vocab is derived from, or null when none is given.</summary>
   public WordReferenceDto? DerivedFrom { get; init; }

   public ImmutableArray<WordReferenceDto> PerfectSynonyms { get; init; } = [];
   public ImmutableArray<WordReferenceDto> Synonyms { get; init; } = [];
   public ImmutableArray<WordReferenceDto> Antonyms { get; init; } = [];
   public ImmutableArray<WordReferenceDto> ConfusedWith { get; init; } = [];
   public ImmutableArray<WordReferenceDto> SeeAlso { get; init; } = [];
}
