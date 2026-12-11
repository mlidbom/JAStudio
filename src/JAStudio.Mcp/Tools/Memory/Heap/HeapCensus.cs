using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Compze.SystemCE;
using Compze.Threading;
using Microsoft.Diagnostics.Runtime;

namespace JAStudio.Mcp.Tools.Memory.Heap;

/// <summary>
/// A count of every object on this process's managed heap: by type, how many objects and bytes, and for the strings, by value, how many<br/>
/// copies. Made by reading a snapshot of the process with ClrMD, the library <c>dotnet-dump</c>'s heap commands are built on, as<br/>
/// <c>dumpheap -stat</c> and <c>dumpheap -strings</c> count a dump's.
/// </summary>
/// <remarks>
/// The snapshot holds the dead objects too, those no collection has freed yet: collect all garbage first for a count of the live ones.<br/>
/// A snapshot is a copy of the process's memory that the operating system makes as the pages change, so the process goes on as it's read.
/// </remarks>
/// <remarks>
/// The snapshot can catch memory that reads as an object but isn't one, or isn't finished: at the end of a region of the heap where objects<br/>
/// are being made, ClrMD read "strings" of length -1, and one 4.8 GB long, and <see cref="ClrObject.IsValid"/> took them as valid<br/>
/// (2026-11-12). So an object counts only if it ends within its region and, for a string, its length isn't negative. The others are<br/>
/// counted as <see cref="WhatTheHeapHolds.ObjectsThatCouldNotBeRead"/>, and left out of the rest.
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
sealed class HeapCensus
{
   /// <summary>The longest string compared by its value: a longer one is counted with the strings, but its copies aren't looked for.</summary>
   const int LongestStringCompared = 4096;

   /// <summary>How many snapshots a census takes, each time a garbage collection ran as one was taken, before it gives up.</summary>
   const int MostSnapshotsTaken = 10;

   /// <summary>
   /// What the process may allocate, with collections held off, in the few milliseconds a snapshot takes: more runs a collection, and the<br/>
   /// snapshot is taken again. A larger hold can cost a full collection to make room for it: one of 64 MB took 114 ms to start on a heap<br/>
   /// of 480 MB, and one of 16 MB under a millisecond (2026-12-09).
   /// </summary>
   const long BytesTheProcessMayAllocateWhileASnapshotIsTaken = 16_000_000;

   /// <summary>
   /// Makes a census wait for the one being taken and described: two at once would count each other's work, and five at once, each collecting<br/>
   /// garbage and taking snapshots meanwhile, hung the specifications. A census still alive when the next one collects garbage is counted by<br/>
   /// it, its 2.4 million strings with the rest (2026-11-12).
   /// </summary>
   static readonly IMonitor OneCensusAtATime = IMonitor.New(LockTimeout.Minutes(10));

   readonly Dictionary<string, ObjectTally> _types = new(StringComparer.Ordinal);
   readonly Dictionary<string, ObjectTally> _stringsByValue = new(StringComparer.Ordinal);
   readonly ObjectTally _everything = new();
   readonly ObjectTally _strings = new();
   long _objectsThatCouldNotBeRead;

   HeapCensus() {}

   /// <summary>
   /// What this process's managed heap holds after collecting all garbage, so the live objects, as <see cref="MemoryTools.DescribeWhatTheHeapHolds"/><br/>
   /// reports it.
   /// </summary>
   public static WhatTheHeapHolds DescribedForThisProcessAfterCollectingAllGarbage(int maxTypesListed, string? typesNamed, int maxRepeatedStringsListed) =>
      OneCensusAtATime.Locked(() => OfThisProcessAfterCollectingAllGarbage().Described(maxTypesListed, typesNamed, maxRepeatedStringsListed));

