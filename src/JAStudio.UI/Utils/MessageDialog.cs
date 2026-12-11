using Avalonia.Controls;

namespace JAStudio.UI.Utils;

/// <summary>
/// A dialog that tells a person something, with an OK button that closes it, as Enter and Esc do (<see cref="DialogWithAMessage{TResult}"/>):<br/>
/// modal over a window (<see cref="ShowOver"/>), or centred on the screen when no window of JAStudio's is what it's about<br/>
/// (<see cref="ShowCentredOnTheScreen"/>).
/// </summary>
static class MessageDialog
{
   const double Width = 400;

   /// <summary>Shows the dialog modally, centred over <paramref name="owner"/>, and returns at once, rather than when the dialog closes.</summary>
   public static void ShowOver(Window owner, string title, string message) =>
      DialogWithAMessage<bool>.ShowModallyOver(owner, title, message, Width, [("OK", Result: true)]);

   /// <summary>Shows the dialog centred on the screen, and returns at once, rather than when the dialog closes.</summary>
   public static void ShowCentredOnTheScreen(string title, string message) =>
      _ = DialogWithAMessage<bool>.ShowCentredOnTheScreenAsync(title, message, Width, [("OK", Result: true)]);
}
