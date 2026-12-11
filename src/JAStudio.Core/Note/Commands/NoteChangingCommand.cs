using System;

namespace JAStudio.Core.Note.Commands;

/// <summary>A command of a note type's menus that changes a note, and takes no text, such as accepting a vocab's meaning.</summary>
public sealed class NoteChangingCommand<TNote> : INoteCommand<TNote> where TNote : JPNote
{
   readonly Action<TNote> _run;
   readonly Func<TNote, string?> _whyItCannotRun;

   /// <param name="name">The command's <see cref="INoteCommand{TNote}.Name"/>.</param>
   /// <param name="label">What the note's menu shows for the command.</param>
   /// <param name="run">Runs the command on a note.</param>
   /// <param name="whyItCannotRun">Why the command can't run on a note, or null when it can: see <see cref="WhyItCannotRun"/>. None when it always can.</param>
   public NoteChangingCommand(string name, string label, Action<TNote> run, Func<TNote, string?>? whyItCannotRun = null)
   {
      Name = name;
      Label = label;
      _run = run;
      _whyItCannotRun = whyItCannotRun ?? (_ => null);
   }

   public string Name { get; }
   public string Label { get; }
   public string? TextTaken => null;
   public bool CreatesAVocab => false;

   /// <summary>Why the command can't run on <paramref name="note"/> now, such as accepting a vocab's meaning when it has an answer of its own; null when it can.</summary>
   public string? WhyItCannotRun(TNote note) => _whyItCannotRun(note);

   /// <summary>Runs the command on <paramref name="note"/>, as an edit of it (<see cref="EditingANote"/>), which saves the note. It must be able to run (<see cref="WhyItCannotRun"/>).</summary>
   public void Run(TNote note)
   {
      this.AssertItCanRun(WhyItCannotRun(note));
      note.Edit(_run);
   }

   public string? WhyItCannotRunOn(TNote note, string? text)
   {
      this.AssertGivenNoText(text);
      return WhyItCannotRun(note);
   }

   public void RunOn(TNote note, string? text)
   {
      this.AssertGivenNoText(text);
      Run(note);
   }

   public override string ToString() => Name;
}
