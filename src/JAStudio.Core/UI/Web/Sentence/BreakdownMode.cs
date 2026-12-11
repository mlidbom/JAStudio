namespace JAStudio.Core.UI.Web.Sentence;

/// <summary>
/// How a sentence's breakdown is shown: for reading the sentence by its words, or in edit mode, to see how the sentence parsed. The sentence card in<br/>
/// Anki's reviewer always shows it for reading; a sentence's page in the workspace shows it in edit mode while the setting for it is on<br/>
/// (<see cref="Configuration.Settings.SentencePageBreakdownMode"/>).
/// </summary>
public enum BreakdownMode
{
   /// <summary>The words a person reads the sentence by, each with its vocab's form, its compound parts and its kanji, as the settings for those say.</summary>
   /// <remarks>review-naming: Reading (Claude, 2026-12-11): "reading" also means a word's kana readings in JAStudio; the enum's name qualifies it.</remarks>
   Reading,

   /// <summary>
   /// Edit mode: every match of the sentence, valid or not, with why each is incorrect or hidden, and the form an exclusion of it names; no compound<br/>
   /// parts or kanji. A sentence's page adds the sentence's tokens, and shows the word-break tags in its question.
   /// </summary>
   Edit
}
