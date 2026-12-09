using System;
using System.Collections.Generic;
using System.Linq;
using Compze.Internals.SystemCE;
using JAStudio.Core.LanguageServices.JanomeEx.WordExtraction;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Sentences;
using JAStudio.UI.Menus.UIAgnosticMenuStructure;
using JAStudio.UI.Utils;

namespace JAStudio.UI.Menus.Notes.Sentence;

/// <summary>
/// Sentence string menu builder - builds context menus for selected text within sentence notes.
/// Corresponds to notes/sentence/string_menu.py in Python.
/// </summary>
static class SentenceStringMenus
{
   public static SpecMenuItem BuildStringMenuSpec(string title, SentenceNote sentence, string menuString) =>
      SpecMenuItem.Submenu(title,
                           new List<SpecMenuItem>
                           {
                              BuildAddMenuSpec(ShortcutFinger.Home1("Add"), sentence, menuString),
                              BuildRemoveMenuSpec(ShortcutFinger.Home2("Remove"), sentence, menuString),
                              BuildSplitWithWordBreakTagSpec(ShortcutFinger.Home3, sentence, menuString)
                           }
      );

   static SpecMenuItem BuildAddMenuSpec(string title, SentenceNote sentence, string menuString)
   {
      void AddAddWordExclusionAction(List<SpecMenuItem> items, string exclusionTypeTitle, Func<SentenceNote, WordExclusionSet> exclusionSetOf)
      {
         var menuStringAsWordExclusion = WordExclusion.Global(menuString);
         var analysis = sentence.CreateAnalysis();
         var displayMatches = analysis.DisplayMatches;
         var matchesExcludedByMenuString = displayMatches
                                          .Where(match => menuStringAsWordExclusion.ExcludesFormAtIndex(match.ParsedForm, match.StartIndex))
                                          .ToList();

         if(matchesExcludedByMenuString.Any())
         {
            if(matchesExcludedByMenuString.Count == 1)
            {
               var match = matchesExcludedByMenuString[0];
               items.Add(SpecMenuItem.Command(exclusionTypeTitle,
                                                () => sentence.Edit(it => exclusionSetOf(it).Add(match.ToExclusion()))
                         ));
            } else
            {
               var subItems = new List<SpecMenuItem>();
               for(var i = 0; i < matchesExcludedByMenuString.Count; i++)
               {
                  var match = matchesExcludedByMenuString[i];
                  var index = i; // Capture for lambda
                  subItems.Add(SpecMenuItem.Command(ShortcutFinger.FingerByPriorityOrder(index, $"{match.StartIndex}: {match.ParsedForm}"), () => sentence.Edit(it => exclusionSetOf(it).Add(match.ToExclusion()))));
               }

               items.Add(SpecMenuItem.Submenu(exclusionTypeTitle, subItems));
            }
         } else
         {
            items.Add(SpecMenuItem.Command(exclusionTypeTitle, () => {}, enabled: false));
         }
      }

      var items = new List<SpecMenuItem>();

      var isAlreadyHighlighted = sentence.Configuration.HighlightedWords.Contains(menuString);
      items.Add(SpecMenuItem.Command(ShortcutFinger.Home1("Highlighted Vocab"), () => sentence.Edit(it => it.Configuration.AddHighlightedWord(menuString)), enabled: !isAlreadyHighlighted));

      AddAddWordExclusionAction(items, ShortcutFinger.Home2("Hidden matches"), it => it.Configuration.HiddenMatches);
      AddAddWordExclusionAction(items, ShortcutFinger.Home3("Incorrect matches"), it => it.Configuration.IncorrectMatches);

      return SpecMenuItem.Submenu(title, items);
   }

   static SpecMenuItem BuildRemoveMenuSpec(string title, SentenceNote sentence, string menuString)
   {
      void AddRemoveWordExclusionAction(string exclusionTypeTitle, List<SpecMenuItem> items, Func<SentenceNote, WordExclusionSet> exclusionSetOf)
      {
         var menuStringAsWordExclusion = WordExclusion.Global(menuString);
         var currentExclusions = exclusionSetOf(sentence).Get().ToList();
         var coveredExistingExclusions = currentExclusions
                                        .Where(excl => menuStringAsWordExclusion.ExcludesAllWordsExcludedBy(excl))
                                        .ToList();

         if(coveredExistingExclusions.Any())
         {
            if(coveredExistingExclusions.Count == 1)
            {
               items.Add(SpecMenuItem.Command(exclusionTypeTitle, () => sentence.Edit(it => exclusionSetOf(it).RemoveString(menuString))));
            } else
            {
               var subItems = new List<SpecMenuItem>();
               for(var i = 0; i < coveredExistingExclusions.Count; i++)
               {
                  var exclusion = coveredExistingExclusions[i];
                  var index = i; // Capture for lambda
                  subItems.Add(SpecMenuItem.Command(ShortcutFinger.FingerByPriorityOrder(index, $"{exclusion.Index}:{exclusion.Word}"), () => sentence.Edit(it => exclusionSetOf(it).Remove(exclusion))));
               }

               items.Add(SpecMenuItem.Submenu(exclusionTypeTitle, subItems));
            }
         } else
         {
            items.Add(SpecMenuItem.Command(exclusionTypeTitle, () => {}, enabled: false));
         }
      }

      var items = new List<SpecMenuItem>();

      var isHighlighted = sentence.Configuration.HighlightedWords.Contains(menuString);
      items.Add(SpecMenuItem.Command(ShortcutFinger.Home1("Highlighted vocab"), () => sentence.Edit(it => it.Configuration.RemoveHighlightedWord(menuString)), enabled: isHighlighted));

      AddRemoveWordExclusionAction(ShortcutFinger.Home2("Hidden matches"), items, it => it.Configuration.HiddenMatches);
      AddRemoveWordExclusionAction(ShortcutFinger.Home3("Incorrect matches"), items, it => it.Configuration.IncorrectMatches);

      return SpecMenuItem.Submenu(title, items);
   }

   static SpecMenuItem BuildSplitWithWordBreakTagSpec(Func<string, string> shortcutFinger, SentenceNote sentence, string menuString) =>
      NoteCommandMenuItem.Running(shortcutFinger, SentenceCommands.SplitWithAWordBreakTag, sentence, menuString, enabled: sentence.Question.WithInvisibleSpace().ContainsOrdinal(menuString));
}
