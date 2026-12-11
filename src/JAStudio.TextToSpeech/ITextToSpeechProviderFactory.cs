using System.Collections.Generic;

namespace JAStudio.TextToSpeech;

/// <summary>
/// Makes the tts-providers the TTS dialogs speak with. <see cref="TextToSpeechProviderFactory"/> makes those that call the real services, for the keys<br/>
/// in the <see cref="TextToSpeechSettings"/>. The specifications have one that makes a fake, which calls no service, so that opening a TTS dialog in<br/>
/// a specification never spends anything with Magnus's keys.
/// </summary>
public interface ITextToSpeechProviderFactory
{
   /// <summary>
   /// The tts-providers to offer with <paramref name="settings"/>: <see cref="TextToSpeechProviderFactory"/>'s are one for each service they have a key<br/>
   /// for, and the specifications' fake is offered whatever the keys.
   /// </summary>
   /// <remarks>
   /// review-naming: ProvidersFor, first named ProvidersWithKeysIn, which the specifications' fake doesn't honor: it ignores the keys.
   /// </remarks>
   IReadOnlyList<ITextToSpeechProvider> ProvidersFor(TextToSpeechSettings settings);
}
