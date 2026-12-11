using System;
using Compze.Internals.Logging;
using JAStudio.Core.TaskRunners;

namespace JAStudio.HeadlessHost;

/// <summary>
/// Writes an exception nothing else handled, such as one thrown by a background task, to the log, which the MCP gateway keeps of the process, and<br/>
/// throws it on: the headless JAStudio has no UI to show it in.
/// </summary>
/// <remarks>review-naming: HeadlessUnhandledExceptionHandler was HeadlessFatalErrorHandler (Claude, 2026-12-11), with <see cref="IUnhandledExceptionHandler"/>.</remarks>
class HeadlessUnhandledExceptionHandler : IUnhandledExceptionHandler
{
   static readonly ILogger Log = CompzeLogger.For<HeadlessUnhandledExceptionHandler>();

   public void Handle(Exception exception)
   {
      Log.Error(exception, "An exception nothing in the headless JAStudio handled.");
      throw new InvalidOperationException("An exception nothing in the headless JAStudio handled.", exception);
   }
}
