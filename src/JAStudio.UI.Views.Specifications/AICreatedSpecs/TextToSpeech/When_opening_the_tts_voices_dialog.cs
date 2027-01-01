using System.Linq;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.UI.ViewModels.TextToSpeech;
using JAStudio.UI.Views.TextToSpeech;

// ReSharper disable InconsistentNaming

namespace JAStudio.UI.Views.Specifications.AICreatedSpecs.TextToSpeech;

/// <summary>
/// The dialog for choosing the TTS voices, opened as from the main menu's Config, with the fake tts-provider's Varying voice chosen, and rendered once<br/>
/// the fake tts-provider has listed its voices, Steady, Varying and Refused: <c>ChosenVoicesDialog.png</c>. A view that doesn't load throws when the<br/>
/// window opens, or as it shows its first voice, so it fails here rather than for Magnus. The fake tts-provider stands in for the services.
/// </summary>
public class When_opening_the_tts_voices_dialog : TextToSpeechDialogsSpecification, IAIGeneratedSpec
{
   readonly ChosenVoicesDialog _dialog;

   public When_opening_the_tts_voices_dialog()
   {
      ChooseTheVoices(TheFakeTextToSpeechProvider.Varying);
      _dialog = Desktop.Run(() => ChosenVoicesDialog.Open(Services));
      Desktop.WaitUntil(() => TheDialog.Available.Count > 0, "the tts-provider had listed its voices");
      Desktop.SaveScreenshot(_dialog, "ChosenVoicesDialog");
   }

   ChosenVoicesDialogViewModel TheDialog => ViewModelOf<ChosenVoicesDialogViewModel>(_dialog);

   [XF] public void the_dialog_is_shown() => Desktop.Run(() => _dialog.IsVisible).Must().BeTrue();
   [XF] public void the_chosen_voice_is_listed_as_chosen() => Desktop.Run(() => TheDialog.Chosen.Select(it => it.Description).ToArray()).Must().SequenceEqual(["Fake Varying (Male)"]);

   [XF] public void the_tts_providers_other_voices_are_available() =>
      Desktop.Run(() => TheDialog.Available.Select(it => it.Description).ToArray()).Must().SequenceEqual(["Fake Steady (Female)", "Fake Refused (Female)"]);
}
