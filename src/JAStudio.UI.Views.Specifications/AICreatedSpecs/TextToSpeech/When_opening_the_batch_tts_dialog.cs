using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.UI.ViewModels.TextToSpeech;
using JAStudio.UI.Views.TextToSpeech;

// ReSharper disable InconsistentNaming

namespace JAStudio.UI.Views.Specifications.AICreatedSpecs.TextToSpeech;

/// <summary>
/// The batch TTS dialog for two sentences, opened as from the search results' menu, offering the fake tts-provider's Steady voice, the default, and its<br/>
/// Varying voice, and rendered: <c>BatchTextToSpeechDialog.png</c>, and with the first sentence selected, <c>BatchTextToSpeechDialogWithANoteSelected.png</c>,<br/>
/// showing its own text-to-speech. A view that doesn't load, such as one using a resource it doesn't define, throws when the window opens, so it fails<br/>
/// here rather than for Magnus. The dialog speaks nothing as it opens, nor when a note is selected.
/// </summary>
public class When_opening_the_batch_tts_dialog : TextToSpeechDialogsSpecification, IAIGeneratedSpec
{
   readonly BatchTextToSpeechDialog _dialog;

   public When_opening_the_batch_tts_dialog()
   {
      ChooseTheVoices(TheFakeTextToSpeechProvider.Steady, TheFakeTextToSpeechProvider.Varying);
      IHasTextToSpeechAudio[] sentences = [CreateTestSentence("家に帰る", "Go home"), CreateTestSentence("明日学校に行く", "I'll go to school tomorrow")];
      _dialog = Open(() => BatchTextToSpeechDialog.OpenFor(sentences, Services));
      Render(_dialog, "BatchTextToSpeechDialog");
   }

   [XF] public void the_dialog_is_shown() => OnTheUIThread(() => _dialog.IsVisible).Must().BeTrue();
   [XF] public void the_batchs_voice_is_the_default_voice() => OnTheUIThread(() => $"{ViewModelOf<BatchTextToSpeechDialogViewModel>(_dialog).BatchVoice}").Must().Be("Fake Steady");
   [XF] public void no_voice_spoke() => TheFakeTextToSpeechProvider.Spoken.Must().BeEmpty();

   public class with_the_first_sentence_selected : When_opening_the_batch_tts_dialog
   {
      public with_the_first_sentence_selected()
      {
         OnTheUIThread(() =>
         {
            var dialog = ViewModelOf<BatchTextToSpeechDialogViewModel>(_dialog);
            dialog.SelectedNote = dialog.Notes[0];
         });
         Render(_dialog, "BatchTextToSpeechDialogWithANoteSelected");
      }

      [XF] public void its_own_text_to_speech_shows_its_text_to_speak() =>
         OnTheUIThread(() => ViewModelOf<BatchTextToSpeechDialogViewModel>(_dialog).SelectedNote?.TextToSpeech.TextToSpeak).Must().Be("家に帰る");
   }
}
