using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;

namespace JAStudio.Mcp.Specifications.Tools.Screen;

/// <summary>
/// A window the specifications of the screen-tools drive: a check box, a text box, a button that counts its clicks, a combo box, whose<br/>
/// drop-down list is a popup, and an auto-complete box, whose suggestions are a popup that closes when the box loses the keyboard.<br/>
/// Made and used on the UI thread.
/// </summary>
public sealed class WindowToDrive : Window
{
   public const string TheTitle = "A window to drive";

   WindowToDrive(string title)
   {
      Title = title;
      Width = 400;
      Height = 360;
      Button.Click += (_, _) => Clicks++;
      Button.AddHandler(PointerPressedEvent, (_, press) => (ModifiersHeldAtTheLastPress, ClickCountOfTheLastPress) = (press.KeyModifiers, press.ClickCount), RoutingStrategies.Tunnel);
      Content = new StackPanel { Children = { CheckBox, TextBox, Button, ComboBox, AutoCompleteBox } };
   }

   public CheckBox CheckBox { get; } = new() { Content = "A check box" };
   public TextBox TextBox { get; } = new() { Width = 200 };
   public Button Button { get; } = new() { Content = "Count the clicks" };
   public ComboBox ComboBox { get; } = new() { ItemsSource = new[] { "First", "Second" }, Width = 200 };

   public AutoCompleteBox AutoCompleteBox { get; } = new() { ItemsSource = new[] { "apple", "apricot", "banana" }, MinimumPrefixLength = 1, Width = 200, PlaceholderText = "Type a fruit" };

   /// <summary>How many times <see cref="Button"/> has been clicked.</summary>
   public int Clicks { get; private set; }

   /// <summary>The modifier keys held as a mouse button was last pressed on <see cref="Button"/>.</summary>
   public KeyModifiers ModifiersHeldAtTheLastPress { get; private set; }

   /// <summary>Which click in a row the last press of a mouse button on <see cref="Button"/> was: 2 for the second of a double click.</summary>
   public int ClickCountOfTheLastPress { get; private set; }

   /// <summary>A window to drive, titled <paramref name="title"/>, shown at the top left of the screen.</summary>
   public static WindowToDrive Shown(string title = TheTitle)
   {
      var window = new WindowToDrive(title);
      window.Show();
      return window;
   }
}
