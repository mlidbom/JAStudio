using System.Diagnostics.CodeAnalysis;
using Compze.Internals.Contracts;

namespace JAStudio.Core.Note.Commands;

/// <summary>
/// What a note command asserts before it runs: that it's given a text if it takes one (<see cref="INoteCommand{TNote}.TextTaken"/>), and none if it<br/>
/// doesn't, and that it can run (<see cref="INoteCommand{TNote}.WhyItCannotRunOn"/>). Running one otherwise fails, saying why, and changes nothing.
/// </summary>
static class NoteCommandPreconditions
{
   extension<TNote>(INoteCommand<TNote> @this) where TNote : JPNote
   {
      /// <summary>Fails unless <paramref name="text"/> is null, for a command that takes no text.</summary>
      public void AssertGivenNoText(string? text) =>
         Contract.Argument.Assert(text is null, () => $"The command {@this.Name} takes no text.");

      /// <summary>Fails unless <paramref name="text"/> is given, for a command that takes a text, saying what text it takes.</summary>
      public void AssertGivenAText([NotNull] string? text) =>
         Contract.Argument.Assert(text is not null, () => $"The command {@this.Name} takes a text: {@this.TextTaken}.");

      /// <summary>Fails, saying <paramref name="whyItCannot"/>, unless it's null: it is when the command can run.</summary>
      public void AssertItCanRun(string? whyItCannot) =>
         Contract.State.Assert(whyItCannot is null, () => $"The command {@this.Name} can't run: {whyItCannot}");
   }
}
