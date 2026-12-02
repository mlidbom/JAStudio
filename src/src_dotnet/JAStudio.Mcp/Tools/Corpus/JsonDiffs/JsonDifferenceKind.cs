namespace JAStudio.Mcp.Tools.Corpus.JsonDiffs;

/// <summary>How a value in one version of a JSON document differs from the value at the same path in the other: a <see cref="JsonDifference"/>.</summary>
public enum JsonDifferenceKind
{
   /// <summary>A string, number or boolean that is another one of its kind in the other version.</summary>
   ValueChanged,

   /// <summary>A value of another kind in the other version, such as an object written as a string, or an enum's name written as a number.</summary>
   KindChanged,

   /// <summary>A property, or an array's item, that only the version compared from has.</summary>
   OnlyBefore,

   /// <summary>A property, or an array's item, that only the version compared to has, such as a <c>$type</c> a serializer added.</summary>
   OnlyAfter,

   /// <summary>
   /// An object with two properties whose names differ only in case, such as <c>text</c> and <c>Text</c>, in one version: with the case of<br/>
   /// property names ignored, neither can be matched to a property of the other version.
   /// </summary>
   PropertyNamesDifferingOnlyInCase,

   /// <summary>A file that isn't JSON at all in one version, so that nothing in it can be compared.</summary>
   NotJson
}