   static HeapCensus OfThisProcessAfterCollectingAllGarbage()
   {
      TheGarbageCollector.CollectAllGarbage();
      var census = new HeapCensus();
      using var snapshot = SnapshotOfThisProcessTakenWhileNoCollectionRan();
      //bug: snapshot.ClrVersions threw "Unable to get process modules" (ClrMD's WindowsProcessDataReader.EnumerateModules) once in a full run of
      //   the specifications, 2026-12-11, and the same build passed before and after: When_describing_what_the_heap_holds is flaky on it.
      using var runtime = snapshot.ClrVersions.Single().CreateRuntime();
      foreach(var region in runtime.Heap.Segments)
      foreach(var heapObject in region.EnumerateObjects(carefully: true).Where(it => !it.IsFree))
      {
         if(IsAnObjectThatCanBeRead(heapObject, region, snapshot.DataReader)) census.Count(heapObject);
         else census._objectsThatCouldNotBeRead++;
      }
      return census;
   }

   /// <summary>
   /// A snapshot of this process taken while no garbage collection ran: one that runs as the snapshot is taken leaves the heap in it part-way<br/>
   /// changed, which the census then miscounts (see the remarks on <see cref="HeapCensus"/>). Taken again each time a collection ran anyway,<br/>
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

   static bool IsAnObjectThatCanBeRead(ClrObject heapObject, ClrSegment region, IDataReader memory) =>
      heapObject.IsValid
   && heapObject.Address + heapObject.Size <= region.ObjectRange.End
   && !(heapObject.Type!.IsString && TheLengthOfTheString(heapObject, memory) < 0);

   /// <summary>The length a string's object says it has: the <see cref="int"/> after its type's address, as the runtime lays strings out.</summary>
   static int TheLengthOfTheString(ClrObject heapObject, IDataReader memory) => memory.Read<int>(heapObject.Address + (ulong)memory.PointerSize);

   void Count(ClrObject heapObject)
   {
      var bytes = (long)heapObject.Size;
      var type = heapObject.Type!;
      _everything.Add(bytes);
      TallyOf(_types, type.Name ?? "(a type with no name)").Add(bytes);
      if(!type.IsString) return;

      _strings.Add(bytes);
      if(heapObject.AsString(LongestStringCompared + 1) is { Length: <= LongestStringCompared } value)
         TallyOf(_stringsByValue, value).Add(bytes);
   }

   WhatTheHeapHolds Described(int maxTypesListed, string? typesNamed, int maxRepeatedStringsListed) =>
      new(Megabytes(_everything.Bytes),
          _everything.Objects,
          _objectsThatCouldNotBeRead,
          [.. _types.Where(it => typesNamed == null || it.Key.ContainsOrdinalIgnoreCase(typesNamed))
                    .OrderByDescending(it => it.Value.Bytes)
                    .Take(maxTypesListed)
                    .Select(it => new HeapType(it.Key, it.Value.Objects, Megabytes(it.Value.Bytes), Percent(it.Value.Bytes)))],
          new StringsOnTheHeap(_strings.Objects,
                               Megabytes(_strings.Bytes),
                               _stringsByValue.Count,
                               Megabytes(_stringsByValue.Values.Sum(it => it.BytesOfTheCopies)),
                               [.. _stringsByValue.Where(it => it.Value.Objects > 1)
                                                  .OrderByDescending(it => it.Value.BytesOfTheCopies)
                                                  .Take(maxRepeatedStringsListed)
                                                  .Select(it => new RepeatedString(RepeatedString.Shown(it.Key), it.Value.Objects, Megabytes(it.Value.BytesOfTheCopies)))]));

   double Percent(long bytes) => Math.Round(100.0 * bytes / _everything.Bytes, 2);

   static double Megabytes(long bytes) => Math.Round(bytes / 1_000_000.0, 2);

   static ObjectTally TallyOf(Dictionary<string, ObjectTally> tallies, string key)
   {
      ref var tally = ref CollectionsMarshal.GetValueRefOrAddDefault(tallies, key, out _);
      return tally ??= new ObjectTally();
   }

   /// <summary>How many objects of one kind the heap holds, and how many bytes they take.</summary>
   sealed class ObjectTally
   {
      public long Objects { get; private set; }
      public long Bytes { get; private set; }

      /// <summary>For strings of one value: the bytes all of them but one take, which sharing one string would save.</summary>
      public long BytesOfTheCopies => Bytes - Bytes / Objects;

      public void Add(long bytes)
      {
         Objects++;
         Bytes += bytes;
      }
   }
}
