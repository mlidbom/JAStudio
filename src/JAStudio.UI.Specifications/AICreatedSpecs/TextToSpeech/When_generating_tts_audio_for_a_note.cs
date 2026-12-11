using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core;
using JAStudio.Core.Anki;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Note.Media;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Storage.Media;
using JAStudio.Core.Studying;
using JAStudio.Core.TestUtils;
using JAStudio.Core.Specifications.Fixtures.TextToSpeech;
using JAStudio.TextToSpeech;
using VoiceGender = JAStudio.Core.Note.Media.VoiceGender;
using JAStudio.UI.ViewModels.TextToSpeech;

// ReSharper disable InconsistentNaming

namespace JAStudio.UI.Specifications.AICreatedSpecs.TextToSpeech;

/// <summary>
/// The TTS dialog for a sentence, 家に帰る, offering the fake tts-provider's Steady voice, the default, and its Varying voice.<br/>
/// It's opened as the TTS dialog opens: with the default voice speaking at once. Nothing plays: a recording player stands in.
/// </summary>
/// <remarks>
/// refactor: Several specifications assert a tuple of bools, such as whether the attempt played is attempt 1, which fails saying only<br/>
///    "was False". Assert the number of the attempt whose speech played instead, which a failure then shows.
/// </remarks>
public class When_generating_tts_audio_for_a_note : SpecificationUsingAWorkspace, IAIGeneratedSpec
{
   readonly FakeTextToSpeechProvider _provider;
   readonly RecordingAudioPlayer _player = new();
   readonly INoteReference<SentenceNote> _sentenceReference;
   SentenceNote Sentence => _sentenceReference.Current;
   readonly TextToSpeechForANoteViewModel _dialog;

   public When_generating_tts_audio_for_a_note()
   {
      _provider = GetService<FakeTextToSpeechProvider>();
      _sentenceReference = CreateTestSentence("家に帰る", "Go home").Reference();
      _dialog = DialogOffering(_provider.Steady, _provider.Varying);
      _dialog.GenerateWithTheDefaultVoice();
   }

   TextToSpeechForANoteViewModel DialogOffering(params TextToSpeechVoice[] voices) => new(Sentence, voices, _player, GetService<TemporaryServiceLocator>());

   SpeechAttemptViewModel Attempt(int number) => _dialog.Attempts.Single(it => it.Number == number);

   string[] TheAttempts() => TheAttemptsOf(_dialog);

   static string[] TheAttemptsOf(TextToSpeechForANoteViewModel dialog) =>
      [..dialog.Attempts.Select(it => string.Join(" ", new[] { it.Description, it.ComparisonWithTheEarlierAttempt, it.ComparisonWithTheCurrentAudio }.Where(part => part != "")))];

   [XF] public void the_text_to_speak_is_the_notes() => _dialog.TextToSpeak.Must().Be(Sentence.TextToSpeak);
   [XF] public void the_default_voice_spoke_it_as_the_dialog_opened() => _provider.Spoken.Must().SequenceEqual(["Steady: 家に帰る"]);
   [XF] public void its_speech_is_the_first_attempt() => TheAttempts().Must().SequenceEqual(["#1 Fake Steady"]);
   [XF] public void the_new_attempt_is_selected_and_played() => (_dialog.SelectedAttempt == Attempt(1), _player.Played.Single().Equals(Attempt(1).Speech.Mp3)).Must().Be((true, true));
   [XF] public void the_attempt_says_how_long_it_lasts() => Attempt(1).Length.Must().Be("1.00 s");
   [XF] public void the_note_has_no_tts_audio_yet() => (_dialog.CurrentAudio.Description, _dialog.CurrentAudio.CanPlay).Must().Be(("none", false));
   [XF] public void the_note_is_unchanged() => Sentence.AllAudio.InTheOrderPreferred.Must().BeEmpty();

   public class after_generating_with_the_default_voice_again : When_generating_tts_audio_for_a_note
   {
      public after_generating_with_the_default_voice_again() => _dialog.GenerateWith(_provider.Steady);

      [XF] public void the_new_attempt_says_it_sounds_the_same_as_the_first() => TheAttempts().Must().SequenceEqual(["#1 Fake Steady", "#2 Fake Steady same as #1"]);
   }

