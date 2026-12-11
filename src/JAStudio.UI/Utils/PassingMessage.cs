using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace JAStudio.UI.Utils;

/// <summary>
/// A message that shows for a few seconds near the bottom of a window, then goes by itself, such as that the sentences matching a text were<br/>
/// reparsed: it takes neither the keyboard nor a click, and needs no answer.
/// </summary>
/// <remarks>
/// A window of its own, owned by the window it shows over, rather than a part of that window: a part would be drawn under the native web views<br/>
/// of the workspace's tabs, which cover what Avalonia draws in their place. Until 2026-12-11 such a message showed in Anki's tooltip, which needed<br/>
/// Anki running.
/// </remarks>
sealed class PassingMessage : Window
{
   const double SpaceAboveTheOwnersBottom = 60;

   readonly Window _owner;

   PassingMessage(Window owner, string message, TimeSpan shownFor)
   {
      _owner = owner;
      WindowDecorations = WindowDecorations.None;
      ShowActivated = false;
      ShowInTaskbar = false;
      CanResize = false;
      SizeToContent = SizeToContent.WidthAndHeight;
      Background = Brushes.Transparent;
      Content = new Border
                {
                   Background = new SolidColorBrush(Color.FromRgb(0x33, 0x33, 0x33)),
                   CornerRadius = new CornerRadius(6),
                   Padding = new Thickness(16, 10),
                   Child = new TextBlock { Text = message, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap, MaxWidth = 600 }
                };

      Opened += (_, _) => PlaceNearTheOwnersBottom();
      var closingOnceItsTimeIsUp = DispatcherTimer.RunOnce(Close, shownFor);
      Closed += (_, _) => closingOnceItsTimeIsUp.Dispose(); // closed before its time is up, as with its owner
   }

   /// <summary>Shows <paramref name="message"/> over <paramref name="owner"/> for <paramref name="shownFor"/>. Called on the UI thread.</summary>
   public static void ShowOver(Window owner, string message, TimeSpan shownFor) => new PassingMessage(owner, message, shownFor).Show(owner);

   /// <summary>Centres it across the owner, a little above the owner's bottom edge.</summary>
   void PlaceNearTheOwnersBottom()
   {
      var scaling = _owner.RenderScaling;
      var ownersSize = PixelSize.FromSize(_owner.ClientSize, scaling);
      var ownSize = PixelSize.FromSize(ClientSize, scaling);
      Position = new PixelPoint(_owner.Position.X + (ownersSize.Width - ownSize.Width) / 2,
                                _owner.Position.Y + ownersSize.Height - ownSize.Height - (int)(SpaceAboveTheOwnersBottom * scaling));
   }
}
