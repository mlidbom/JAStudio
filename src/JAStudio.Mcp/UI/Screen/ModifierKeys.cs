using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Input;

namespace JAStudio.Mcp.UI.Screen;

/// <summary>The modifier keys held while a key is pressed or a control clicked, such as Ctrl, by the names the screen-tools take them by.</summary>
public static class ModifierKeys
{
   static readonly Dictionary<string, KeyModifiers> ByName = new(StringComparer.OrdinalIgnoreCase)
                                                             {
                                                                ["Ctrl"] = KeyModifiers.Control,
                                                                ["Control"] = KeyModifiers.Control,
                                                                ["Shift"] = KeyModifiers.Shift,
                                                                ["Alt"] = KeyModifiers.Alt,
                                                                ["Meta"] = KeyModifiers.Meta,
                                                                ["Win"] = KeyModifiers.Meta
                                                             };

   /// <summary>The modifier keys <paramref name="names"/> names, joined by <c>+</c>, such as <c>Ctrl+Shift</c>.</summary>
   public static KeyModifiers Named(string names) => Named(names.Split('+', StringSplitOptions.TrimEntries));

   /// <summary>The modifier keys <paramref name="names"/> names, one each.</summary>
   public static KeyModifiers Named(IEnumerable<string> names) =>
      names.Select(OneNamed).Aggregate(KeyModifiers.None, (held, modifier) => held | modifier);

   static KeyModifiers OneNamed(string name) =>
      ByName.TryGetValue(name, out var modifier)
         ? modifier
         : throw new ArgumentException($"\"{name}\" is no modifier key: they're Ctrl, Shift, Alt and Meta.", nameof(name));
}
