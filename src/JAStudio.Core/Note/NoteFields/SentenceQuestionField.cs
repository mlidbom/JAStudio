using Compze.Internals.Contracts;
using Compze.SystemBX;
using JAStudio.Core.Note.Sentences;

namespace JAStudio.Core.Note.NoteFields;

/// <summary>
/// The question a sentence shows: its <see cref="SentenceNote.CorpusQuestion"/>, or its source's question while it has none, with the word-break<br/>
/// tags that split a word for the tokenizer shown as invisible spaces, or left out.
/// </summary>
public class SentenceQuestionField
{
   public const string WordBreakTag = "<wbr>";

   readonly SentenceNote _sentence;

   public SentenceQuestionField(SentenceNote sentence) => _sentence = sentence;

   /// <summary>
   /// The question as the sentence stores it, markup and <see cref="WordBreakTag"/>s included: its <see cref="SentenceNote.CorpusQuestion"/>, or its<br/>
   /// source's question while it has none.
   /// </summary>
   string AsStored() => _sentence.CorpusQuestion is not "" ? _sentence.CorpusQuestion : _sentence.SourceData.Question;

   /// <summary>
   /// Stores <paramref name="question"/> where <see cref="AsStored"/> reads it from: as the sentence's <see cref="SentenceNote.CorpusQuestion"/>, or as its<br/>
   /// source's question while it has none.
   /// </summary>
   void Store(string question)
   {
      if(_sentence.CorpusQuestion is not "")
      {
         _sentence.SetCorpusQuestion(question);
      } else
      {
         _sentence.SourceData.SetQuestion(question);
      }
   }

   public string WithInvisibleSpace() =>
      StringExtensions.StripHtmlMarkup(
         AsStored().ReplaceOrdinal(WordBreakTag, StringExtensions.InvisibleSpace.ToString()));

   public string WithoutInvisibleSpace() => WithInvisibleSpace().ReplaceOrdinal(StringExtensions.InvisibleSpace.ToString(), string.Empty);

   /// <summary>
   /// Puts a <see cref="WordBreakTag"/> after the first character of <paramref name="section"/>, wherever the question holds it, so the sentence is<br/>
   /// parsed as if it were two words. The question must hold it, and it must have two characters or more<br/>
   /// (<see cref="WhyItCannotBeSplitWithAWordBreakTagAt"/>).
   /// </summary>
   public void SplitWithAWordBreakTagAt(string section)
   {
      var whyItCannot = WhyItCannotBeSplitWithAWordBreakTagAt(section);
      Contract.Argument.Assert(whyItCannot is null, () => $"{whyItCannot}");

      var newSection = $"{section[0]}{WordBreakTag}{section.Substring(1)}";
      Store(AsStored().ReplaceOrdinal(section, newSection));
   }

   /// <summary>
   /// Why the question can't be split with a <see cref="WordBreakTag"/> at <paramref name="section"/> (<see cref="SplitWithAWordBreakTagAt"/>), or null when it<br/>
   /// can: the tag goes after its first character, so it needs two characters or more, and the question as stored, markup and word-break tags<br/>
   /// included, must hold it.
   /// </summary>
   public string? WhyItCannotBeSplitWithAWordBreakTagAt(string section) =>
      section.Length < 2 ? $"'{section}' has fewer than two characters: the word-break tag goes after its first."
      : !AsStored().ContainsOrdinal(section) ? $"The question doesn't hold '{section}'."
      : null;
}
