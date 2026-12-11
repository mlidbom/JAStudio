using System.Collections.Immutable;
using MemoryPack;

namespace JAStudio.Core.Storage.Dto;

[MemoryPackable]
public partial class SentenceParsingResultDto
{
   public string Sentence { get; init; } = string.Empty;
   public string ParserVersion { get; init; } = string.Empty;
   public ImmutableArray<ParsedMatchDto> ParsedWords { get; init; } = [];
}
