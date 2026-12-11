using System;
using System.Collections.Generic;
using System.Linq;
using Compze.Threading;
using Microsoft.Diagnostics.Runtime;

namespace JAStudio.Mcp.Tools.Memory.Heap;

/// <summary>
/// A snapshot of this process's managed heap, read with ClrMD, the library <c>dotnet-dump</c>'s heap commands are built on: every object<br/>
/// on the heap, with its type, its size and the objects it references.
/// </summary>
/// <remarks>
/// The snapshot holds the dead objects too, those no collection has freed yet, so it's taken after collecting all garbage: its objects<br/>
/// are the live ones. A snapshot is a copy of the process's memory that the operating system makes as the pages change, so the process<br/>
/// goes on as it's read.
/// </remarks>
/// <remarks>
/// The snapshot can catch memory that reads as an object but isn't one, or isn't finished: at the end of a region of the heap where objects<br/>
/// are being made, ClrMD read "strings" of length -1, and one 4.8 GB long, and <see cref="ClrObject.IsValid"/> took them as valid<br/>
/// (2026-11-12). So an object can be read only if it ends within its region and, for a string, its length isn't negative.
/// </remarks>
/// <remarks>
/// A garbage collection that runs as the snapshot is taken leaves the heap in it part-way changed: a background collection, which runs<br/>
/// beside the process's threads, or a blocking one that another thread runs while this one waits for the operating system to take the<br/>
/// snapshot. <see cref="ClrSegment.EnumerateObjects(bool)"/> then reads objects that aren't, some of them gigabytes long, and skips the<br/>
/// objects after them. In a reproduction that set off background collections as it took snapshots, a census counted 497 of the 500 objects<br/>
/// a static field held, and 98 of 101 strings, and two walks of one such snapshot found different objects (2026-12-09). The specification's<br/>
/// own miscounts match it, such as 174 of 500 and 62 of 101, in full runs of the specifications on a busy machine. So the snapshot is<br/>
/// taken with collections held off, and taken again when one runs anyway: see <see cref="SnapshotOfThisProcessTakenWhileNoCollectionRan"/>.<br/>
/// Every snapshot so taken in the reproduction counted right. A no-GC region tried on 2026-11-12, against counts then off by up to 1%, seemed<br/>
/// not to help: whether a collection had ended it early isn't recorded.
/// </remarks>
sealed partial class HeapSnapshot : IDisposable
{
   /// <summary>How many snapshots are taken, each time a garbage collection ran as one was taken, before taking one gives up.</summary>
   const int MostSnapshotsTaken = 10;

   /// <summary>
   /// What the process may allocate, with collections held off, in the few milliseconds a snapshot takes: more runs a collection, and the<br/>
   /// snapshot is taken again. A larger hold can cost a full collection to make room for it: one of 64 MB took 114 ms to start on a heap<br/>
   /// of 480 MB, and one of 16 MB under a millisecond (2026-12-09).
   /// </summary>
   const long BytesTheProcessMayAllocateWhileASnapshotIsTaken = 16_000_000;

   /// <summary>
   /// Makes the reading of a snapshot wait for the one being read: two at once would count each other's work, and five at once, each<br/>
   /// collecting garbage and taking snapshots meanwhile, hung the specifications. What a reading still holds when the next one collects<br/>
   /// garbage is counted by it: a census's 2.4 million strings with the rest (2026-11-12). So the reading describes what it found before<br/>
   /// it lets the next one start.
   /// </summary>
   static readonly IMonitor OneAtATime = IMonitor.New(LockTimeout.Minutes(10));

   readonly DataTarget _snapshot;
   readonly ClrRuntime _runtime;

   HeapSnapshot()
   {
      _snapshot = SnapshotOfThisProcessTakenWhileNoCollectionRan();
      //bug: snapshot.ClrVersions threw "Unable to get process modules" (ClrMD's WindowsProcessDataReader.EnumerateModules) once in a full run of
      //   the specifications, 2026-12-11, and the same build passed before and after: When_describing_what_the_heap_holds is flaky on it.
      _runtime = _snapshot.ClrVersions.Single().CreateRuntime();
   }

   /// <summary>
   /// A snapshot of this process taken while no garbage collection ran: one that runs as the snapshot is taken leaves the heap in it part-way<br/>
   /// changed, which a census then miscounts (see the remarks on <see cref="HeapSnapshot"/>). Taken again each time a collection ran anyway,<br/>
   /// up to <see cref="MostSnapshotsTaken"/> times.
   /// </summary>
   static DataTarget SnapshotOfThisProcessTakenWhileNoCollectionRan()
   {
      for(var snapshotsTaken = 1; snapshotsTaken <= MostSnapshotsTaken; snapshotsTaken++)
      {
         using var collectionsHeldOff = TheGarbageCollector.HoldOffCollections(BytesTheProcessMayAllocateWhileASnapshotIsTaken);
         var snapshot = DataTarget.CreateSnapshotAndAttach(Environment.ProcessId);
         if(collectionsHeldOff.NoCollectionHasRun) return snapshot;

         snapshot.Dispose();
      }

      throw new InvalidOperationException($"A garbage collection ran as each of {MostSnapshotsTaken} snapshots of the process was taken, so none could be counted.");
   }

   /// <summary>
   /// What <paramref name="read"/> reads from a snapshot of this process's heap, taken after collecting all garbage, once every snapshot<br/>
   /// taken before has been read: such as a census of the heap, described.
   /// </summary>
   public static TDescription ReadAfterCollectingAllGarbage<TDescription>(Func<HeapSnapshot, TDescription> read) =>
      OneAtATime.Locked(() =>
      {
         TheGarbageCollector.CollectAllGarbage();
         using var snapshot = new HeapSnapshot();
         return read(snapshot);
      });

   /// <summary>Every object the walk of the heap finds, region by region, each with whether it can be read.</summary>
   public IEnumerable<FoundObject> Objects() =>
      from region in _runtime.Heap.Segments
      from heapObject in region.EnumerateObjects(carefully: true)
      where !heapObject.IsFree
      select new FoundObject(heapObject, IsAnObjectThatCanBeRead(heapObject, region));

   bool IsAnObjectThatCanBeRead(ClrObject heapObject, ClrSegment region) =>
      heapObject.IsValid
   && heapObject.Address + heapObject.Size <= region.ObjectRange.End
   && !(heapObject.Type!.IsString && TheLengthOfTheString(heapObject) < 0);

   /// <summary>The length a string's object says it has: the <see cref="int"/> after its type's address, as the runtime lays strings out.</summary>
   int TheLengthOfTheString(ClrObject heapObject) => _snapshot.DataReader.Read<int>(heapObject.Address + (ulong)_snapshot.DataReader.PointerSize);

   public void Dispose()
   {
      _runtime.Dispose();
      _snapshot.Dispose();
   }
}
