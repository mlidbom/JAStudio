using System;
using Compze.Abstractions;

namespace JAStudio.Core.SysUtils;

/// <summary>Reads an <see cref="EntityId"/> back from its text, such as a note's id in a card page's address or given to an MCP tool.</summary>
/// <remarks>review-naming: EntityIdExtensions is new, named as the other extensions of a type in SysUtils are (Claude, 2026-12-01).</remarks>
public static class EntityIdExtensions
{
   extension(EntityId)
   {
      /// <summary>The <see cref="EntityId"/> whose <see cref="EntityId.Value"/> <paramref name="text"/> holds, as <see cref="EntityId.ToString"/> writes it.</summary>
      public static EntityId Parse(string text) =>
         //todo:compze: EntityId has no Parse, so JAStudio adds one here. Once Compze.Abstractions' EntityId has it, delete this file: every call
         //   of EntityId.Parse then reaches Compze's own.
         new(Guid.Parse(text));
   }
}
