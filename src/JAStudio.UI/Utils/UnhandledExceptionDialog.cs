using System;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Compze.Underscore;

namespace JAStudio.UI.Utils;

/// <summary>
/// The window that shows a person a failure nothing else handled (<see cref="AvaloniaUnhandledExceptionHandler"/>), such as a bug in what a click started:<br/>
/// what failed, and that JAStudio keeps running, though what failed may be left half done. The log has the whole failure.
/// </summary>
/// <remarks>
/// One is open at a time: a failure while one is open goes only to the log. Otherwise a failure that repeats, as one in drawing a window does, would<br/>
/// open a window each time.
/// </remarks>
/// <remarks>review-naming: UnhandledExceptionDialog was FatalErrorDialog (Claude, 2026-12-11): JAStudio keeps running after it.</remarks>
class UnhandledExceptionDialog : Window
{
   static bool _oneIsOpen;

   UnhandledExceptionDialog(Exception exception)
   {
      Title = "Something failed";
      Width = 500;
      MinHeight = 200;
      SizeToContent = SizeToContent.Height;
      CanResize = false;
      WindowStartupLocation = WindowStartupLocation.CenterScreen;

      var whatFailed = TheFailureItself(exception);
      Content = new StackPanel
                {
                   Margin = new Thickness(20),
                   Spacing = 14,
                   Children =
                   {
                      new TextBlock
                      {
                         Text = "Something failed",
                         FontWeight = FontWeight.Bold,
                         FontSize = 16
                      },
                      new TextBlock
                      {
                         Text = "JAStudio keeps running, but what failed may be left half done. If JAStudio then behaves strangely, restart it.\nJAStudio's log has the whole failure.",
                         TextWrapping = TextWrapping.Wrap
                      },
                      new TextBlock
                      {
                         Text = whatFailed.GetType().Name + ": " + whatFailed.Message,
                         TextWrapping = TextWrapping.Wrap,
                         Foreground = Brushes.DarkRed,
                         FontFamily = new FontFamily("Consolas, Courier New, monospace"),
                         FontSize = 12
                      },
                      new Button
                      {
                         Content = "OK",
                         Width = 80,
                         HorizontalAlignment = HorizontalAlignment.Right,
                         IsDefault = true
                      }._mutate(it => it.Click += (_, _) => Close())
                   }
                };
      Closed += (_, _) => _oneIsOpen = false;
   }

   /// <summary>Shows <paramref name="exception"/>, unless a window showing a failure is open already. Called on the UI thread.</summary>
   public static void Show(Exception exception)
   {
      if(_oneIsOpen) return;

      _oneIsOpen = true;
      new UnhandledExceptionDialog(exception).Show();
   }

   /// <summary>
   /// <paramref name="exception"/>, or the failure it wraps when it only says that a method called through reflection failed, as a click's handler<br/>
   /// bound in XAML is: its own message says nothing of what failed.
   /// </summary>
   static Exception TheFailureItself(Exception exception) =>
      exception is TargetInvocationException { InnerException: {} failure } ? TheFailureItself(failure) : exception;
}
