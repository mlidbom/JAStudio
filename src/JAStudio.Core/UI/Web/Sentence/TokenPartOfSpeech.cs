namespace JAStudio.Core.UI.Web.Sentence;

/// <summary>One level of the parts of speech the tokenizer gives a token (<see cref="TokenViewModel.PartsOfSpeech"/>), in Japanese and in English.</summary>
/// <remarks>
/// refactor: <see cref="TokenTableViewModel"/>, <see cref="TokenViewModel"/> and this type are only the workspace's now: a sentence's page shows the<br/>
///   token tables in edit mode, and the card in Anki's reviewer has had none since 2026-12-11. They belong in JAStudio.UI, beside<br/>
///   <c>SentencePageViewModel</c>, or in the Parsing tab once the tables move there. The comment is here alone because the unidic branch edits the<br/>
///   other two.
/// </remarks>
public sealed record TokenPartOfSpeech(string Japanese, string English)
{
   /// <summary>The Japanese, then the English, as the token tables show them, such as <c>名詞:noun</c>.</summary>
   public string InJapaneseAndEnglish => $"{Japanese}:{English}";
}
