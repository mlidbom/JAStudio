using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace JAStudio.Mcp.Tools.Corpus.JsonDiffs;

/// <summary>
/// How two versions of a JSON document differ as parsed JSON, the case of property names ignored: every value that differs, and every property<br/>
/// whose name is spelled in another case. The order of an object's properties, and how the text is laid out, don't count. The order of an array's<br/>
/// items does, and a number is the same number however it's written, such as <c>1.0</c> and <c>1</c>.
/// </summary>
/// <remarks>
/// For a change to how files are written that must keep every value, such as moving from camelCase property names to PascalCase ones, or to<br/>
/// another serializer: what the two versions differ in beyond the case of property names is what the change lost or altered.
/// </remarks>
public sealed class JsonComparisonIgnoringTheCaseOfPropertyNames
{
   /// <summary>How long a value <see cref="JsonDifference"/> shows may be before it is cut short.</summary>
   const int LongestValueShown = 200;

   readonly List<JsonDifference> _differences = [];
   readonly List<PropertyNameCaseChange> _propertyNameCaseChanges = [];

   JsonComparisonIgnoringTheCaseOfPropertyNames() {}

   /// <summary>Every value that differs between the two versions, in the order the version compared from has them.</summary>
   public IReadOnlyList<JsonDifference> Differences => _differences;

   /// <summary>Every property whose name the two versions spell in another case, in the order the version compared from has them.</summary>
   public IReadOnlyList<PropertyNameCaseChange> PropertyNameCaseChanges => _propertyNameCaseChanges;

   /// <summary>Compares the JSON documents <paramref name="before"/> and <paramref name="after"/>, each a document's text.</summary>
   public static JsonComparisonIgnoringTheCaseOfPropertyNames Of(string before, string after)
   {
      var comparison = new JsonComparisonIgnoringTheCaseOfPropertyNames();
      using var documentBefore = comparison.ParsedOrNull(before, isBefore: true);
      using var documentAfter = comparison.ParsedOrNull(after, isBefore: false);
      if(documentBefore != null && documentAfter != null) comparison.Compare("", documentBefore.RootElement, documentAfter.RootElement);
      return comparison;
   }

   /// <summary>
   /// <paramref name="text"/> parsed, or null when it isn't JSON, which is then the one <see cref="JsonDifferenceKind.NotJson"/> difference of the<br/>
   /// version: a check of many files reports such a file with the others' differences, rather than end at it.
   /// </summary>
   JsonDocument? ParsedOrNull(string text, bool isBefore)
   {
      try
      {
         return JsonDocument.Parse(text);
      }
      catch(JsonException exception)
      {
         var why = Shortened($"Not JSON: {exception.Message}");
         _differences.Add(new JsonDifference("", JsonDifferenceKind.NotJson, isBefore ? why : null, isBefore ? null : why));
         return null;
      }
   }

   void Compare(string path, JsonElement before, JsonElement after)
   {
      if(KindOf(before) != KindOf(after))
      {
         Add(path, JsonDifferenceKind.KindChanged, before, after);
         return;
      }

      switch(before.ValueKind)
      {
         case JsonValueKind.Object:
            CompareObjects(path, before, after);
            break;
         case JsonValueKind.Array:
            CompareArrays(path, before, after);
            break;
         case JsonValueKind.String:
            if(!string.Equals(before.GetString(), after.GetString(), StringComparison.Ordinal)) Add(path, JsonDifferenceKind.ValueChanged, before, after);
            break;
         case JsonValueKind.Number:
            if(!AreTheSameNumber(before, after)) Add(path, JsonDifferenceKind.ValueChanged, before, after);
            break;
         case JsonValueKind.True or JsonValueKind.False:
            if(before.ValueKind != after.ValueKind) Add(path, JsonDifferenceKind.ValueChanged, before, after);
            break;
      }
   }

