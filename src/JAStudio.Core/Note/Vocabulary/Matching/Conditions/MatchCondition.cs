using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using JAStudio.Core.LanguageServices.JanomeEx.WordExtraction;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Checking;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Grouping;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Rules;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Sharing;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Words;
using JAStudio.Core.SysUtils.Json;

namespace JAStudio.Core.Note.Vocabulary.Matching.Conditions;

/// <summary>
/// A vocab's match-condition (<see cref="VocabNoteMatchingConfiguration.MatchCondition"/>): the condition a word in a sentence<br/>
/// (<see cref="CandidateWordVariant"/>) must meet to match the vocab. It's an "all of" group of conditions on a word (<see cref="WordConditions"/>,<br/>
/// <see cref="AsACondition"/>), which a word meets when it meets each of them. A vocab with none has an empty one (<see cref="None"/>), which every<br/>
/// word meets.
/// </summary>
/// <remarks>
/// The corpus stores it in its vocab's file as JSON (<see cref="ToJson"/>). Each condition is an object whose key says what kind it is, such as<br/>
/// <c>{"allOf": [...]}</c>, <c>{"not": {...}}</c>, <c>{"fact": "singleToken"}</c>, <c>{"precedingToken": {"fact": "godanVerb"}}</c> for a condition on<br/>
/// a subject found from the word, or <c>{"sharedCondition": "FollowsAPastTenseStem"}</c> for a shared-condition (<see cref="ISharedCondition"/>), used<br/>
/// by its name. Reading one (<see cref="FromJson"/>) finds its shared-conditions by name in the corpus's (<see cref="SharedConditions"/>), so they<br/>
/// must be loaded first.
/// </remarks>
/// <remarks>review-naming:matching: MatchCondition, the type of a vocab's match-condition, which was an AllOfGroup of CandidateWordVariant with no type<br/>
/// of its own (Claude, 2026-12-11).</remarks>
public sealed record MatchCondition
{
   static readonly JsonSerializerOptions IndentedJson = new() { WriteIndented = true, Encoder = FullUnicodeJsonEncoder.Instance };

   MatchCondition(AllOfGroup<CandidateWordVariant> asACondition) => AsACondition = asACondition;

   /// <summary>The match-condition of a vocab with none: an empty "all of" group, which every word meets.</summary>
   public static MatchCondition None { get; } = new(ConditionGroup.AllOf<CandidateWordVariant>());

   /// <summary>A match-condition that a word meets when it meets all of <paramref name="conditions"/>.</summary>
   public static MatchCondition AllOf(params Condition<CandidateWordVariant>[] conditions) => new(ConditionGroup.AllOf(conditions));

   /// <summary><paramref name="condition"/>, a condition on a word, as a match-condition: itself when it's an "all of" group, else the only condition in one.</summary>
   /// <exception cref="ArgumentException">When it's a condition on another subject.</exception>
   public static MatchCondition Of(Condition condition) => new(ConditionGroup.AsAnAllOf(condition.AsAConditionOn<CandidateWordVariant>()));

   /// <summary>
   /// The match-condition as the condition it is: an "all of" group of conditions on a word, the root of the tree the tree editor edits<br/>
   /// (<see cref="Editing.EditedMatchCondition"/>).
   /// </summary>
   public AllOfGroup<CandidateWordVariant> AsACondition { get; }

   /// <summary>Its conditions, each of which a word must meet to match its vocab, in the order the tree editor shows them.</summary>
   public IReadOnlyList<Condition<CandidateWordVariant>> Conditions => AsACondition.Conditions;

   /// <summary>Whether it has no conditions, or only empty ones (<see cref="Condition.IsEmpty"/>): every word meets it, as for a vocab with none.</summary>
   public bool IsEmpty => AsACondition.IsEmpty;

   /// <summary>Whether <paramref name="word"/> meets it: a word matches its vocab only when it does.</summary>
   public bool IsMetBy(CandidateWordVariant word) => AsACondition.IsMetBy(word);

   /// <summary>Its conditions that <paramref name="word"/> doesn't meet: why the word doesn't match its vocab, when it doesn't.</summary>
   public IEnumerable<Condition<CandidateWordVariant>> ConditionsNotMetBy(CandidateWordVariant word) => AsACondition.ConditionsNotMetBy(word);

   /// <summary>It checked against <paramref name="word"/>: whether the word meets it, and each of the conditions it holds checked against the word.</summary>
   public CheckedCondition CheckedAgainst(CandidateWordVariant word) => AsACondition.CheckedAgainst(word);

   /// <summary>
   /// Whether one of its conditions is <paramref name="rule"/>'s, meaning the same as the condition the rule stands for (<see cref="MatchingRule.Recognizes"/>),<br/>
   /// as the conditions of the vocab migrated from the rule do. The tags below <see cref="Tagging.Tags.Vocab.Matching.Uses"/> say which vocab hold the rules that take texts.
   /// </summary>
   public bool Holds(MatchingRule rule) => Conditions.Any(rule.Recognizes);

