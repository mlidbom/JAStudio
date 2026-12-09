using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Compze.Internals.Logging;
using Compze.Threading;
using Compze.Internals.SystemCE.ThreadingCE.TasksCE;
using Compze.Threading.Tasks;

namespace JAStudio.Core.TaskRunners;

/// <summary>Executes an action on background threads, logs on exceptions, and invokes fatal error to surface the error to the UI.</summary>
public sealed class BackgroundTaskManager : IDisposable
{
   static readonly ILogger Log = CompzeLogger.For<BackgroundTaskManager>();
   readonly IFatalErrorHandler _fatalErrorHandler;
   readonly IMonitor _monitor = IMonitor.New();
   readonly List<Task> _pendingTasks = [];

   internal BackgroundTaskManager(IFatalErrorHandler fatalErrorHandler) => _fatalErrorHandler = fatalErrorHandler;

   /// <summary> Run an action on a background thread and guarantee that exceptions will be surfaced. </summary>
   public void Run(Action action)
   {
      var task = TaskCE.RunAsync(() =>
      {
         try
         {
            action();
         }
#pragma warning disable CA1031 // A background task's entry point, where failures are surfaced: HandleException shows every exception to the user, as the code standard on defensive coding asks.
         catch(Exception ex)
#pragma warning restore CA1031
         {
            HandleException(ex);
         }
      });

      TrackTask(task);
   }

   /// <summary> Run an async action on a background thread and guarantee that exceptions will be surfaced. </summary>
   public void RunAsync(Func<Task> action)
   {
      var task = TaskCE.RunAsync(async () =>
      {
         try
         {
            await action().caf();
         }
#pragma warning disable CA1031 // A background task's entry point, where failures are surfaced: HandleException shows every exception to the user, as the code standard on defensive coding asks.
         catch(Exception ex)
#pragma warning restore CA1031
         {
            HandleException(ex);
         }
      });

      TrackTask(task);
   }

   void TrackTask(Task task)
   {
      _monitor.Locked(() => _pendingTasks.Add(task));
      task.ContinueWith(_ => _monitor.Locked(() => _pendingTasks.Remove(task)), TaskScheduler.Default);
   }

   void HandleException(Exception ex)
   {
      Log.Error(ex, "Unhandled exception in background task:");
      _fatalErrorHandler.Handle(ex);
   }

   /// <summary>
   /// Waits until every background task has finished, those included that the tasks it waits for start meanwhile, and throws what any of them<br/>
   /// threw that the fatal error handler passed on.
   /// </summary>
   /// <remarks>It holds no lock while it waits: a task that starts another task, or finishes, takes the lock that guards the pending tasks.</remarks>
   internal void WaitUntilEveryTaskHasFinished()
   {
      while(TakeThePendingTasks() is { Length: > 0 } pendingTasks)
         Task.WaitAll(pendingTasks);
   }

   /// <summary>Waits until every background task has finished (<see cref="WaitUntilEveryTaskHasFinished"/>).</summary>
   public void Dispose() => WaitUntilEveryTaskHasFinished();

   Task[] TakeThePendingTasks() => _monitor.Locked(() =>
   {
      var pendingTasks = _pendingTasks.Where(it => !it.IsCompleted).ToArray();
      _pendingTasks.Clear();
      return pendingTasks;
   });
}
