using System.Collections.Immutable;
using MemoryPack;

namespace JAStudio.Core.Storage.Dto;

[MemoryPackable]
public partial class SentenceConfigDto
{
   public ImmutableArray<string> HighlightedWords { get; init; } = [];
   public ImmutableArray<WordExclusionDto> IncorrectMatches { get; init; } = [];
   public ImmutableArray<WordExclusionDto> HiddenMatches { get; init; } = [];
}