   public class after_generating_with_the_varying_voice_twice : When_generating_tts_audio_for_a_note
   {
      public after_generating_with_the_varying_voice_twice()
      {
         _dialog.GenerateWith(_provider.Varying);
         _dialog.GenerateWith(_provider.Varying);
      }

      [XF] public void only_the_second_is_compared_since_the_first_is_the_first_with_its_voice() =>
         TheAttempts().Must().SequenceEqual(["#1 Fake Steady", "#2 Fake Varying", "#3 Fake Varying differs from #2: 0.25 s longer"]);

      public class and_playing_attempt_1_by_its_number : after_generating_with_the_varying_voice_twice
      {
         public and_playing_attempt_1_by_its_number() => _dialog.PlayTheAttemptNumbered(1);

         [XF] public void attempt_1_is_selected_and_played_again() => (_dialog.SelectedAttempt == Attempt(1), _player.Played.Last().Equals(Attempt(1).Speech.Mp3)).Must().Be((true, true));
         [XF] public void nothing_was_spoken_again() => _provider.Spoken.Count.Must().Be(3);
      }

      public class and_playing_attempt_3_which_is_selected_by_its_number : after_generating_with_the_varying_voice_twice
      {
         public and_playing_attempt_3_which_is_selected_by_its_number() => _dialog.PlayTheAttemptNumbered(3);

         [XF] public void attempt_3_is_played_once_more() => (_player.Played.Count, _player.Played.Last().Equals(Attempt(3).Speech.Mp3)).Must().Be((4, true));
      }

      public class and_playing_attempt_1_which_is_not_selected : after_generating_with_the_varying_voice_twice
      {
         public and_playing_attempt_1_which_is_not_selected() => _dialog.Play(Attempt(1));

         [XF] public void attempt_1_is_selected_and_played_once() => (_dialog.SelectedAttempt == Attempt(1), _player.Played.Count, _player.Played.Last().Equals(Attempt(1).Speech.Mp3)).Must().Be((true, 4, true));
      }
   }

   public class after_editing_the_text_and_generating_with_the_default_voice : When_generating_tts_audio_for_a_note
   {
      public after_editing_the_text_and_generating_with_the_default_voice()
      {
         _dialog.TextToSpeak = "いえにかえる";
         _dialog.GenerateWith(_provider.Steady);
      }

      [XF] public void the_edited_text_is_spoken() => _provider.Spoken.Last().Must().Be("Steady: いえにかえる");
      [XF] public void the_new_attempt_is_not_compared_with_one_of_another_text() => TheAttempts().Must().SequenceEqual(["#1 Fake Steady", "#2 Fake Steady"]);
      [XF] public void the_notes_question_is_unchanged() => Sentence.QuestionText.Must().Be("家に帰る");
   }

   public class after_generating_with_a_voice_the_service_refuses : When_generating_tts_audio_for_a_note
   {
      public after_generating_with_a_voice_the_service_refuses() => _dialog.GenerateWith(_provider.Refused);

      [XF] public void the_dialog_says_why() => _dialog.Status.Must().Be("Fake Refused couldn't speak: Fake refused the request: 400 Bad Request.");
      [XF] public void no_attempt_is_added() => TheAttempts().Must().SequenceEqual(["#1 Fake Steady"]);
      [XF] public void it_is_no_longer_generating() => _dialog.IsGenerating.Must().BeFalse();
   }

   public class after_using_attempt_1_while_Anki_is_not_running_for_the_sentence_with_a_study_note : When_generating_tts_audio_for_a_note
   {
      readonly string _fileName;

      public after_using_attempt_1_while_Anki_is_not_running_for_the_sentence_with_a_study_note()
      {
         GetService<PretendAnki>().GiveAStudyNoteTo(Sentence);
         GetService<PretendAnki>().Close();
         _fileName = _dialog.UseTheSelectedAttempt();
      }

      [XF] public void it_is_the_sentences_audio() => Sentence.AllAudio.InTheOrderPreferred.Select(it => it.FileName).Must().SequenceEqual([_fileName]);
      [XF] public void Anki_was_given_no_copy_of_it() => GetService<PretendAnki>().MediaFileOrNoneNamed(_fileName).Must().BeNull();

