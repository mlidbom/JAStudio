using System;
using System.Collections.Concurrent;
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
   /// <summary>
   /// Every window that opens while the specification runs, whichever specification opened it: the specifications run in parallel, on the one UI<br/>
   /// thread. Each specification finds its own by the failure's message, which is its own.
   /// </summary>
   readonly ConcurrentQueue<Window> _windowsOpened = new();
   readonly IDisposable _followingTheWindowsThatOpen;
   readonly IDisposable _showingWhatFails;
   readonly string _messageOfTheFailure;

   protected When_what_the_UI_thread_does_fails(Exception whatTheWorkThrows)
   {
      _messageOfTheFailure = whatTheWorkThrows.Message;
      _followingTheWindowsThatOpen = OnTheUIThread(() => Window.WindowOpenedEvent.AddClassHandler<Window>((window, _) => _windowsOpened.Enqueue(window)));
      _showingWhatFails = OnTheUIThread(() => new AvaloniaUnhandledExceptionHandler().ShowWhatFailsOnTheUIThread(Dispatcher.UIThread));
      OnTheUIThread(() => Dispatcher.UIThread.Post(() => throw whatTheWorkThrows));
      WaitUntil(() => TheWindowShowingIt() != null);
   }

   /// <summary>
   /// The first window that shows this specification's failure, or null while none has opened. Another specification of this class that runs<br/>
   /// meanwhile shows what fails on the UI thread too, and may open a second.
   /// </summary>
   protected Window? TheWindowShowingIt() => TheWindowsShowingIt().FirstOrDefault();

   Window[] TheWindowsShowingIt() => OnTheUIThread(() => _windowsOpened.Where(it => WhatItSays(it).Contains(_messageOfTheFailure, StringComparison.Ordinal)).ToArray());

   protected string WhatTheWindowSays() => OnTheUIThread(() => WhatItSays(TheWindowShowingIt()!));

   static string WhatItSays(Window window) => string.Join("\n", window.GetLogicalDescendants().OfType<TextBlock>().Select(it => it.Text));

   [Fact] public void the_UI_thread_runs_on() => OnTheUIThread(() =>
   {
      var ran = false;
      Dispatcher.UIThread.Invoke(() => ran = true);
      return ran;
   }).Must().BeTrue();

   public class because_Anki_is_not_running : When_what_the_UI_thread_does_fails
   {
      public because_Anki_is_not_running() : base(new SRSCannotBeUsedNowException("Anki isn't running, or has no profile open, as this specification pretends.")) =>
         Render(TheWindowShowingIt()!, "AnkiCannotBeUsedRightNow");

      [XF] public void a_message_says_that_Anki_cannot_be_used_right_now() => OnTheUIThread(() => TheWindowShowingIt()!.Title).Must().Be("Anki can't be used right now");
      [XF] public void it_says_why() => WhatTheWindowSays().Must().Contain("Anki isn't running, or has no profile open, as this specification pretends.");
      [XF] public void it_says_that_nothing_was_changed() => WhatTheWindowSays().Must().Contain("Nothing was changed.");
   }

   public class because_of_a_bug : When_what_the_UI_thread_does_fails
   {
      public because_of_a_bug() : base(new InvalidOperationException("A bug in a click's handler.")) => Render(TheWindowShowingIt()!, "SomethingFailed");

      [XF] public void a_window_says_that_something_failed() => OnTheUIThread(() => TheWindowShowingIt()!.Title).Must().Be("Something failed");
      [XF] public void it_shows_the_failure() => WhatTheWindowSays().Must().Contain("InvalidOperationException: A bug in a click's handler.");
      [XF] public void it_says_that_JAStudio_keeps_running() => WhatTheWindowSays().Must().Contain("JAStudio keeps running");
   }

   public override void Dispose()
   {
      _showingWhatFails.Dispose();
      _followingTheWindowsThatOpen.Dispose();
      OnTheUIThread(() => TheWindowsShowingIt().ToList().ForEach(it => it.Close()));
      base.Dispose();
      GC.SuppressFinalize(this);
   }
}
