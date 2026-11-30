namespace JAStudio.Mcp.Tools.Corpus.JsonDiffs;

/// <summary>A property name spelled in another case, over all the note files compared: <see cref="PropertyNameCaseChange"/>s counted.</summary>
/// <param name="Before">The name as the version compared from spells it.</param>
/// <param name="After">The name as the version compared to spells it.</param>
/// <param name="Files">How many files spell it so.</param>
/// <param name="ExamplePath">Where the property is in the first file, such as <c>Forms[2].Text</c>.</param>
public record PropertyNameCaseChangeCount(string Before, string After, int Files, string ExamplePath);
