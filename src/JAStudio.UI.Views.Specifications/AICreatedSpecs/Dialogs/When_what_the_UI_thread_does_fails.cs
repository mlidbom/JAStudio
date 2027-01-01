using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.LogicalTree;
using Avalonia.Threading;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Studying;
using JAStudio.UI.Utils;
using Xunit;

// ReSharper disable InconsistentNaming

namespace JAStudio.UI.Views.Specifications.AICreatedSpecs.Dialogs;

/// <summary>
/// What the UI thread does fails, as a click's handler does, while the standalone JAStudio shows what fails there<br/>
/// (<see cref="AvaloniaUnhandledExceptionHandler.ShowWhatFailsOnTheUIThread"/>): a window shows it, and the UI thread runs on, where the standalone JAStudio<br/>
/// ended until 2026-12-11. That Anki can't be used right now, as for opening a note in Anki's browser while Anki isn't running, is a message, not a<br/>
/// failure (<see cref="SRSCannotBeUsedNowException"/>).
/// </summary>
public abstract class When_what_the_UI_thread_does_fails : SpecificationOpeningWindows, IAIGeneratedSpec
{
   readonly IDisposable _showingWhatFails;

   /// <summary>The window that shows the failure.</summary>
   protected Window TheWindow { get; }

   protected When_what_the_UI_thread_does_fails(Exception whatTheWorkThrows)
   {
      _showingWhatFails = Desktop.Run(() => new AvaloniaUnhandledExceptionHandler().ShowWhatFailsOnTheUIThread(Dispatcher.UIThread));
      Desktop.Run(() => Dispatcher.UIThread.Post(() => throw whatTheWorkThrows));
      Desktop.WaitUntil(() => Desktop.Windows.Count > 0, "a window showed the failure");
      TheWindow = Desktop.Windows.Single();
   }

   protected string WhatTheWindowSays() => Desktop.Run(() => string.Join("\n", TheWindow.GetLogicalDescendants().OfType<TextBlock>().Select(it => it.Text)));

   [Fact] public void the_UI_thread_runs_on() => Desktop.Run(() =>
   {
      var ran = false;
      Dispatcher.UIThread.Invoke(() => ran = true);
      return ran;
   }).Must().BeTrue();

   public class because_Anki_is_not_running : When_what_the_UI_thread_does_fails
   {
      public because_Anki_is_not_running() : base(new SRSCannotBeUsedNowException("Anki isn't running, or has no profile open, as this specification pretends.")) =>
         Desktop.SaveScreenshot(TheWindow, "AnkiCannotBeUsedRightNow");

      [XF] public void a_message_says_that_Anki_cannot_be_used_right_now() => Desktop.Run(() => TheWindow.Title).Must().Be("Anki can't be used right now");
      [XF] public void it_says_why() => WhatTheWindowSays().Must().Contain("Anki isn't running, or has no profile open, as this specification pretends.");
      [XF] public void it_says_that_nothing_was_changed() => WhatTheWindowSays().Must().Contain("Nothing was changed.");
   }

   public class because_of_a_bug : When_what_the_UI_thread_does_fails
   {
      public because_of_a_bug() : base(new InvalidOperationException("A bug in a click's handler.")) => Desktop.SaveScreenshot(TheWindow, "SomethingFailed");

      [XF] public void a_window_says_that_something_failed() => Desktop.Run(() => TheWindow.Title).Must().Be("Something failed");
      [XF] public void it_shows_the_failure() => WhatTheWindowSays().Must().Contain("InvalidOperationException: A bug in a click's handler.");
      [XF] public void it_says_that_JAStudio_keeps_running() => WhatTheWindowSays().Must().Contain("JAStudio keeps running");
   }

   public override void Dispose()
   {
      _showingWhatFails.Dispose();
      base.Dispose();
      GC.SuppressFinalize(this);
   }
}
