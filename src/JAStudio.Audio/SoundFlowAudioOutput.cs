namespace JAStudio.Audio;

/// <summary>
/// The computer's default audio output, which the standalone JAStudio plays on, with a <see cref="SoundFlowAudioPlayer"/> for each window<br/>
/// that plays.
/// </summary>
public sealed class SoundFlowAudioOutput : IAudioOutput
{
   public IDisposableAudioPlayer OpenAPlayer() => new SoundFlowAudioPlayer();
}
