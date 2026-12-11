using System;
using Avalonia.Threading;
using Compze.Internals.Logging;
using Compze.SystemCE;
using JAStudio.Core.Studying;
using JAStudio.Core.TaskRunners;

namespace JAStudio.UI.Utils;

/// <summary>
/// Shows the person a failure nothing else handled, such as a background task's, in a window of its own, and JAStudio keeps running. When it's that<br/>
/// Anki can't be used right now (<see cref="SRSCannotBeUsedNowException"/>), such as for opening a note in Anki's browser while Anki isn't running,<br/>
/// it's no failure: a message says why, and that nothing was changed. Each is written to the log.
/// </summary>
/// <remarks>
/// It also shows what fails in the UI thread's own work, such as a click's handler, once told to (<see cref="ShowWhatFailsOnTheUIThread"/>): Magnus,<br/>
/// 2026-12-11, "JAStudio considers Anki an entirely optional studying addon, NOT a required runtime dependency". Until then such a failure ended<br/>
/// the standalone JAStudio.
/// </remarks>
/// <remarks>review-naming: AvaloniaUnhandledExceptionHandler was AvaloniaFatalErrorHandler (Claude, 2026-12-11), with <see cref="IUnhandledExceptionHandler"/>.</remarks>
public class AvaloniaUnhandledExceptionHandler : IUnhandledExceptionHandler
{
   static readonly ILogger Log = CompzeLogger.For<AvaloniaUnhandledExceptionHandler>();

   public void Handle(Exception exception)
   {
      if(SRSCannotBeUsedNowException.AmongTheCausesOf(exception) is {} ankiCannotBeUsedNow)
      {
         Log.Info($"Told the person that Anki can't be used right now: {ankiCannotBeUsedNow.Why}");
         Dispatcher.UIThread.Post(() => MessageDialog.ShowCentredOnTheScreen("Anki can't be used right now", WhatToTellThePerson(ankiCannotBeUsedNow)));
      }
      else
      {
         Log.Error(exception, "Shown to the person: a failure nothing else handled.");
         Dispatcher.UIThread.Post(() => UnhandledExceptionDialog.Show(exception));
      }
   }

   /// <summary>
   /// Has what fails in the work of the UI thread, whose dispatcher is <paramref name="uiThread"/>, shown (<see cref="Handle"/>) rather than end<br/>
   /// JAStudio: what a click, a key or a menu item starts, and whatever else is posted to it. Called on the UI thread, once Avalonia is set up. It<br/>
   /// lasts until the returned showing is disposed.
   /// </summary>
   /// <remarks>
   /// Avalonia's dispatcher catches what its work throws, and raises <see cref="Dispatcher.UnhandledException"/>. Unless that is handled, the exception<br/>
   /// goes on, and as nothing else handles it, the process ends.
   /// </remarks>
   public IDisposable ShowWhatFailsOnTheUIThread(Dispatcher uiThread)
   {
      uiThread.UnhandledException += Show;
      return new Disposable(() => uiThread.UnhandledException -= Show);

      void Show(object? sender, DispatcherUnhandledExceptionEventArgs failure)
      {
         Handle(failure.Exception);
         failure.Handled = true;
      }
   }

   static string WhatToTellThePerson(SRSCannotBeUsedNowException ankiCannotBeUsedNow) =>
      $"""
       {ankiCannotBeUsedNow.Why}

       Nothing was changed. Start Anki, or let it finish what it is doing, then try again.
       """;
}
