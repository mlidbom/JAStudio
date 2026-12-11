using System;
using System.Runtime;

namespace JAStudio.Mcp.Tools.Memory;

/// <summary>
/// A time in which the garbage collector of this process runs no collection of its own accord, from <see cref="TheGarbageCollector.HoldOffCollections"/><br/>
/// until it's disposed: what .NET calls a no GC region. For work that must see the heap as no collection is changing it, such as taking a<br/>
/// snapshot of the process to count its objects.
/// </summary>
/// <remarks>
/// A collection still runs when a thread calls for one, or when the process allocates more than the hold allows, and ends the hold at once:<br/>
/// <see cref="NoCollectionHasRun"/> then tells it. Starting the hold first finishes a background collection that is running, and may run a<br/>
/// collection to make room for what it allows.
/// </remarks>
public sealed class CollectionsHeldOff : IDisposable
{
   readonly bool _started;

   internal CollectionsHeldOff(long bytesTheProcessMayAllocate) => _started = GC.TryStartNoGCRegion(bytesTheProcessMayAllocate);

   /// <summary>
   /// Whether no collection has run since the hold began. False also when it never began, as when the garbage collector couldn't make room<br/>
   /// for what it allows.
   /// </summary>
   public bool NoCollectionHasRun => _started && GCSettings.LatencyMode == GCLatencyMode.NoGCRegion;

   /// <summary>Lets the garbage collector collect again, unless a collection that ran has already ended the hold.</summary>
   public void Dispose()
   {
      //review: a collection another thread calls for between this check and GC.EndNoGCRegion ends the hold first, and EndNoGCRegion then
      //   throws InvalidOperationException, failing the heap census loudly rather than miscounting. .NET has no call that ends a no GC region
      //   only if it's still on. Seen once, 2026-12-11: When_describing_what_the_heap_holds failed with "NoGCRegion mode must be set" in a run of
      //   every specification while a build of the solution ran beside it.
      if(NoCollectionHasRun) GC.EndNoGCRegion();
   }
}
