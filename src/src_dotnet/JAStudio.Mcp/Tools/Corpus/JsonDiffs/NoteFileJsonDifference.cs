namespace JAStudio.Mcp.Tools.Corpus.JsonDiffs;

/// <summary>A <see cref="JsonDifference"/> in a note file, with the file's path relative to the corpus checkout, such as <c>vocab/81/81020a41-d636-4ee9-a158-2443d8750482.json</c>.</summary>
public record NoteFileJsonDifference(string File, JsonDifference Difference);
