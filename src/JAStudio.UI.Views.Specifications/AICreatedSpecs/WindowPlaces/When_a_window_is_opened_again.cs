using Avalonia;
using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.UI.Views.Importing;

// ReSharper disable InconsistentNaming

namespace JAStudio.UI.Views.Specifications.AICreatedSpecs.WindowPlaces;

/// <summary>
/// The import profiles window, opened as from the workspace's main menu, left somewhere by closing it, then opened again.<br/>
/// The desktop has one screen, 1920×1280 pixels.
/// </summary>
public class When_a_window_is_opened_again : SpecificationOpeningWindows, IAIGeneratedSpec
{
   /// <summary>Opens the window, drags it to <paramref name="topLeft"/>, and its edges until it's 900×500, and returns it.</summary>
   private protected ImportProfilesWindow OpenItAt(PixelPoint topLeft)
   {
      var window = Desktop.Run(() => ImportProfilesWindow.Open(Services));
      Desktop.GetFrame(window).MoveTo(topLeft);
      Desktop.GetFrame(window).ResizeTo(new Size(900, 500));
      return window;
   }

   /// <summary>Closes <paramref name="window"/> where it is, and returns it opened again.</summary>
   private protected ImportProfilesWindow CloseItThenOpenItAgain(Window window)
   {
      Desktop.Run(window.Close);
      return Desktop.Run(() => ImportProfilesWindow.Open(Services));
   }

   public class after_being_left_on_the_screen : When_a_window_is_opened_again
   {
      readonly ImportProfilesWindow _openedAgain;

      public after_being_left_on_the_screen() => _openedAgain = CloseItThenOpenItAgain(OpenItAt(new PixelPoint(300, 200)));

      [XF] public void it_opens_where_it_was_left() => Desktop.Run(() => _openedAgain.Position).Must().Be(new PixelPoint(300, 200));
      [XF] public void it_has_the_size_it_was_left_with() => Desktop.Run(() => _openedAgain.ClientSize).Must().Be(new Size(900, 500));
   }

   public class after_being_left_minimized : When_a_window_is_opened_again
   {
      readonly ImportProfilesWindow _openedAgain;

      public after_being_left_minimized()
      {
         var window = OpenItAt(new PixelPoint(300, 200));
         Desktop.GetFrame(window).ClickMinimizeButton();
         _openedAgain = CloseItThenOpenItAgain(window);
      }

      [XF] public void it_opens_where_it_was_before_it_was_minimized() => Desktop.Run(() => _openedAgain.Position).Must().Be(new PixelPoint(300, 200));
      [XF] public void it_has_the_size_it_had_before_it_was_minimized() => Desktop.Run(() => _openedAgain.ClientSize).Must().Be(new Size(900, 500));
   }

   public class after_being_left_maximized : When_a_window_is_opened_again
   {
      readonly ImportProfilesWindow _openedAgain;

      public after_being_left_maximized()
      {
         var window = OpenItAt(new PixelPoint(300, 200));
         Desktop.GetFrame(window).ClickMaximizeButton();
         _openedAgain = CloseItThenOpenItAgain(window);
      }

      [XF] public void it_opens_maximized() => Desktop.Run(() => _openedAgain.WindowState).Must().Be(WindowState.Maximized);

      public class and_is_then_no_longer_maximized : after_being_left_maximized
      {
         public and_is_then_no_longer_maximized() => Desktop.GetFrame(_openedAgain).ClickMaximizeButton();

         [XF] public void it_is_where_it_was_before_it_was_maximized() => Desktop.Run(() => _openedAgain.Position).Must().Be(new PixelPoint(300, 200));
      }
   }

   public class after_being_left_on_a_screen_that_is_no_longer_connected : When_a_window_is_opened_again
   {
      readonly ImportProfilesWindow _openedAgain;

      public after_being_left_on_a_screen_that_is_no_longer_connected()
      {
         var window = OpenItAt(new PixelPoint(300, 200));
         Desktop.Run(() => window.Position = new PixelPoint(5000, 200)); // Not dragged there: the desktop has no second screen to drag it to.
         _openedAgain = CloseItThenOpenItAgain(window);
      }

      [XF] public void it_opens_on_the_connected_screen() => Desktop.Run(() => _openedAgain.Screens.ScreenFromPoint(_openedAgain.Position)).Must().NotBeNull();
   }
}
