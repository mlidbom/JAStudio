using System;

namespace JAStudio.Audio;

/// <summary>
/// An <see cref="IAudioPlayer"/> held by the one who opened it (<see cref="IAudioOutput.OpenAPlayer"/>), who disposes it once done with it: that stops<br/>
/// what it plays, and releases what it plays on. Those it's lent to see only the <see cref="IAudioPlayer"/>.
/// </summary>
public interface IDisposableAudioPlayer : IAudioPlayer, IDisposable;
