using System.Collections.Generic;
using Avalonia;
using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.UI.WindowPlaces;

// ReSharper disable InconsistentNaming

namespace JAStudio.UI.Views.Specifications.AICreatedSpecs.WindowPlaces;

/// <summary>
/// A window whose place a <see cref="WindowPlaceKeeper"/> keeps, as the workspace window's is, shown, left by the user, then shown where it was,<br/>
/// as the workspace window is when it's brought to the front, such as when a note is opened in it from Anki.<br/>
/// Windows itself shows a window that was hidden where it was before it was maximized or snapped: it's shown as it was only if the keeper brings it back so.
/// </summary>
public class When_a_window_is_shown_where_it_was : SpecificationOpeningWindows, IAIGeneratedSpec
{
   /// <summary>The window's state, and where it is.</summary>
   private protected record WhereTheWindowIs(WindowState State, PixelPoint TopLeft, Size ClientSize);

   private protected readonly Window TheWindow;
   readonly WindowPlaceKeeper _keeper;

   public When_a_window_is_shown_where_it_was()
   {
      TheWindow = Desktop.Run(() => new Window());
      _keeper = Desktop.Run(() => WindowPlaceKeeper.KeepThePlaceOf(TheWindow, Services));
      Desktop.Run(TheWindow.Show);
   }

   private protected void ShowItWhereItWas()
   {
      Desktop.Run(_keeper.ShowItWhereItWas);
      Desktop.WaitUntilIdle();
   }

   private protected WhereTheWindowIs WhereItIs() => Desktop.Run(() => new WhereTheWindowIs(TheWindow.WindowState, TheWindow.Position, TheWindow.ClientSize));

   public class after_being_maximized : When_a_window_is_shown_where_it_was
   {
      readonly WhereTheWindowIs _whereItWasBeforeItWasMaximized;

      protected after_being_maximized()
      {
         _whereItWasBeforeItWasMaximized = WhereItIs();
         Desktop.GetFrame(TheWindow).ClickMaximizeButton();
      }

      public class then_minimized : after_being_maximized
      {
         public then_minimized()
         {
            Desktop.GetFrame(TheWindow).ClickMinimizeButton();
            ShowItWhereItWas();
         }

         [XF] public void it_is_maximized() => WhereItIs().State.Must().Be(WindowState.Maximized);
      }

      public class then_hidden : after_being_maximized
      {
         public then_hidden()
         {
            Desktop.Run(TheWindow.Hide);
            ShowItWhereItWas();
         }

         [XF] public void it_is_maximized() => WhereItIs().State.Must().Be(WindowState.Maximized);

         public class then_restored_and_hidden_again : then_hidden
         {
            public then_restored_and_hidden_again()
            {
               Desktop.GetFrame(TheWindow).ClickMaximizeButton(); // Restores the window: it's maximized.
               Desktop.Run(TheWindow.Hide);
               ShowItWhereItWas();
            }

            [XF] public void it_is_where_it_was_before_it_was_maximized() => WhereItIs().Must().Be(_whereItWasBeforeItWasMaximized);
         }
      }
   }

   public class after_being_snapped_to_the_right_half_of_the_screen : When_a_window_is_shown_where_it_was
   {
      readonly WhereTheWindowIs _whereItWasSnapped;

      protected after_being_snapped_to_the_right_half_of_the_screen()
      {
         Desktop.GetFrame(TheWindow).SnapToRightHalf();
         _whereItWasSnapped = WhereItIs();
      }

      public class then_minimized : after_being_snapped_to_the_right_half_of_the_screen
      {
         public then_minimized()
         {
            Desktop.GetFrame(TheWindow).ClickMinimizeButton();
            ShowItWhereItWas();
         }

         [XF] public void it_is_where_it_was_snapped() => WhereItIs().Must().Be(_whereItWasSnapped);
      }

      public class then_hidden : after_being_snapped_to_the_right_half_of_the_screen
      {
         public then_hidden()
         {
            Desktop.Run(TheWindow.Hide);
            ShowItWhereItWas();
         }

         [XF] public void it_is_where_it_was_snapped() => WhereItIs().Must().Be(_whereItWasSnapped);
      }
   }

   public class while_it_shows_where_it_was : When_a_window_is_shown_where_it_was
   {
      readonly List<PixelPoint> _movesWhileShownWhereItWas = [];

      public while_it_shows_where_it_was()
      {
         Desktop.GetFrame(TheWindow).MoveTo(new PixelPoint(300, 200));
         Desktop.GetFrame(TheWindow).ResizeTo(new Size(900, 500));
         Desktop.Run(() => TheWindow.PositionChanged += (_, moved) => _movesWhileShownWhereItWas.Add(moved.Point));
         ShowItWhereItWas();
      }

      [XF] public void it_is_not_moved() => _movesWhileShownWhereItWas.Must().BeEmpty();
   }
}
