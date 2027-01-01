using System;
using System.Linq;
using Avalonia.Controls;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.UI.Utils;

// ReSharper disable InconsistentNaming

namespace JAStudio.UI.Views.Specifications.AICreatedSpecs.Dialogs;

/// <summary>
/// A passing message (<see cref="PassingMessage"/>), shown over a window, as the workspace shows that the sentences matching a text were reparsed:<br/>
/// it shows near the window's bottom, and goes by itself.
/// </summary>
public class When_a_passing_message_is_shown_over_a_window : SpecificationOpeningWindows, IAIGeneratedSpec
{
   readonly Window _owner;

   protected When_a_passing_message_is_shown_over_a_window() => _owner = Desktop.Run(() =>
   {
      var window = new Window { Width = 800, Height = 600 };
      window.Show();
      return window;
   });

   void ShowTheMessageFor(TimeSpan time) => Desktop.Run(() => PassingMessage.ShowOver(_owner, "Reparsed sentences matching: 帰る", time));

   Window? TheMessage() => Desktop.Run(() => _owner.OwnedWindows.SingleOrDefault());

   public class for_longer_than_the_specification_takes : When_a_passing_message_is_shown_over_a_window
   {
      public for_longer_than_the_specification_takes() => ShowTheMessageFor(TimeSpan.FromMinutes(5));

      [XF] public void it_is_shown_over_the_window() => Desktop.Run(() => TheMessage()?.IsVisible ?? false).Must().BeTrue();

      [XF] public void it_renders() => Desktop.SaveScreenshot(TheMessage()!, "PassingMessage").Must().NotBeNull();
   }

   public class for_a_tenth_of_a_second : When_a_passing_message_is_shown_over_a_window
   {
      public for_a_tenth_of_a_second() => ShowTheMessageFor(TimeSpan.FromMilliseconds(100));

      [XF] public void it_goes_by_itself() => Desktop.WaitUntil(() => TheMessage() == null, "the message had gone by itself");
   }
}
