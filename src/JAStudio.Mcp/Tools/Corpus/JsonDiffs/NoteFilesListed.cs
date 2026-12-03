using System.Collections.Generic;
using System.Linq;

namespace JAStudio.Mcp.Tools.Corpus.JsonDiffs;

/// <summary>Note files of one kind, such as those added between two versions of the corpus: how many, and the first of them.</summary>
/// <param name="First">The first files' paths, relative to the corpus checkout, at most as many as asked for.</param>
public record NoteFilesListed(int Count, IReadOnlyList<string> First)
{
   public static NoteFilesListed Of(IReadOnlyList<string> paths, int maxListed) => new(paths.Count, [.. paths.Take(maxListed)]);
}
