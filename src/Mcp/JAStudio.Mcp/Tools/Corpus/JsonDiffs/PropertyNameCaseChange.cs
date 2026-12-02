namespace JAStudio.Mcp.Tools.Corpus.JsonDiffs;

/// <summary>
/// A property whose name is spelled in another case in the other version of a JSON document, such as <c>forms</c> written as <c>Forms</c>: what<br/>
/// <see cref="JsonComparisonIgnoringTheCaseOfPropertyNames"/> ignores as a difference, and tells all the same.
/// </summary>
/// <param name="Before">The name as the version compared from spells it.</param>
/// <param name="After">The name as the version compared to spells it.</param>
/// <param name="Path">Where the property is in the document, as in the version compared from, such as <c>Forms[2].Text</c>.</param>
public record PropertyNameCaseChange(string Before, string After, string Path);
