using System;
using System.Collections.Generic;
using System.Linq;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Commands;

namespace JAStudio.Mcp.Tools.Editing.Commands;

/// <summary>
/// One of a note's <see cref="INoteCommand{TNote}"/>s, together with the note: the command run on that note, whatever its type.<br/>
/// What <see cref="NoteCommandTools"/> lists and runs.
/// </summary>
public sealed class CommandOfANote
{
   readonly Func<string?, string?> _whyItCannotRunWith;
   readonly Action<string?> _run;

   CommandOfANote(string name, string label, string? textTaken, bool createsAVocab, Func<string?, string?> whyItCannotRunWith, Action<string?> run)
   {
      Name = name;
      Label = label;
      TextTaken = textTaken;
      CreatesAVocab = createsAVocab;
      _whyItCannotRunWith = whyItCannotRunWith;
      _run = run;
   }

   /// <summary>Each of <paramref name="commands"/> on <paramref name="note"/>.</summary>
   public static IReadOnlyList<CommandOfANote> EachOf<TNote>(IEnumerable<INoteCommand<TNote>> commands, INoteReference<TNote> note) where TNote : JPNote =>
      [.. commands.Select(it => new CommandOfANote(it.Name, it.Label, it.TextTaken, it.CreatesAVocab, text => it.WhyItCannotRunOn(note.Current, text), text => it.RunOn(note.Current, text)))];

   /// <summary>See <see cref="INoteCommand{TNote}.Name"/>.</summary>
   public string Name { get; }

   /// <summary>See <see cref="INoteCommand{TNote}.Label"/>.</summary>
   public string Label { get; }

   /// <summary>See <see cref="INoteCommand{TNote}.TextTaken"/>.</summary>
   public string? TextTaken { get; }

   /// <summary>See <see cref="INoteCommand{TNote}.CreatesAVocab"/>.</summary>
   public bool CreatesAVocab { get; }

   /// <summary>
   /// Why the command can't run on the note now, or null when it can: see <see cref="INoteCommand{TNote}.WhyItCannotRunOn"/>. Null for a command that<br/>
   /// takes a text: the text decides, as <see cref="WhyItCannotRunWith"/> says once it's given.
   /// </summary>
   public string? WhyItCannotRunNow => TextTaken is null ? _whyItCannotRunWith(null) : null;

   /// <summary>Why the command can't run on the note with <paramref name="text"/>, given as <see cref="Run"/> takes it, or null when it can.</summary>
   public string? WhyItCannotRunWith(string? text) => _whyItCannotRunWith(text);

   /// <summary>Runs the command on the note, with <paramref name="text"/>: see <see cref="INoteCommand{TNote}.RunOn"/>.</summary>
   public void Run(string? text) => _run(text);
}
