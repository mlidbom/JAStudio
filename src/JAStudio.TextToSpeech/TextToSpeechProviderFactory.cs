using System.Collections.Generic;
using System.Net.Http;

namespace JAStudio.TextToSpeech;

/// <summary>Makes the tts-providers that call the real services, Azure's and Google's, for the keys the <see cref="TextToSpeechSettings"/> have.</summary>
public sealed class TextToSpeechProviderFactory : ITextToSpeechProviderFactory
{
   /// <summary>
   /// The <see cref="HttpClient"/> JAStudio calls the tts-providers through. One for the whole process, as <see cref="HttpClient"/> is meant<br/>
   /// to be used.
   /// </summary>
   static readonly HttpClient TheProvidersHttp = new();

   public IReadOnlyList<ITextToSpeechProvider> ProvidersFor(TextToSpeechSettings settings) => settings.ProvidersWithKeys(TheProvidersHttp);
}
