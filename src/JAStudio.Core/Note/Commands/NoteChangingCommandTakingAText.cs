using System;

namespace JAStudio.Core.Note.Commands;

/// <summary>A command of a note type's menus that changes a note with a text, such as adding a kanji with a similar meaning to a kanji's.</summary>
public sealed class NoteChangingCommandTakingAText<TNote> : INoteCommand<TNote> where TNote : JPNote
{
   readonly Action<TNote, string> _run;
   readonly Func<TNote, string, string?> _whyItCannotRun;

   /// <param name="name">The command's <see cref="INoteCommand{TNote}.Name"/>.</param>
   /// <param name="label">What the note's menu shows for the command.</param>
   /// <param name="textTaken">What the text the command takes is, such as "the kanji with a similar meaning".</param>
   /// <param name="run">Runs the command on a note, with a text.</param>
   /// <param name="whyItCannotRun">
   /// Why the command can't run on a note with a text, or null when it can: see <see cref="WhyItCannotRun"/>. None when it always can.
   /// </param>
   public NoteChangingCommandTakingAText(string name, string label, string textTaken, Action<TNote, string> run, Func<TNote, string, string?>? whyItCannotRun = null)
   {
      Name = name;
      Label = label;
      TextTaken = textTaken;
      _run = run;
      _whyItCannotRun = whyItCannotRun ?? ((_, _) => null);
   }

   public string Name { get; }
   public string Label { get; }
   public string TextTaken { get; }
   public bool CreatesAVocab => false;

   /// <summary>
   /// Why the command can't run on <paramref name="note"/> with <paramref name="text"/>, such as splitting a sentence's question at a text it doesn't hold;<br/>
   /// null when it can.
   /// </summary>
   public string? WhyItCannotRun(TNote note, string text) => _whyItCannotRun(note, text);

   /// <summary>
   /// Runs the command on <paramref name="note"/> with <paramref name="text"/>, as an edit of it (<see cref="EditingANote"/>), which saves the note. It must be<br/>
   /// able to run (<see cref="WhyItCannotRun"/>).
   /// </summary>
   public void Run(TNote note, string text)
   {
      this.AssertItCanRun(WhyItCannotRun(note, text));
      note.Edit(it => _run(it, text));
   }

   public string? WhyItCannotRunOn(TNote note, string? text)
   {
      this.AssertGivenAText(text);
      return WhyItCannotRun(note, text);
   }

   public void RunOn(TNote note, string? text)
   {
      this.AssertGivenAText(text);
      Run(note, text);
   }

   public override string ToString() => Name;
}
