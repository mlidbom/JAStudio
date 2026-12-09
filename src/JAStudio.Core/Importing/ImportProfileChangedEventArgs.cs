using System;

namespace JAStudio.Core.Importing;

/// <summary>What <see cref="SavedImportProfiles.ProfileChanged"/> tells: the <see cref="ImportProfile"/> that was changed or deleted.</summary>
public sealed class ImportProfileChangedEventArgs(ImportProfile profile) : EventArgs
{
   /// <summary>The profile that was changed or deleted.</summary>
   public ImportProfile Profile { get; } = profile;
}
