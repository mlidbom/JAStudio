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
/// it shows near the window's bottom. That it goes by itself isn't specified: the headless platform's timers don't run on their own.
/// </summary>
public class When_a_passing_message_is_shown_over_a_window : SpecificationOpeningWindows, IAIGeneratedSpec
{
   readonly Window _owner;

   public When_a_passing_message_is_shown_over_a_window()
   {
      _owner = Open(() =>
      {
         var window = new Window { Width = 800, Height = 600 };
         window.Show();
         return window;
      });
      OnTheUIThread(() => PassingMessage.ShowOver(_owner, "Reparsed sentences matching: 帰る", TimeSpan.FromSeconds(30)));
   }

   Window? TheMessage() => OnTheUIThread(() => _owner.OwnedWindows.SingleOrDefault());

   [XF] public void it_is_shown_over_the_window() => OnTheUIThread(() => TheMessage()?.IsVisible ?? false).Must().BeTrue();

   [XF] public void it_renders() => Render(TheMessage()!, "PassingMessage").Must().NotBeNull();
}
