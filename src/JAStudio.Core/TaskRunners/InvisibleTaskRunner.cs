using Compze.Internals.SystemCE.ThreadingCE.TasksCE;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Compze.Internals.Logging;

namespace JAStudio.Core.TaskRunners;

class InvisibleTaskRunner : ITaskProgressRunner
{
   public InvisibleTaskRunner(string labelText)
   {
      this.Log().Debug($"##--InvisibleTaskRunner--## Created for {labelText}");
   }

   public IReadOnlyList<TOutput> RunBatch<TInput, TOutput>(IReadOnlyList<TInput> items, Func<TInput, TOutput> processItem, string message, ThreadCount threads)
   {
      var watch = Stopwatch.StartNew();

      if(threads.IsSequential)
      {
         var result = new List<TOutput>(items.Count);
         foreach(var item in items)
         {
            result.Add(processItem(item));
         }

         watch.Stop();
         this.Log().Debug($"##--InvisibleTaskRunner--## Finished {message} in {watch.Elapsed:g} handled {items.Count} items");
         return result;
      } else
      {
         var results = new TOutput[items.Count];
         Parallel.For(0,
                      items.Count,
                      threads.ParallelOptions,
                      i => results[i] = processItem(items[i]));
         watch.Stop();
         this.Log().Debug($"##--InvisibleTaskRunner--## Finished {message} in {watch.Elapsed:g} handled {items.Count} items ({threads.Threads} threads)");
         return [..results];
      }
   }

   public Task<IReadOnlyList<TOutput>> RunBatchAsync<TInput, TOutput>(IReadOnlyList<TInput> items, Func<TInput, TOutput> processItem, string message, ThreadCount threads) =>
      TaskCE.RunAsync(() => RunBatch(items, processItem, message, threads));

   public TResult RunIndeterminate<TResult>(string message, Func<TResult> action)
   {
      var watch = Stopwatch.StartNew();
      var result = action();
      watch.Stop();
      this.Log().Debug($"##--InvisibleTaskRunner--## Finished {message} in {watch.Elapsed:g}");
      return result;
   }

   public Task<TResult> RunIndeterminateAsync<TResult>(string message, Func<TResult> action) =>
      TaskCE.RunAsync(() => RunIndeterminate(message, action));

   public void Dispose() {}
}
