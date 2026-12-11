using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using JAStudio.Audio;
using JAStudio.Core.Specifications.Fixtures.TextToSpeech;
using JAStudio.TextToSpeech;

namespace JAStudio.Core.Specifications.Fixtures;

/// <summary>
/// The services of the sprojs Core doesn't reference, as the specifications have them (<see cref="AppBootstrapper.StartForTests"/>): each host<br/>
/// registers its own. A specification's JAStudio plays no audio, and speaks with the fake tts-provider, so a window a specification opens never<br/>
/// sounds, nor calls a service with Magnus's keys.
/// </summary>
static class TheServicesCoreDoesntKnow
{
   public static void RegisterIn(IComponentRegistrar registrar) =>
      registrar.Register(
         Singleton.For<IAudioOutput>().Instance(new NoAudioOutput()),
         Singleton.For<FakeTextToSpeechProvider>().CreatedBy(() => new FakeTextToSpeechProvider()),
         Singleton.For<ITextToSpeechProviderFactory>().CreatedBy((FakeTextToSpeechProvider provider) => new FakeTextToSpeechProviderFactory(provider))
      );
}
