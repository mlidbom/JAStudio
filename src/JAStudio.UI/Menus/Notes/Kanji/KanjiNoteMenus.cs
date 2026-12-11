using System.Collections.Generic;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Collection;
using JAStudio.UI.Menus.UIAgnosticMenuStructure;
using JAStudio.UI.Utils;
using JAStudio.UI.Views.Workspace;

namespace JAStudio.UI.Menus.Notes.Kanji;

class KanjiNoteMenus
{
   readonly Core.TemporaryServiceLocator _services;

   public KanjiNoteMenus(Core.TemporaryServiceLocator services) => _services = services;

   JPCollection Collection => _services.CoreApp.Collection;

   public SpecMenuItem BuildNoteActionsMenuSpec(string title, KanjiNote kanji)
   {
      var items = new List<SpecMenuItem>
                  {
                     SpecMenuItem.Submenu(ShortcutFinger.Home1("Open"),
                                          new List<SpecMenuItem>
                                          {
                                             NoteListMenuItem.Showing(ShortcutFinger.Home1("Primary Vocabs"), $"Primary vocab of {kanji.QuestionText}", kanji.PrimaryVocab.Notes),
                                             NoteListMenuItem.Showing(ShortcutFinger.Home2("Vocabs"), $"Vocab with {kanji.QuestionText}", kanji.GetVocabNotes),
                                             NoteListMenuItem.Showing(ShortcutFinger.Home3("Radicals"), $"Radicals of {kanji.QuestionText}", kanji.Radicals.Notes),
                                             NoteListMenuItem.Showing(ShortcutFinger.Home4("Kanji"), $"Kanji with the radical {kanji.QuestionText}", () => Collection.Kanji.WithRadical(kanji.QuestionText)),
                                             NoteListMenuItem.Showing(ShortcutFinger.Home5("Sentences"), $"Sentences with {kanji.QuestionText}", () => Collection.Sentences.SentencesWithSubstring(kanji.QuestionText))
                                          }),
                     SpecMenuItem.Command(ShortcutFinger.Home2("Edit"), () => WorkspaceWindow.EditNote(kanji)),
                     SpecMenuItem.Command(ShortcutFinger.Home3("Reset Primary Vocabs"), kanji.PrimaryVocab.Clear)
                  };

      if(KanjiCommands.AcceptMeaning.WhyItCannotRun(kanji) is null)
      {
         items.Add(NoteCommandMenuItem.Running(ShortcutFinger.Up1, KanjiCommands.AcceptMeaning, kanji));
      }

      items.Add(NoteCommandMenuItem.Running(ShortcutFinger.Up3, KanjiCommands.BootstrapMnemonicFromRadicals, kanji));
      items.Add(SpecMenuItem.Command(ShortcutFinger.Up4("Reset mnemonic"), () => kanji.Edit(it => it.SetMnemonic(string.Empty))));

      return SpecMenuItem.Submenu(title, items);
   }

   public static SpecMenuItem BuildViewMenuSpec(string title) => SpecMenuItem.Submenu(title, new List<SpecMenuItem>());
}
