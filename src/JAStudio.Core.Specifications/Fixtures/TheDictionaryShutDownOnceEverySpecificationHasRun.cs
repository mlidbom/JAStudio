using System;
using JAStudio.Core.LanguageServices.JamdictEx;

namespace JAStudio.Core.Specifications.Fixtures;

/// <summary>Shuts JAStudio's dictionary down once every specification of the assembly has run (<see cref="DictLookup.ShutDownJamdict"/>).</summary>
public sealed class TheDictionaryShutDownOnceEverySpecificationHasRun : IDisposable
{
   public void Dispose() => DictLookup.ShutDownJamdict();
}
