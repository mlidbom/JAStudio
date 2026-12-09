using System.Collections.Immutable;
using System.Linq;
using JAStudio.Core.Note.Sentences.ParsingCases;
using MemoryPack;

namespace JAStudio.Core.Storage.Dto;

/// <summary>A <see cref="ParsingCaseResult"/> as the corpus stores it: with each vocab by its id alone, as a sentence's parsing result is stored.</summary>
[MemoryPackable]
public partial class ParsingCaseResultDto
{
   public ImmutableArray<ParsedWordReportedDto> ParsedWords { get; init; } = [];
   public ImmutableArray<BreakdownUnderOptionsDto> Breakdowns { get; init; } = [];

   public static ParsingCaseResultDto From(ParsingCaseResult result) =>
      new()
      {
         ParsedWords = [.. result.ParsedWords.Select(ParsedWordReportedDto.From)],
         Breakdowns = [.. result.Breakdowns.Select(BreakdownUnderOptionsDto.From)]
      };

   public ParsingCaseResult ToParsingCaseResult() =>
      new([.. ParsedWords.Select(it => it.ToParsedWordReported())],
          [.. Breakdowns.Select(it => it.ToBreakdownUnderOptions())]);
}
