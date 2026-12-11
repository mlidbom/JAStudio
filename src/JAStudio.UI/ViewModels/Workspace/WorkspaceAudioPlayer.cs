using JAStudio.Audio;
using JAStudio.UI.Controls.NoteFields;
using JAStudio.UI.ViewModels.Workspace.NotePages;

namespace JAStudio.UI.ViewModels.Workspace;

/// <summary>
/// The player that plays the notes' audio files in the workspace: in the editors (<see cref="AudioRowViewModel"/>) and on the notes' pages<br/>
/// (<see cref="AudioButtonViewModel"/>). One for the whole process, so that playing a file stops the one playing, as in the TTS dialog, wherever it is.
/// </summary>
/// <remarks>
/// It's never disposed: it lives as long as the process. It opens no playback device until it first plays a file (<see cref="SoundFlowAudioPlayer"/>).<br/>
/// refactor: The container has the environment's <see cref="IAudioOutput"/> now, <see cref="NoAudioOutput"/> in the headless JAStudio and the specifications.<br/>
///    The workspace's player could be a service of the container opened on it, which would replace <see cref="PlayNothingFromNowOn"/>, and have the<br/>
///    specifications of the workspace play nothing, rather than on the computer's default output. It takes giving <see cref="AudioButtonViewModel"/> the player.
/// </remarks>
static class WorkspaceAudioPlayer
{
   public static IAudioPlayer Instance { get; private set; } = new SoundFlowAudioPlayer();

   /// <summary>
   /// Has the workspace play no audio from now on, as in the headless JAStudio, which an aigent drives on Magnus's computer: a sentence's page plays the<br/>
   /// sentence's audio as it's shown, which would sound out of nowhere.
   /// </summary>
   internal static void PlayNothingFromNowOn() => Instance = new NoAudioOutput().OpenAPlayer();
}
