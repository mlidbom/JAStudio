using System.Collections.Generic;
using Compze.Abstractions;

namespace JAStudio.Core.Note.Collection;

public sealed class CollectionReloaded(IReadOnlyCollection<EntityId> added, IReadOnlyCollection<EntityId> changed, IReadOnlyCollection<EntityId> removed) : ICollectionReloaded
{
   public IReadOnlyCollection<EntityId> Added { get; } = added;
   public IReadOnlyCollection<EntityId> Changed { get; } = changed;
   public IReadOnlyCollection<EntityId> Removed { get; } = removed;
}
