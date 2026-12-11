namespace JAStudio.Audio;

/// <summary>
/// No audio output: its players play nothing they're given. The headless JAStudio's, which an aigent drives on Magnus's computer, where audio would<br/>
/// sound out of nowhere, and the specifications'.
/// </summary>
public sealed partial class NoAudioOutput : IAudioOutput
{
   public IDisposableAudioPlayer OpenAPlayer() => new PlayingNothing();
}
