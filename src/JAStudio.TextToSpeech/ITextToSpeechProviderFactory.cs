using System.Collections.Generic;

namespace JAStudio.TextToSpeech;

/// <summary>
/// Makes the tts-providers the TTS dialogs speak with. <see cref="TextToSpeechProviderFactory"/> makes those that call the real services, for the keys<br/>
/// in the <see cref="TextToSpeechSettings"/>. The specifications have one that makes a fake, which calls no service, so that opening a TTS dialog in<br/>
/// a specification never spends anything with Magnus's keys.
/// </summary>
public interface ITextToSpeechProviderFactory
{
   /// <summary>The tts-providers to offer for <paramref name="settings"/>: a tts-provider without a key in them isn't offered.</summary>
   IReadOnlyList<ITextToSpeechProvider> ProvidersWithKeysIn(TextToSpeechSettings settings);
}
