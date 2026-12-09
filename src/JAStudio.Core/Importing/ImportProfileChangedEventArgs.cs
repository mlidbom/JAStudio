using System;

namespace JAStudio.Core.Importing;

/// <summary>What <see cref="SavedImportProfiles.ProfileChanged"/> tells: the <see cref="ImportProfile"/> that was changed or deleted.</summary>
/// <remarks>review-naming: ImportProfileChangedEventArgs is Claude's (2026-12-09), so that CA1003 could be on: an event's arguments must be an EventArgs.</remarks>
public sealed class ImportProfileChangedEventArgs(ImportProfile profile) : EventArgs
{
   /// <summary>The profile that was changed or deleted.</summary>
   public ImportProfile Profile { get; } = profile;
}
