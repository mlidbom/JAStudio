using System.Linq;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.UI.ViewModels.TextToSpeech;
using JAStudio.UI.Views.TextToSpeech;

// ReSharper disable InconsistentNaming

namespace JAStudio.UI.Views.Specifications.AICreatedSpecs.TextToSpeech;

/// <summary>
/// The TTS dialog for a sentence, 家に帰る, opened as from a note's menu, offering the fake tts-provider's Steady voice, the default, and its Varying<br/>
/// voice, and rendered once the default voice has spoken: <c>TextToSpeechDialog.png</c>. A view that doesn't load, such as one using a resource it<br/>
/// doesn't define, throws when the window opens, or as it shows its first attempt, so it fails here rather than for Magnus. The fake tts-provider<br/>
/// stands in for the services, and nothing plays.
/// </summary>
public class When_opening_the_tts_dialog : TextToSpeechDialogsSpecification, IAIGeneratedSpec
{
   readonly TextToSpeechDialog _dialog;

   public When_opening_the_tts_dialog()
   {
      ChooseTheVoices(TheFakeTextToSpeechProvider.Steady, TheFakeTextToSpeechProvider.Varying);
      var sentence = CreateTestSentence("家に帰る", "Go home");
      _dialog = Desktop.Run(() => TextToSpeechDialog.OpenFor(sentence, Services));
      Desktop.WaitUntil(() => TheDialog.Attempts.Count > 0, "the default voice had spoken");
      Desktop.SaveScreenshot(_dialog, "TextToSpeechDialog");
   }

   TextToSpeechForANoteViewModel TheDialog => ViewModelOf<TextToSpeechForANoteViewModel>(_dialog);

   [XF] public void the_dialog_is_shown() => Desktop.Run(() => _dialog.IsVisible).Must().BeTrue();
   [XF] public void the_default_voice_spoke_the_sentence_as_the_dialog_opened() => TheFakeTextToSpeechProvider.Spoken.Must().SequenceEqual(["Steady: 家に帰る"]);
   [XF] public void its_speech_is_the_first_attempt() => Desktop.Run(() => TheDialog.Attempts.Select(it => it.Description).ToArray()).Must().SequenceEqual(["#1 Fake Steady"]);
}