      public class and_once_Anki_has_started_and_a_sync_has_run : after_using_attempt_1_while_Anki_is_not_running_for_the_sentence_with_a_study_note
      {
         public and_once_Anki_has_started_and_a_sync_has_run()
         {
            GetService<PretendAnki>().Start();
            GetService<JPCollection>().ReloadFromBackend();
            GetService<SRSSync>().Run();
         }

         [XF] public void Anki_has_a_copy_of_it_under_the_same_name() => (GetService<PretendAnki>().MediaFileOrNoneNamed(_fileName) ?? []).Must().SequenceEqual(Attempt(1).Speech.Mp3.ToArray());
         [XF] public void the_sentences_study_note_references_it() =>
            GetService<PretendAnki>().FieldsOfTheStudyNoteOf(Sentence)[AnkiFieldNames.Sentence.Audio].Must().Be($"[sound:{_fileName}]");
      }
   }

   public class after_using_attempt_1_when_attempt_2_was_selected : When_generating_tts_audio_for_a_note
   {
      readonly string _fileName;

      public after_using_attempt_1_when_attempt_2_was_selected()
      {
         _dialog.GenerateWith(_provider.Varying);
         _dialog.PlayTheAttemptNumbered(1);
         _fileName = _dialog.UseTheSelectedAttempt();
      }

      string UsedFile => Path.Combine(GetService<IEnvironmentPaths>().MediaDir, "free", "TTS", "sentences", "jastudio", _fileName);

      [XF] public void the_file_is_named_after_the_voice_and_made_unique() => _fileName.Must().Satisfy(it => Regex.IsMatch(it, "^jastudio-tts-fake-steady-[0-9a-f]{32}\\.mp3$"));
      [XF] public void it_is_the_corpuss_own_audio_of_the_note_as_tts_audio_of_ours_with_its_voice_and_the_voices_gender() =>
         Sentence.Audio.All.Must().SequenceEqual([new AudioReference(_fileName) { IsOurs = true, IsTextToSpeech = true, TextToSpeechVoice = "Fake ja-JP-Steady", VoiceGender = VoiceGender.Female }]);
      [XF] public void it_is_in_the_media_layers_folder_for_the_tts_audio_of_sentences() => File.ReadAllBytes(UsedFile).Must().SequenceEqual(Attempt(1).Speech.Mp3.ToArray());
      [XF] public void the_note_finds_it_in_the_media_layer() => (Sentence.PreferredAudio?.FilePath ?? "").Must().Be(UsedFile);
      [XF] public void Anki_is_given_no_copy_of_it_until_the_next_sync() => GetService<PretendAnki>().MediaFileOrNoneNamed(_fileName).Must().BeNull();

      [XF] public void the_used_file_is_the_current_audio_at_once() => (_dialog.CurrentAudio.Description, _dialog.CanDiscardTheTextToSpeechAudio).Must().Be((_fileName, true));

      public class and_discarding_the_tts_audio : after_using_attempt_1_when_attempt_2_was_selected
      {
         public and_discarding_the_tts_audio() => _dialog.DiscardTheTextToSpeechAudio();

         [XF] public void the_note_has_no_audio() => Sentence.AllAudio.InTheOrderPreferred.Must().BeEmpty();
         [XF] public void the_current_audio_is_none() => (_dialog.CurrentAudio.Description, _dialog.CanDiscardTheTextToSpeechAudio).Must().Be(("none", false));
         [XF] public void the_attempts_stay() => TheAttempts().Length.Must().Be(2);
         [XF] public void its_file_is_deleted_from_the_media_layer() => File.Exists(UsedFile).Must().BeFalse();
      }

      public class and_discarding_the_tts_audio_when_another_sentence_uses_the_same_file : after_using_attempt_1_when_attempt_2_was_selected
      {
         public and_discarding_the_tts_audio_when_another_sentence_uses_the_same_file()
         {
            CreateTestSentence("家に帰ろう", "Let's go home").Edit(it => it.Audio.ReplaceTheTextToSpeechAudioWith(new AudioReference(_fileName) { IsTextToSpeech = true }));
            _dialog.DiscardTheTextToSpeechAudio();
         }

         [XF] public void the_note_has_no_audio() => Sentence.AllAudio.InTheOrderPreferred.Must().BeEmpty();
         [XF] public void the_file_stays_in_the_media_layer_for_the_other_sentence() => File.Exists(UsedFile).Must().BeTrue();
      }

