namespace JAStudio.Mcp.Tools.Corpus.JsonDiffs;

/// <summary>A value that differs between two versions of a JSON document, compared as parsed JSON with the case of property names ignored.</summary>
/// <param name="Path">
/// Where in the document, as in the version compared from: property names and array indexes from the root, such as <c>Forms[2].Text</c>. Empty for<br/>
/// the document as a whole.
/// </param>
/// <param name="Before">The value in the version compared from, as JSON, cut short if long. Null when it has none there.</param>
/// <param name="After">The value in the version compared to, as JSON, cut short if long. Null when it has none there.</param>
public record JsonDifference(string Path, JsonDifferenceKind Kind, string? Before, string? After);
