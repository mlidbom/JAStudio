namespace JAStudio.Core.Note.Sentences.Serialization;

public class ParsedWordSerializer
{
   static readonly string Separator = $" {StringExtensions.InvisibleSpace} ";

   public static string ToRow(ParsedMatch parsedWord)
   {
      return string.Join(Separator,
                         new[]
                         {
                            parsedWord.Variant,
                            parsedWord.StartIndex.ToString(),
                            parsedWord.LengthInTheSentence.ToString(),
                            parsedWord.IsDisplayed ? "1" : "0",
                            parsedWord.ParsedForm,
                            parsedWord.VocabId?.Value.ToString() ?? ""
                         });
   }
}
