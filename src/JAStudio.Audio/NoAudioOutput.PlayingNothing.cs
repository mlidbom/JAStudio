using System;

namespace JAStudio.Audio;

public sealed partial class NoAudioOutput
{
   /// <summary>A player that plays nothing it's given, and holds nothing to release.</summary>
   sealed class PlayingNothing : IDisposableAudioPlayer
   {
      public void Play(ReadOnlyMemory<byte> audioFile) {}

      public void Dispose() {}
   }
}
