using System.Linq;
using Compze.Internals.Contracts.Exceptions;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.LanguageServices.Parsing.Tokenizing;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Code;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Editing;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Grouping;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Sharing;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Tokens;
using static Compze.Must.MustActions;
using static JAStudio.Core.Note.Vocabulary.Matching.Conditions.Words.WordConditions;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs.Matching;

/// <summary>
/// The shared-conditions of <see cref="When_sharing_a_condition"/>, <c>Token.IsAVerb</c> and <c>Word.FollowsAVerb</c>, which uses it, and a third,<br/>
/// <c>Token.IsNotAVerb</c>, <c>!IsAVerb</c>. A shared-condition's definition is edited in the tree editor as an <see cref="EditedDefinition"/>.
/// </summary>
public class When_editing_a_shared_conditions_definition : When_sharing_a_condition
{
   protected SharedCondition<AnalysisToken> IsNotAVerb { get; }
   protected EditedDefinition EditedDefinitionOfIsAVerb { get; }

   public When_editing_a_shared_conditions_definition()
   {
      IsNotAVerb = SharedConditions.Define(TokenConditions.Level, "IsNotAVerb", ConditionGroup.Not(IsAVerb));
      EditedDefinitionOfIsAVerb = new EditedDefinition(IsAVerb, SharedConditions);
   }

   [XF] public void the_tree_is_an_all_of_holding_the_definition_when_the_definition_is_no_all_of() =>
      EditedDefinitionOfIsAVerb.Stored.Must().Be(ConditionGroup.AllOf(ConditionGroup.AnyOf(TokenConditions.IsAGodanVerb, TokenConditions.IsAnIchidanVerb)));

   [XF] public void the_tree_is_on_the_shared_conditions_subject() => EditedDefinitionOfIsAVerb.Level.Must().Be(TokenConditions.Level);

   [XF] public void the_trees_root_line_is_a_comment_heading_saying_what_meets_the_shared_condition() =>
      ConditionCode.AsText([.. EditedDefinitionOfIsAVerb.LinesOf(EditedDefinitionOfIsAVerb.Stored).Take(1)]).Must().Be("// A token meets Token.IsAVerb when each of these holds:");

   [XF] public void neither_the_shared_condition_itself_nor_one_defined_through_it_is_offered_in_its_definition() =>
      FullNamesOf(EditedDefinitionOfIsAVerb.SharedConditionsOfferedOn(TokenConditions.Level)).Must().HaveCount(0);

   [XF] public void the_shared_conditions_on_its_subject_are_offered_in_the_definition_of_one_they_are_not_defined_through() =>
      FullNamesOf(new EditedDefinition(FollowsAVerb, SharedConditions).SharedConditionsOfferedOn(TokenConditions.Level)).Must().SequenceEqual(["Token.IsAVerb", "Token.IsNotAVerb"]);

   [XF] public void redefining_it_as_its_own_negation_throws_since_it_would_use_itself() =>
      Invoking(() => SharedConditions.Redefine(IsAVerb, ConditionGroup.Not(IsAVerb))).Must().Throw<ArgumentAssertionFailedException>();

   [XF] public void redefining_it_as_a_shared_condition_defined_through_it_throws_since_it_would_use_itself() =>
      Invoking(() => SharedConditions.Redefine(IsAVerb, IsNotAVerb)).Must().Throw<ArgumentAssertionFailedException>();

   public class after_storing_a_tree_of_one_condition : When_editing_a_shared_conditions_definition
   {
      public after_storing_a_tree_of_one_condition() => EditedDefinitionOfIsAVerb.Store(ConditionGroup.AllOf(TokenConditions.IsAGodanVerb));

      [XF] public void the_definition_is_that_condition() => IsAVerb.Definition.ToString().Must().Be("IsAGodanVerb");

      [XF] public void the_tree_is_an_all_of_holding_it() => EditedDefinitionOfIsAVerb.Stored.Must().Be(ConditionGroup.AllOf(TokenConditions.IsAGodanVerb));

      public class and_reloading_the_collection : after_storing_a_tree_of_one_condition
      {
         public and_reloading_the_collection() => GetService<JPCollection>().ReloadFromBackend();

         [XF] public void the_definition_is_read_back_from_its_file() =>
            SharedConditions.All.Select(it => $"{it.FullName} = {it.Definition}").Must().Contain("Token.IsAVerb = IsAGodanVerb");
      }
   }

   public class after_storing_a_tree_of_one_all_of_group : When_editing_a_shared_conditions_definition
   {
      public after_storing_a_tree_of_one_all_of_group() => EditedDefinitionOfIsAVerb.Store(ConditionGroup.AllOf(ConditionGroup.AllOf(TokenConditions.IsAGodanVerb)));

      [XF] public void the_tree_is_as_stored_with_the_group_in_it() => EditedDefinitionOfIsAVerb.Stored.ToString().Must().Be("AllOf(AllOf(IsAGodanVerb))");
   }

   public class after_storing_a_tree_of_two_conditions : When_editing_a_shared_conditions_definition
   {
      public after_storing_a_tree_of_two_conditions() => EditedDefinitionOfIsAVerb.Store(ConditionGroup.AllOf(TokenConditions.IsAGodanVerb, TokenConditions.Exists));

      [XF] public void the_definition_is_the_tree() => IsAVerb.Definition.ToString().Must().Be("AllOf(IsAGodanVerb, Exists)");
   }

   public class with_a_vocab_using_FollowsAVerb_and_one_using_no_shared_condition : When_editing_a_shared_conditions_definition
   {
      public with_a_vocab_using_FollowsAVerb_and_one_using_no_shared_condition()
      {
         CreateVocab("ます", "polite ending", "ます").Edit(it => it.MatchingConfiguration.SetMatchCondition(MatchCondition.AllOf(FollowsAVerb)));
         CreateVocab("です", "polite copula", "です").Edit(it => it.MatchingConfiguration.SetMatchCondition(MatchCondition.AllOf(PrecedingToken.Meets(TokenConditions.IsAGodanVerb))));
      }

      [XF] public void the_vocab_whose_match_condition_depends_on_IsAVerbs_definition_is_the_one_using_FollowsAVerb() =>
         GetService<JPCollection>().Vocab.WhoseMatchConditionsDependOnTheDefinitionOf(IsAVerb).Select(it => it.QuestionText).Must().SequenceEqual(["ます"]);

      [XF] public void no_vocabs_match_condition_depends_on_IsNotAVerbs_definition() =>
         GetService<JPCollection>().Vocab.WhoseMatchConditionsDependOnTheDefinitionOf(IsNotAVerb).Select(it => it.QuestionText).Must().HaveCount(0);
   }
}
