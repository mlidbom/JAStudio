using Compze.Internals.SystemCE;

namespace JAStudio.Core.Note.NoteFields;

public class StripHtmlOnReadFallbackStringField
{
   readonly FallbackStringField _field;

   public StripHtmlOnReadFallbackStringField(string primaryField, string fallbackField) => _field = new FallbackStringField(primaryField, fallbackField);

   public string Get() => StringExtensions.StripHtmlMarkup(_field.Get().ReplaceOrdinal("<wbr>", StringExtensions.InvisibleSpace.ToString()));
}