   /// <summary>Whether one of its conditions is <paramref name="rule"/>'s condition while required (<see cref="RequireForbidMatchingRule.WhenRequired"/>).</summary>
   public bool Requires(RequireForbidMatchingRule rule) => Conditions.Any(it => rule.ChoiceOf(it) == RequireForbidChoice.Required);

   /// <summary>
   /// What its conditions add to its vocab's priority (<see cref="VocabNoteMatchingConfiguration.CustomRequirementsWeight"/>): what each rule's weighs, as<br/>
   /// the rule did before match-conditions. Each of its flattened conditions is weighed (<see cref="ConditionGroup{TSubject}.FlattenedConditions"/>), and<br/>
   /// each that means the same as a rule's (<see cref="Condition.MeansTheSameAs"/>) is that rule's, so a shared-condition weighs what its definition weighs.
   /// </summary>
   public int Weight => AsACondition.FlattenedConditions.Sum(condition => MatchingRules.All.Sum(rule => rule.WeightOf(condition)));

   /// <summary>Whether it uses <paramref name="sharedCondition"/> by name (<see cref="Condition.Uses"/>).</summary>
   public bool Uses(ISharedCondition sharedCondition) => AsACondition.Uses(sharedCondition);

   /// <summary>
   /// Whether what it means depends on <paramref name="sharedCondition"/>'s definition (<see cref="Condition.DependsOnTheDefinitionOf"/>): a change to<br/>
   /// that definition can change which words match its vocab then.
   /// </summary>
   public bool DependsOnTheDefinitionOf(ISharedCondition sharedCondition) => AsACondition.DependsOnTheDefinitionOf(sharedCondition);

   /// <summary>
   /// It with <paramref name="sharedCondition"/> used by name wherever its definition is (<see cref="Condition.WithSharedConditionUsed"/>). It means the<br/>
   /// same, so its vocab matches the same words.
   /// </summary>
   public MatchCondition WithSharedConditionUsed(ISharedCondition sharedCondition) => Of(AsACondition.WithSharedConditionUsed(sharedCondition));

   /// <summary>
   /// It with <paramref name="sharedCondition"/>'s definition written out wherever it uses it (<see cref="Condition.WithTheDefinitionWrittenOutOf"/>), as<br/>
   /// when the shared-condition is deleted. It means the same, so its vocab matches the same words.
   /// </summary>
   public MatchCondition WithTheDefinitionWrittenOutOf(ISharedCondition sharedCondition) => Of(AsACondition.WithTheDefinitionWrittenOutOf(sharedCondition));

   /// <summary>The JSON its vocab's file stores it as in the corpus: none when it's empty.</summary>
   public JsonObject? ToJson() => IsEmpty ? null : AsACondition.ToJson();

   /// <summary>
   /// The match-condition <paramref name="json"/> holds, as <see cref="ToJson"/> writes it: <see cref="None"/> when it's null. A condition other than an<br/>
   /// "all of" group is made the only condition in one (<see cref="Of"/>). Its shared-conditions are found by name in <paramref name="sharedConditions"/>.
   /// </summary>
   /// <exception cref="FormatException">When <paramref name="json"/> isn't a condition on a word, or uses a shared-condition there's none of.</exception>
   public static MatchCondition FromJson(JsonObject? json, SharedConditions sharedConditions) =>
      json is null ? None : Of(WordConditions.Level.ConditionFrom(json, sharedConditions));

   /// <summary>It as indented JSON text, as a person edits it as a whole: empty when it's empty.</summary>
   public string ToJsonText() => ToJson()?.ToJsonString(IndentedJson) ?? "";

   /// <summary>
   /// The match-condition the JSON text <paramref name="text"/> holds, as <see cref="ToJsonText"/> writes it: <see cref="None"/> when it's empty. Its<br/>
   /// shared-conditions are found by name in <paramref name="sharedConditions"/>.
   /// </summary>
   /// <exception cref="FormatException">When it isn't a condition on a word, or uses a shared-condition there's none of.</exception>
   public static MatchCondition FromJsonText(string text, SharedConditions sharedConditions) =>
      FromJson(string.IsNullOrWhiteSpace(text) ? null : JsonObjectIn(text), sharedConditions);

   /// <exception cref="FormatException">When <paramref name="text"/> isn't a JSON object, such as text that isn't JSON at all.</exception>
   static JsonObject JsonObjectIn(string text)
   {
      try
      {
         return JsonNode.Parse(text) as JsonObject ?? throw new FormatException($"{WhatAMatchConditionIs}: {text}");
      }
      catch(JsonException exception)
      {
         throw new FormatException($"{WhatAMatchConditionIs}, and this isn't JSON ({exception.Message}): {text}", exception);
      }
   }

   internal const string WhatAMatchConditionIs = """A match-condition is a JSON object, as the corpus stores it, such as {"allOf": [{"fact": "matchedByItsSurface"}]}""";

   /// <summary>It as code on one line, such as <c>AllOf(IsASingleToken, PrecedingToken.IsAGodanVerb)</c> (<see cref="Condition.ToString"/>).</summary>
   public override string ToString() => AsACondition.ToString();
}
