using Compze.Contracts;
using Compze.SystemCE;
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

   string SentenceQuestionFieldRawValue() => _sentence.CorpusQuestion is not "" ? _sentence.CorpusQuestion : _sentence.SourceData.Question;

   public string WithInvisibleSpace() =>
      StringExtensions.StripHtmlMarkup(
         SentenceQuestionFieldRawValue().ReplaceOrdinal(WordBreakTag, StringExtensions.InvisibleSpace.ToString()));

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

      var rawValue = SentenceQuestionFieldRawValue();
      var newSection = $"{section[0]}{WordBreakTag}{section.Substring(1)}";
      var newValue = rawValue.ReplaceOrdinal(section, newSection);

      if(_sentence.CorpusQuestion is not "")
      {
         _sentence.SetCorpusQuestion(newValue);
      } else
      {
         _sentence.SourceData.SetQuestion(newValue);
      }
   }

   /// <summary>
   /// Why the question can't be split with a <see cref="WordBreakTag"/> at <paramref name="section"/> (<see cref="SplitWithAWordBreakTagAt"/>), or null when it<br/>
   /// can: the tag goes after its first character, so it needs two characters or more, and the question as stored, markup and word-break tags<br/>
   /// included, must hold it.
   /// </summary>
   public string? WhyItCannotBeSplitWithAWordBreakTagAt(string section) =>
      section.Length < 2 ? $"'{section}' has fewer than two characters: the word-break tag goes after its first."
      : !SentenceQuestionFieldRawValue().ContainsOrdinal(section) ? $"The question doesn't hold '{section}'."
      : null;
}
