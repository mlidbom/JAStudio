using Compze.Abstractions;

namespace JAStudio.Core.Note;

/// <summary>
/// A note's reference, which code that keeps a note across edits holds: on each read, the note with its id as the collection holds it now, never<br/>
/// the note as it was when the code got it. <see cref="ReferringToANote.Reference{TNote}"/> makes one.
/// </summary>
/// <typeparam name="TNote">
/// What the note is known as: its class, such as <see cref="Vocabulary.VocabNote"/>, or what it is to the code that holds it, such as<br/>
/// <see cref="IHasTextToSpeechAudio"/>.
/// </typeparam>
/// <remarks>
/// JAStudio's own, not Compze's <c>ITaggregateReference</c>, which only Compze's taggregate stores implement: JAStudio's reads the note through the<br/>
/// collection (<see cref="NoteReference{TNote}"/>).
/// </remarks>
public interface INoteReference<out TNote>
{
   /// <summary>The id of the note it refers to.</summary>
   EntityId Id { get; }

   /// <summary>The note as the collection holds it now, inside a unit of work as it has changed it. Fails once the collection no longer holds it.</summary>
   TNote Current { get; }
}
