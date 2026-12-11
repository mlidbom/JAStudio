using System;
using JAStudio.Core.Note.Commands;

namespace JAStudio.Core.Note.Vocabulary.Commands;

/// <summary>
/// A command of a vocab's menus that creates a vocab from it with a text, such as one with the text suffixed onto the vocab's い-stem<br/>
/// (<see cref="VocabCloner"/>).
/// </summary>
public sealed class VocabCreatingCommandTakingAText : INoteCommand<VocabNote>
{
   readonly Func<VocabCloner, string, CreatedOrExistingVocab> _create;
   readonly Func<VocabNote, string, string?> _whyItCannotCreate;

   /// <param name="name">The command's <see cref="INoteCommand{TNote}.Name"/>.</param>
   /// <param name="label">What the vocab's menu shows for the command.</param>
   /// <param name="textTaken">What the text the command takes is, such as "the text to suffix onto the vocab's い-stem".</param>
   /// <param name="create">Creates the vocab with a text, with the <see cref="VocabCloner"/> of the vocab it's created from.</param>
   /// <param name="whyItCannotCreate">
   /// Why the command can't create a vocab from a vocab with a text, or null when it can: see <see cref="WhyItCannotCreateFrom"/>. None when it always can.
   /// </param>
   public VocabCreatingCommandTakingAText(string name, string label, string textTaken, Func<VocabCloner, string, CreatedOrExistingVocab> create,
                                          Func<VocabNote, string, string?>? whyItCannotCreate = null)
   {
      Name = name;
      Label = label;
      TextTaken = textTaken;
      _create = create;
      _whyItCannotCreate = whyItCannotCreate ?? ((_, _) => null);
   }

   public string Name { get; }
   public string Label { get; }
   public string TextTaken { get; }
   public bool CreatesAVocab => true;

   /// <summary>
   /// Creates a vocab from <paramref name="vocab"/> with <paramref name="text"/>, and adds it to the collection, unless a vocab has its question already,<br/>
   /// which is given back then.
   /// </summary>
   public CreatedOrExistingVocab CreateFrom(VocabNote vocab, string text)
   {
      this.AssertItCanRun(WhyItCannotCreateFrom(vocab, text));
      return _create(vocab.Cloner, text);
   }

   /// <summary>Why the command can't create a vocab from <paramref name="vocab"/> with <paramref name="text"/>, such as cloning it to a text that isn't one of its forms; null when it can.</summary>
   public string? WhyItCannotCreateFrom(VocabNote vocab, string text) => _whyItCannotCreate(vocab, text);

   public string? WhyItCannotRunOn(VocabNote note, string? text)
   {
      this.AssertGivenAText(text);
      return WhyItCannotCreateFrom(note, text);
   }

   public void RunOn(VocabNote note, string? text)
   {
      this.AssertGivenAText(text);
      CreateFrom(note, text);
   }

   public override string ToString() => Name;
}
