using System.ComponentModel;
using System.Diagnostics;
using JAStudio.Core.Note.Collection;
using JAStudio.Mcp.Corpus;
using JAStudio.Mcp.Tools.Corpus;
using ModelContextProtocol.Server;

namespace JAStudio.Mcp.Tools.Saving;

/// <summary>The tools that write the notes to the corpus checkout as JAStudio stores them.</summary>
[McpServerToolType]
public class SaveTools
{
   readonly JPCollection _collection;
   readonly CorpusCheckout _corpusCheckout;

   public SaveTools(JPCollection collection, CorpusCheckout corpusCheckout)
   {
      _collection = collection;
      _corpusCheckout = corpusCheckout;
   }

   [McpServerTool(Name = "save_every_note", Destructive = false, Idempotent = true)]
   [Description("""
                Writes every note to the corpus checkout as JAStudio stores it now, changed or not, which JAStudio otherwise never does: it writes a
                note's file only when the note changes. So it shows what loading and saving does to the notes' files, as after a change to how
                notes are stored, or a migration of them: run it on a clean checkout, and the notes whose files changed are those JAStudio would
                write differently from how their files are now, which list_changed_notes and diff_the_changed_notes then show. Reports how many
                notes it wrote, how long it took, and the notes whose files now differ from the checkout's git HEAD. Meant for the headless
                JAStudio's own worktree of the corpus repository. In a checkout of a commit before ef73193f2fa, where some files have no
                $version, each of those gets its note's, which changes the file but not the note.
                """)]
   public EveryNoteSaved SaveEveryNote(
      [Description("The most changed notes of each type to list. Every changed note is counted either way.")] int maxNotesListedPerType = CorpusTools.NotesListedPerTypeByDefault)
   {
      var stopwatch = Stopwatch.StartNew();
      _collection.WriteEveryNoteAnew();
      var secondsTaken = stopwatch.Elapsed.TotalSeconds;

      return new EveryNoteSaved(_collection.Vocab.All().Count + _collection.Kanji.All().Count + _collection.Sentences.All().Count,
                                secondsTaken,
                                ChangedNotes.In(_collection, _corpusCheckout.IdsOfTheNotesWhoseFilesDifferFromHead(), maxNotesListedPerType));
   }
}
