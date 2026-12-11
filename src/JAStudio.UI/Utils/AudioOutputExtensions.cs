using Avalonia.Controls;
using JAStudio.Audio;

namespace JAStudio.UI.Utils;

/// <summary>How a window plays audio: through a player of its own on the services' <see cref="IAudioOutput"/>, disposed as the window closes.</summary>
static class AudioOutputExtensions
{
   extension(IAudioOutput output)
   {
      /// <summary>
      /// Opens a player of <paramref name="window"/>'s own on this output, and disposes it as the window closes: that stops what it plays, and<br/>
      /// releases what it plays on. The window, and the view models it lends the player to, see only the <see cref="IAudioPlayer"/>.
      /// </summary>
      internal IAudioPlayer OpenAPlayerFor(Window window)
      {
         var player = output.OpenAPlayer();
         window.Closed += (_, _) => player.Dispose();
         return player;
      }
   }
}
