using System;
using System.ComponentModel;
using System.Linq;
using JAStudio.Core.Note.Collection;
using JAStudio.Mcp.Tools.Editing.Commands;
using JAStudio.Mcp.Tools.Notes;
using ModelContextProtocol.Server;

namespace JAStudio.Mcp.Tools.Editing;

/// <summary>
/// The tools that run the commands of a note's menus on the note, as the menus do (<see cref="EditableNote.Commands"/>): what a person does to a note<br/>
/// from its menus other than editing a field, such as accepting a vocab's meaning or creating its て-form.
/// </summary>
[McpServerToolType]
public class NoteCommandTools
{
   readonly JPCollection _collection;

   public NoteCommandTools(JPCollection collection) => _collection = collection;

   [McpServerTool(Name = "get_the_commands_of_a_note", ReadOnly = true, Idempotent = true)]
   [Description("""
                Lists the commands of a note's menus that run_a_command_on_a_note runs: what a person does to the note from its menus, other than
                editing a field, which edit_a_note does. Such as accepting a vocab's meaning, generating its answer, creating a vocab from it, its
                する-verb, its て-form or one with a text suffixed onto its い-stem, splitting a word of a sentence with a word-break tag, or marking
                a sentence as a parsing case and accepting what it parses to. Each with
                its name, the label its menu shows, what text it takes, if any, whether it creates a vocab rather than changing the note, and why it
                can't run on the note now, if it can't, such as accepting the meaning of a vocab that has an answer of its own: its menu item is
                greyed or left out then. For a command that takes a text, the text decides, which run_a_command_on_a_note checks.
                """)]
   public NoteCommandsReported GetTheCommandsOfANote([Description("The note's id, as search_notes lists it.")] string noteId) =>
      NoteCommandsReported.Of(EditableNote.WithTheId(noteId, _collection));

   [McpServerTool(Name = "run_a_command_on_a_note", Destructive = true)]
   [Description("""
                Runs a command of a note's menus on the note, as the menu does, named as get_the_commands_of_a_note lists them, with the text it
                takes, if any. It refuses a command that can't run on the note, or not with that text, saying why, as get_the_commands_of_a_note
                lists for the note, and changes nothing: such as splitting a sentence at a text its question doesn't hold.
                A command that changes the note saves it to the corpus checkout, as any edit does, and its study-note in Anki is
                written at the next sync with Anki, as sync_with_anki runs one; one that creates a vocab adds the vocab to the collection the same
                way, as the menu does.
                Like the menu, it neither reparses sentences nor updates the note's generated data. Reports each field of the note that the command
                changed, before and after, and each vocab it added to the collection: the one it's for creating, if any, and any it created
                besides, such as autogenerating a vocab's compound parts does for each part that has none. A sentence reports its parsing case
                as a field too, ParsingCase: null when it isn't one, or else how it compares with what it expects, its outcome and how many
                differences, which list_the_parsing_cases lists.
                """)]
   public NoteCommandRun RunACommandOnANote(
      [Description("The note's id, as search_notes lists it.")] string noteId,
      [Description("The command's name, as get_the_commands_of_a_note lists it, such as \"acceptMeaning\" or \"createTeForm\".")] string command,
      [Description("The text the command takes, if it takes one, such as the form to clone a vocab to. None for a command that takes no text.")] string? text = null)
   {
      var note = EditableNote.WithTheId(noteId, _collection);
      var commandOfTheNote = note.CommandNamed(command);
      if(commandOfTheNote.WhyItCannotRunWith(text) is {} whyItCannot)
         throw new ArgumentException($"The command {commandOfTheNote.Name} can't run on {note.Note.QuestionText}{(text is null ? "" : $" with '{text}'")}: {whyItCannot}", nameof(command));
      var valuesBefore = NoteFieldValues.Of(note);
      var vocabBefore = _collection.Vocab.All().ToHashSet();

      commandOfTheNote.Run(text);

      return new NoteCommandRun(note.Note.QuestionText,
                                commandOfTheNote.Name,
                                valuesBefore.ChangesTo(NoteFieldValues.Of(note)),
                                [.. _collection.Vocab.All().Where(it => !vocabBefore.Contains(it)).Select(NoteSummary.Of)]);
   }
}
