namespace JAStudio.Audio;

/// <summary>
/// Where JAStudio plays audio. A window that plays audio, such as the TTS dialog, opens a player of its own on it, and disposes the player as it<br/>
/// closes. <see cref="SoundFlowAudioOutput"/> is the computer's default output; <see cref="NoAudioOutput"/> plays nothing, for the headless JAStudio<br/>
/// and the specifications.
/// </summary>
public interface IAudioOutput
{
   /// <summary>A player of the caller's own, which the caller disposes once done with it.</summary>
   IDisposableAudioPlayer OpenAPlayer();
}
