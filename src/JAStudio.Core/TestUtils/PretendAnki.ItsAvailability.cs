using Compze.Threading;
using JAStudio.Core.Studying;

namespace JAStudio.Core.TestUtils;

public partial class PretendAnki
{
   /// <summary>
   /// The pretend Anki as a spaced repetition system to work with: there is one, which can be used unless it isn't running, its own sync is under<br/>
   /// way, or it has opened another profile, whose collection JAStudio doesn't work with yet.
   /// </summary>
   sealed class ItsAvailability : SRSAvailability
   {
      readonly IMonitor _monitor = IMonitor.New();
      bool _itIsRunning = true;
      bool _itsOwnSyncIsUnderWay;
      bool _itHasAnotherCollectionOpenThanJAStudioWorksWith;

      public override bool IsAvailable => true;

      public override string? WhyItCannotBeUsedNow => _monitor.Locked(() => !_itIsRunning                                    ? "Anki isn't running, or has no profile open."
                                                                            : _itsOwnSyncIsUnderWay                          ? "Anki is syncing."
                                                                            : _itHasAnotherCollectionOpenThanJAStudioWorksWith ? "Anki has another collection open than the one JAStudio works with."
                                                                                                                                 : null);

      /// <summary>Fails with why, changing nothing, unless it can be used now, as each of Anki's functions JAStudio calls does.</summary>
      public void AssertThatItCanBeUsedNow()
      {
         if(WhyItCannotBeUsedNow is {} why) throw new SRSCannotBeUsedNowException(why);
      }

      public void ItIsRunning(bool isRunning) => _monitor.Locked(() => _itIsRunning = isRunning);

      public override bool HasAnotherCollectionOpenThanJAStudioWorksWith => _monitor.Locked(() => _itHasAnotherCollectionOpenThanJAStudioWorksWith);

      public override void WorkWithTheCollectionItHasOpen() => _monitor.Locked(() => _itHasAnotherCollectionOpenThanJAStudioWorksWith = false);

      public void ItsOwnSyncIsUnderWay(bool isUnderWay) => _monitor.Locked(() => _itsOwnSyncIsUnderWay = isUnderWay);

      public void ItOpenedAnotherCollection() => _monitor.Locked(() => _itHasAnotherCollectionOpenThanJAStudioWorksWith = true);
   }
}
