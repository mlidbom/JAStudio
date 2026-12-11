using System;
using System.Threading.Tasks;
using Compze.Threading.Tasks;

namespace JAStudio.Core.TaskRunners;

/// <summary>
/// Where an exception nothing else handled goes, such as one thrown by a background task, or by what a click starts: it's written to the log, and<br/>
/// each host does with it what suits it. The standalone JAStudio shows it to the person and keeps running (<c>AvaloniaUnhandledExceptionHandler</c>),<br/>
/// the headless JAStudio throws it on (<c>HeadlessUnhandledExceptionHandler</c>), and the specifications fail with it<br/>
/// (<see cref="RethrowingUnhandledExceptionHandler"/>). What hands it an exception logs nothing itself.
/// </summary>
/// <remarks>
/// review-naming: IUnhandledExceptionHandler was IFatalErrorHandler (Claude, 2026-12-11), and its implementations were AvaloniaFatalErrorHandler,<br/>
/// HeadlessFatalErrorHandler and RethrowingFatalErrorHandler: since the standalone JAStudio keeps running after one, "fatal" said less than the truth.
/// </remarks>
public interface IUnhandledExceptionHandler
{
   void Handle(Exception exception);

   /// <summary>Runs <paramref name="action"/>, and gives an exception it throws to <see cref="Handle"/> instead of letting it propagate.</summary>
   /// <remarks>
   /// For code whose caller would swallow the exception.<br/>
   /// Avalonia's bindings do that to a view model's property setter: <c>BindingExpression.WriteValueToSource</c> catches every exception the setter throws<br/>
   /// and silently drops the change. So a setter that writes to a note runs the write through this, and its exceptions reach the user.
   /// </remarks>
   void HandleExceptionsFrom(Action action)
   {
      try
      {
         action();
      }
#pragma warning disable CA1031 // Where failures are surfaced: the caller, such as an Avalonia binding, would swallow every exception, so Handle shows it to the user instead.
      catch(Exception exception)
#pragma warning restore CA1031
      {
         Handle(exception);
      }
   }

   /// <summary>Starts <paramref name="asyncWork"/> without waiting for it to finish, and gives an exception it throws to <see cref="Handle"/>.</summary>
   /// <remarks>
   /// For work a UI event starts and nothing awaits, such as the search the search editor runs again after each change.<br/>
   /// An exception from such work would otherwise go unnoticed.
   /// </remarks>
   async void StartAndHandleExceptionsFrom(Func<Task> asyncWork)
   {
      try
      {
         await asyncWork().caf();
      }
#pragma warning disable CA1031 // Where failures are surfaced: nothing awaits this work, so Handle shows every exception it throws to the user.
      catch(Exception exception)
#pragma warning restore CA1031
      {
         Handle(exception);
      }
   }
}
