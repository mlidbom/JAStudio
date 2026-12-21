using System;
using System.IO;
using Compze.Threading;
using Compze.Threading.Interprocess;
using JAStudio.Core.SysUtils.IO;

namespace JAStudio.Core.Storage;

/// <summary>
/// A running JAStudio's hold on the corpus checkout it works on, which keeps every other JAStudio off it: two JAStudios saving notes to one corpus<br/>
/// checkout, such as a standalone and a headless JAStudio started on the same source checkout, would each overwrite the other's edits.
/// </summary>
/// <remarks>
/// The hold is a lock between processes (<see cref="IProcessLock"/>) on a file beside the corpus checkout, named after it, such as <c>corpus.lock</c><br/>
/// beside <c>corpus</c>, which the JAStudio holds for as long as it runs. The system lets go of it when the process ends, however it ends, so a crash<br/>
/// leaves no hold behind. The file stays, with <c>corpus.lock.holder</c> beside it, which says which JAStudio held it last.
/// </remarks>
public sealed class CorpusCheckoutLock : IDisposable
{
   readonly IProcessLockHold _hold;

   CorpusCheckoutLock(IProcessLockHold hold) => _hold = hold;

   /// <summary>Holds the corpus checkout in <paramref name="corpusCheckoutFolder"/>, or refuses when another JAStudio holds it.</summary>
   public static CorpusCheckoutLock On(string corpusCheckoutFolder)
   {
      var theLock = IProcessLock.New(LockFileOf(corpusCheckoutFolder));
      return new CorpusCheckoutLock(theLock.TryTake($"working on the corpus checkout {corpusCheckoutFolder}", WaitTimeout.Zero)
                                 ?? throw new InvalidOperationException($"Another JAStudio works on the corpus checkout {corpusCheckoutFolder}: a standalone or a headless JAStudio holds it " +
                                                                        $"{theLock.FindLastHolderDescription() ?? "and hasn't yet said which it is"}. Two JAStudios would overwrite " +
                                                                        "each other's edits, so close the other one first."));
   }

   /// <summary>
   /// The file beside <paramref name="corpusCheckoutFolder"/> that a JAStudio holds while it works on it: beside the folder itself, with links<br/>
   /// followed, so that every JAStudio on a corpus checkout holds the same lock file, whichever path leads it there.
   /// </summary>
   static FileInfo LockFileOf(string corpusCheckoutFolder) => new(new DirectoryInfo(corpusCheckoutFolder).TheFolderItself().FullName + ".lock");

   /// <summary>Lets go of the corpus checkout, as the JAStudio stops.</summary>
   public void Dispose() => _hold.Dispose();
}
