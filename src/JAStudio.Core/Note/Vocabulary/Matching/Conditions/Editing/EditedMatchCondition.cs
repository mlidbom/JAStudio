using System;
using System.Collections.Generic;
using JAStudio.Core.LanguageServices.JanomeEx.WordExtraction;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Checking;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Code;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Sharing;
using JAStudio.Core.Note.Vocabulary.Matching.Conditions.Words;

namespace JAStudio.Core.Note.Vocabulary.Matching.Conditions.Editing;

/// <summary>
/// A vocab's match-condition (<see cref="MatchCondition"/>) as the tree editor in its match-condition window edits it: the match-condition is an<br/>
/// "all of" group on a word already (<see cref="MatchCondition.AsACondition"/>), so the tree is the match-condition, and each change is stored in the<br/>
/// vocab, which saves it.
/// </summary>
public sealed class EditedMatchCondition : IEditedCondition
{
   readonly Func<VocabNote> _currentVocab;

   /// <param name="currentVocab">Finds the vocab being edited, as the collection holds it now.</param>
   public EditedMatchCondition(Func<VocabNote> currentVocab) => _currentVocab = currentVocab;

   public IConditionLevel Level => WordConditions.Level;

   public Condition Stored => MatchingConfiguration.MatchCondition.AsACondition;

   public void Store(Condition tree) => _currentVocab().Edit(it => it.MatchingConfiguration.SetMatchCondition(MatchCondition.Of(tree)));

   public IReadOnlyList<CodeLine> LinesOf(Condition tree) => ConditionCode.LinesOfAMatchCondition(MatchCondition.Of(tree));

   /// <summary>
   /// <paramref name="tree"/>, a tree as the editor built it, checked against <paramref name="word"/>, a word in a sentence: which of its conditions the<br/>
   /// word meets, the root's as matching tests the <see cref="MatchCondition"/>.
   /// </summary>
   public static CheckedCondition CheckedAgainst(Condition tree, CandidateWordVariant word) => MatchCondition.Of(tree).CheckedAgainst(word);

   /// <summary>Every shared-condition on <paramref name="level"/>'s subject: a match-condition can use any.</summary>
   public IReadOnlyList<ISharedCondition> SharedConditionsOfferedOn(IConditionLevel level) => _currentVocab().Services.SharedConditions.On(level);

   VocabNoteMatchingConfiguration MatchingConfiguration => _currentVocab().MatchingConfiguration;
}
