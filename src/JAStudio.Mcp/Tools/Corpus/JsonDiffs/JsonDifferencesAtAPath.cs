namespace JAStudio.Mcp.Tools.Corpus.JsonDiffs;

/// <summary>The differences of one kind at one path in the note files, over all the files compared.</summary>
/// <param name="Path">Where in the files, with array indexes left out, such as <c>Forms[].Text</c>.</param>
/// <param name="Files">How many files have such a difference there.</param>
/// <param name="Occurrences">How many such differences there are there, over all the files: more than <paramref name="Files"/> when a file has several, as in an array's items.</param>
/// <param name="Example">The first file's difference there.</param>
public record JsonDifferencesAtAPath(string Path, JsonDifferenceKind Kind, int Files, int Occurrences, NoteFileJsonDifference Example);