      public class and_opening_the_dialog_again_and_generating_with_both_voices : after_using_attempt_1_when_attempt_2_was_selected
      {
         readonly TextToSpeechForANoteViewModel _dialogOpenedAgain;

         public and_opening_the_dialog_again_and_generating_with_both_voices()
         {
            _dialogOpenedAgain = DialogOffering(_provider.Steady, _provider.Varying);
            _dialogOpenedAgain.GenerateWithTheDefaultVoice();
            _dialogOpenedAgain.GenerateWith(_provider.Varying);
         }

         [XF] public void the_used_file_is_the_current_audio_and_can_be_played() => (_dialogOpenedAgain.CurrentAudio.Description, _dialogOpenedAgain.CurrentAudio.CanPlay).Must().Be((_fileName, true));

         [XF] public void each_attempt_says_how_it_compares_with_the_current_audio() =>
            TheAttemptsOf(_dialogOpenedAgain).Must().SequenceEqual(["#1 Fake Steady same as current", "#2 Fake Varying differs from current: 0.50 s longer"]);
      }
   }

   public class when_the_sentence_has_a_recording_from_its_source_and_attempt_1_is_used : When_generating_tts_audio_for_a_note
   {
      static readonly AudioReference Recording = new("garden_of_words_346.mp3");

      public when_the_sentence_has_a_recording_from_its_source_and_attempt_1_is_used()
      {
         Sentence.Edit(it => it.SourceData.Audio.Add(Recording));
         _dialog.UseTheSelectedAttempt();
      }

      [XF] public void the_recording_stays() => Sentence.SourceData.Audio.All.Must().SequenceEqual([Recording]);
      [XF] public void the_recording_is_still_the_audio_played_for_the_sentence() => Sentence.AllAudio.Preferred.Must().Be(Recording);

      public class and_attempt_2_is_used_after_it : when_the_sentence_has_a_recording_from_its_source_and_attempt_1_is_used
      {
         readonly string _fileOfAttempt2;

         public and_attempt_2_is_used_after_it()
         {
            _dialog.GenerateWith(_provider.Varying);
            _fileOfAttempt2 = _dialog.UseTheSelectedAttempt();
         }

         [XF] public void it_replaces_the_tts_audio_used_before() => Sentence.Audio.All.Select(it => it.FileName).Must().SequenceEqual([_fileOfAttempt2]);
         [XF] public void the_recording_still_stays() => Sentence.SourceData.Audio.All.Must().SequenceEqual([Recording]);
      }
   }

   public class when_the_notes_tts_audio_is_of_a_kind_jastudio_does_not_play : When_generating_tts_audio_for_a_note
   {
      readonly TextToSpeechForANoteViewModel _dialogForOggAudio;

      public when_the_notes_tts_audio_is_of_a_kind_jastudio_does_not_play()
      {
         GetService<MediaStorageService>().StoreNewAudioFile([1, 2, 3], TextToSpeechAudioFolders.For(Sentence), "imported-clip.ogg");
         Sentence.Edit(it => it.Audio.Add(new AudioReference("imported-clip.ogg") { IsTextToSpeech = true }));
         _dialogForOggAudio = DialogOffering(_provider.Steady);
         _dialogForOggAudio.GenerateWithTheDefaultVoice();
      }

      [XF] public void the_dialog_says_it_cannot_play_it() =>
         (_dialogForOggAudio.CurrentAudio.Description, _dialogForOggAudio.CurrentAudio.CanPlay).Must().Be(("imported-clip.ogg, of a kind JAStudio doesn't play", false));

      [XF] public void the_attempts_are_not_compared_with_it() => TheAttemptsOf(_dialogForOggAudio).Must().SequenceEqual(["#1 Fake Steady"]);
   }

   public class with_no_voices_chosen : When_generating_tts_audio_for_a_note
   {
      readonly TextToSpeechForANoteViewModel _dialogWithoutVoices;

      public with_no_voices_chosen()
      {
         _dialogWithoutVoices = DialogOffering();
         _dialogWithoutVoices.GenerateWithTheDefaultVoice();
      }

      [XF] public void the_dialog_says_to_choose_them() => _dialogWithoutVoices.Status.Must().Be("No voices are chosen yet: choose them with Voices...");
      [XF] public void nothing_is_generated() => _dialogWithoutVoices.Attempts.Must().BeEmpty();
   }
}
