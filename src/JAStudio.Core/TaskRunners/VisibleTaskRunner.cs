using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Compze.Internals.Logging;
using Compze.Internals.SystemCE.ThreadingCE.TasksCE;
using Compze.Threading.Tasks;

namespace JAStudio.Core.TaskRunners;

/// <summary>Task progress runner that shows live progress in the UI: in the panel of its <paramref name="scope"/> in the progress dialog.</summary>
class VisibleTaskRunner(DialogProgressPresenter dialog, TaskProgressScopeViewModel scope, bool allowCancel) : ITaskProgressRunner
{
   readonly ScopeProgressPresenter _presenter = dialog.CreateScopePresenter(scope, allowCancel);
   readonly bool _allowCancel = allowCancel;

   public TResult RunIndeterminate<TResult>(string message, Func<TResult> action)
   {
      using var _ = this.Log().Info().ExecutionTime(message);
      _presenter.ShowSpinnerForTaskNamed(message);

      var task = TaskCE.RunAsync(action);
      _presenter.KeepUIResponsiveUntilTaskIsDone(task);
      return task.Result;
   }

   public async Task<TResult> RunIndeterminateAsync<TResult>(string message, Func<TResult> action)
   {
      using var _ = this.Log().Info().ExecutionTime(message);
      _presenter.ShowSpinnerForTaskNamed(message);
      return await TaskCE.RunAsync(action).caf();
   }

   public IReadOnlyList<TOutput> RunBatch<TInput, TOutput>(IReadOnlyList<TInput> items, Func<TInput, TOutput> processItem, string message, ThreadCount threads)
   {
      var totalItems = items.Count;
      var results = new TOutput[totalItems];
      using var _ = this.Log().Info().ExecutionTime($"{message} handled {items.Count} items ({threads.Threads} threads)");

      var viewModel = _presenter.ShowBatchProgress(message, totalItems);

      var completed = 0;
      var stopwatch = Stopwatch.StartNew();

      void UpdateProgress()
      {
         var current = Interlocked.Increment(ref completed);
         _presenter.UpdateBatchProgressDisplay(current, totalItems, stopwatch);
      }

      if(threads.IsSequential)
      {
         for(var i = 0; i < totalItems; i++)
         {
            if(_allowCancel && viewModel.WasCanceled)
            {
               this.Log().Info($"Operation canceled by user after {completed} of {totalItems} items");
               break;
            }

            results[i] = processItem(items[i]);
            UpdateProgress();
         }
      } else
      {
         Parallel.For(0,
                      totalItems,
                      threads.ParallelOptions,
                      i =>
                      {
                         if(_allowCancel && viewModel.WasCanceled) return;
                         results[i] = processItem(items[i]);
                         UpdateProgress();
                      });
      }

      return [..results];
   }

   public async Task<IReadOnlyList<TOutput>> RunBatchAsync<TInput, TOutput>(IReadOnlyList<TInput> items, Func<TInput, TOutput> processItem, string message, ThreadCount threads) =>
      await TaskCE.RunAsync(() => RunBatch(items, processItem, message, threads)).caf();

   public void Dispose() => _presenter.Dispose();
}
