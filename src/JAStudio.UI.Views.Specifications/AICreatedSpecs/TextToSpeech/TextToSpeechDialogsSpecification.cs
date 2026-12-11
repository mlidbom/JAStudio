using System.Linq;
using JAStudio.Core;
using JAStudio.Core.Specifications.Fixtures.TextToSpeech;
using JAStudio.TextToSpeech;

namespace JAStudio.UI.Views.Specifications.AICreatedSpecs.TextToSpeech;

/// <summary>
/// Specifications of the TTS dialogs, which speak with the one tts-provider of the specification's JAStudio, the fake<br/>
/// (<see cref="TheFakeTextToSpeechProvider"/>), and offer the voices the specification chooses (<see cref="ChooseTheVoices"/>).
/// </summary>
public abstract class TextToSpeechDialogsSpecification : SpecificationOpeningWindows
{
   /// <summary>The one tts-provider of the specification's JAStudio, which the TTS dialogs speak with.</summary>
   protected FakeTextToSpeechProvider TheFakeTextToSpeechProvider => GetService<FakeTextToSpeechProvider>();

   /// <summary>
   /// Saves <paramref name="voices"/> as the chosen voices, in order, the first the default, in the text-to-speech settings, as the dialog for choosing<br/>
   /// them does: the TTS dialogs opened from then on offer them.
   /// </summary>
   protected void ChooseTheVoices(params TextToSpeechVoice[] voices) =>
      new TextToSpeechSettings().WithChosenVoices([..voices.Select(ChosenVoice.Of)]).WriteTo(GetService<IEnvironmentPaths>().TextToSpeechSettingsFile);
}
