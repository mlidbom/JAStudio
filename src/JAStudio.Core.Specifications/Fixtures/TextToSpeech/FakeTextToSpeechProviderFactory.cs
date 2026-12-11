using System.Collections.Generic;
using JAStudio.TextToSpeech;

namespace JAStudio.Core.Specifications.Fixtures.TextToSpeech;

/// <summary>
/// The specifications' tts-providers: the one <see cref="FakeTextToSpeechProvider"/> of the specification's JAStudio, whatever keys the settings have,<br/>
/// so a TTS dialog a specification opens never calls a service.
/// </summary>
sealed class FakeTextToSpeechProviderFactory(FakeTextToSpeechProvider provider) : ITextToSpeechProviderFactory
{
   readonly FakeTextToSpeechProvider _provider = provider;

   public IReadOnlyList<ITextToSpeechProvider> ProvidersWithKeysIn(TextToSpeechSettings settings) => [_provider];
}
