using System;
using System.ComponentModel;
using Compze.Abstractions;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.SysUtils;
using JAStudio.Mcp.Tools.Notes;
using ModelContextProtocol.Server;

namespace JAStudio.Mcp.Tools.Editing;

/// <summary>
/// The tools that do what the context menu's "Universal note actions" do to a note of any type: suspend all its cards, unsuspend them, and delete<br/>
/// the note. Each changes the note's Anki note too, so they work only in the standalone JAStudio, while Anki runs with a profile open: the<br/>
/// headless one refuses them.
/// </summary>
[McpServerToolType]
public class UniversalNoteActionTools
{
   readonly JPCollection _collection;

   public UniversalNoteActionTools(JPCollection collection) => _collection = collection;

   [McpServerTool(Name = "suspend_all_cards_of_a_note", Idempotent = true)]
   [Description("""
                Suspends all the cards of a note in Anki, as the context menu's "Suspend all cards" does, so they're no longer studied. Only in the
                standalone JAStudio, while Anki runs with a profile open: the headless one has no Anki and refuses. Reports the
                note, with whether it has active and suspended cards now.
                """)]
   public NoteCards SuspendAllCardsOfANote([Description("The note's id, as search_notes lists it.")] string noteId)
   {
      var note = NoteWithTheId(noteId);
      note.SuspendAllCards();
      return NoteCards.Of(note);
   }

   [McpServerTool(Name = "unsuspend_all_cards_of_a_note", Idempotent = true)]
   [Description("""
                Unsuspends all the cards of a note in Anki, as the context menu's "Unsuspend all cards" does, so they're studied again. Only in the
                standalone JAStudio, while Anki runs with a profile open: the headless one has no Anki and refuses. Reports the
                note, with whether it has active and suspended cards now.
                """)]
   public NoteCards UnsuspendAllCardsOfANote([Description("The note's id, as search_notes lists it.")] string noteId)
   {
      var note = NoteWithTheId(noteId);
      note.UnsuspendAllCards();
      return NoteCards.Of(note);
   }

   [McpServerTool(Name = "delete_a_note", Destructive = true)]
   [Description("""
                Deletes a note from JAStudio, as the context menu's "Delete note" does: from the collection and the corpus checkout, with the media
                no other note uses. It touches only JAStudio: the note's Anki note, if it has one, stays, with its cards and their review history,
                and the next sync with Anki lists it among the study-notes whose note is gone, which a person deletes in the Studying window. Check
                that it's the note meant before deleting it. Reports the note deleted.
                """)]
   public NoteSummary DeleteANote([Description("The note's id, as search_notes lists it.")] string noteId)
   {
      var note = NoteWithTheId(noteId);
      var deleted = NoteSummary.Of(note);
      _collection.Delete(note);
      return deleted;
   }

   JPNote NoteWithTheId(string noteId) => _collection.NoteFromNoteId(EntityId.Parse(noteId)) ?? throw new ArgumentException($"No note has the id {noteId}.", nameof(noteId));
}
