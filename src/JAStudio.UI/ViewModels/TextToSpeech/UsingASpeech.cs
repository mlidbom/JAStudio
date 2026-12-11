using System;
using JAStudio.Core;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Media;
using JAStudio.Core.Storage.Media;
using JAStudio.Core.Studying;
using JAStudio.TextToSpeech;

namespace JAStudio.UI.ViewModels.TextToSpeech;

/// <summary>
/// Uses a synthesized speech as a note's TTS audio: the only step of generating TTS audio that changes anything.<br/>
/// It stores the MP3 in the media layer under a new name, and makes it the note's TTS audio in the corpus's own audio<br/>
/// (<see cref="IHasTextToSpeechAudio.Audio"/>), replacing the TTS audio there: as ours, made by text-to-speech, with its voice. It touches only<br/>
/// JAStudio: the next sync with the spaced repetition system gives it a copy of the file, as it writes the note's study-note (<see cref="SRSSync"/>).
/// </summary>
/// <remarks>
/// The file the note referenced before stays where it was, unreferenced, as the media layer does with any replaced audio (<c>media-storage-and-import.md</c>).<br/>
/// Until 2026-12-11 Anki got its copy at once, so using a speech failed while Anki wasn't running.
/// </remarks>
class UsingASpeech(TemporaryServiceLocator services)
{
   readonly MediaStorageService _mediaStorage = services.Resolve<MediaStorageService>();

   /// <summary>Makes <paramref name="speech"/> the TTS audio of <paramref name="note"/>, and returns the name of the file it's stored in.</summary>
   public string Use(IHasTextToSpeechAudio note, SynthesizedSpeech speech)
   {
      var fileName = speech.UniqueFileName();
      _mediaStorage.StoreNewAudioFile(speech.Mp3.Span, TextToSpeechAudioFolders.For(note), fileName);
      note.Edit(it => it.Audio.ReplaceTheTextToSpeechAudioWith(new AudioReference(fileName)
      {
         IsOurs = true,
         IsTextToSpeech = true,
         TextToSpeechVoice = speech.Voice.NameWithItsProvider,
         VoiceGender = GenderOf(speech.Voice)
      }));
      return fileName;
   }

   /// <summary>The gender of <paramref name="voice"/>'s speech, as a note's audio knows it: none when its tts-provider gives none.</summary>
   static VoiceGender? GenderOf(TextToSpeechVoice voice) => voice.Gender switch
   {
      TextToSpeechVoiceGender.Female => VoiceGender.Female,
      TextToSpeechVoiceGender.Male => VoiceGender.Male,
      TextToSpeechVoiceGender.Neutral => VoiceGender.Neutral,
      TextToSpeechVoiceGender.Unspecified => null,
      _ => throw new ArgumentOutOfRangeException(nameof(voice), voice.Gender, "A voice gender the note's audio doesn't know.")
   };
}