   /// <summary>
   /// Compares each property of <paramref name="before"/> with the property of <paramref name="after"/> of the same name, the case ignored. A name<br/>
   /// that an object has twice, the case ignored, is a <see cref="JsonDifferenceKind.PropertyNamesDifferingOnlyInCase"/> difference, and neither<br/>
   /// property is compared.
   /// </summary>
   void CompareObjects(string path, JsonElement before, JsonElement after)
   {
      var propertiesAfter = PropertiesByNameWithTheCaseIgnored(path, after, isBefore: false);
      var propertiesBefore = PropertiesByNameWithTheCaseIgnored(path, before, isBefore: true);
      HashSet<string> namesBefore = new(StringComparer.OrdinalIgnoreCase);

      foreach(var propertyBefore in before.EnumerateObject())
      {
         if(!namesBefore.Add(propertyBefore.Name) || propertiesBefore[propertyBefore.Name] is not {} unambiguousBefore) continue;

         var pathOfTheProperty = PathOf(path, propertyBefore.Name);
         if(!propertiesAfter.TryGetValue(propertyBefore.Name, out var propertyAfter))
         {
            Add(pathOfTheProperty, JsonDifferenceKind.OnlyBefore, unambiguousBefore.Value, null);
            continue;
         }

         if(propertyAfter is not {} unambiguousAfter) continue;
         if(!string.Equals(unambiguousBefore.Name, unambiguousAfter.Name, StringComparison.Ordinal))
            _propertyNameCaseChanges.Add(new PropertyNameCaseChange(unambiguousBefore.Name, unambiguousAfter.Name, pathOfTheProperty));
         Compare(pathOfTheProperty, unambiguousBefore.Value, unambiguousAfter.Value);
      }

      foreach(var (name, propertyAfter) in propertiesAfter)
         if(!propertiesBefore.ContainsKey(name) && propertyAfter is {} unambiguousAfter)
            Add(PathOf(path, unambiguousAfter.Name), JsonDifferenceKind.OnlyAfter, null, unambiguousAfter.Value);
   }

   /// <summary>
   /// The properties of <paramref name="element"/> by name, the case ignored: null for a name the object has more than once, such as <c>text</c> and<br/>
   /// <c>Text</c>, which is then a <see cref="JsonDifferenceKind.PropertyNamesDifferingOnlyInCase"/> difference.
   /// </summary>
   Dictionary<string, JsonProperty?> PropertiesByNameWithTheCaseIgnored(string path, JsonElement element, bool isBefore)
   {
      Dictionary<string, JsonProperty?> properties = new(StringComparer.OrdinalIgnoreCase);
      foreach(var property in element.EnumerateObject())
      {
         if(!properties.TryGetValue(property.Name, out var other))
         {
            properties[property.Name] = property;
            continue;
         }

         properties[property.Name] = null;
         var names = Shortened(other is {} first ? $"{first.Name} and {property.Name}" : $"another and {property.Name}");
         _differences.Add(new JsonDifference(PathOf(path, property.Name), JsonDifferenceKind.PropertyNamesDifferingOnlyInCase, isBefore ? names : null, isBefore ? null : names));
      }

      return properties;
   }

   void CompareArrays(string path, JsonElement before, JsonElement after)
   {
      var itemsBefore = before.EnumerateArray().ToList();
      var itemsAfter = after.EnumerateArray().ToList();
      for(var index = 0; index < Math.Max(itemsBefore.Count, itemsAfter.Count); index++)
      {
         var pathOfTheItem = $"{path}[{index}]";
         if(index >= itemsAfter.Count) Add(pathOfTheItem, JsonDifferenceKind.OnlyBefore, itemsBefore[index], null);
         else if(index >= itemsBefore.Count) Add(pathOfTheItem, JsonDifferenceKind.OnlyAfter, null, itemsAfter[index]);
         else Compare(pathOfTheItem, itemsBefore[index], itemsAfter[index]);
      }
   }

   /// <summary>The kind of value <paramref name="element"/> is, with <c>true</c> and <c>false</c> one kind, so that a boolean that flips is a value that changed.</summary>
   static JsonValueKind KindOf(JsonElement element) => element.ValueKind == JsonValueKind.False ? JsonValueKind.True : element.ValueKind;

   static bool AreTheSameNumber(JsonElement before, JsonElement after) =>
      before.GetRawText() == after.GetRawText()
      || (before.TryGetDecimal(out var decimalBefore) && after.TryGetDecimal(out var decimalAfter) ? decimalBefore == decimalAfter : before.GetDouble().Equals(after.GetDouble()));

   static string PathOf(string pathOfTheObject, string propertyName) => pathOfTheObject.Length == 0 ? propertyName : $"{pathOfTheObject}.{propertyName}";

   void Add(string path, JsonDifferenceKind kind, JsonElement? before, JsonElement? after) =>
      _differences.Add(new JsonDifference(path, kind, before is {} valueBefore ? Shortened(valueBefore.GetRawText()) : null, after is {} valueAfter ? Shortened(valueAfter.GetRawText()) : null));

   static string Shortened(string text) => text.Length <= LongestValueShown ? text : $"{text[..LongestValueShown]}…";
}
