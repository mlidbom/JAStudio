using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Input;
using Testalonia;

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

   /// <summary>The key a person holds down for each modifier.</summary>
   static readonly Dictionary<KeyModifiers, PhysicalKey> Keys = new()
                                                                {
                                                                   [KeyModifiers.Control] = PhysicalKey.ControlLeft,
                                                                   [KeyModifiers.Shift] = PhysicalKey.ShiftLeft,
                                                                   [KeyModifiers.Alt] = PhysicalKey.AltLeft,
                                                                   [KeyModifiers.Meta] = PhysicalKey.MetaLeft
                                                                };

   /// <summary>The modifier keys <paramref name="names"/> names, joined by <c>+</c>, such as <c>Ctrl+Shift</c>.</summary>
   public static KeyModifiers Named(string names) => Named(names.Split('+', StringSplitOptions.TrimEntries));

   /// <summary>The modifier keys <paramref name="names"/> names, one each.</summary>
   public static KeyModifiers Named(IEnumerable<string> names) =>
      names.Select(OneNamed).Aggregate(KeyModifiers.None, (held, modifier) => held | modifier);

   extension(IKeyboard @this)
   {
      /// <summary>Holds the keys of <paramref name="modifiers"/> down while <paramref name="action"/> runs, such as a click.</summary>
      internal void HoldDownWhile(KeyModifiers modifiers, Action action)
      {
         var keys = Keys.Where(it => modifiers.HasFlag(it.Key)).Select(it => it.Value).ToList();
         keys.ForEach(@this.HoldDown);
         try
         {
            action();
         }
         finally
         {
            keys.ForEach(@this.Release);
         }
      }
   }

   static KeyModifiers OneNamed(string name) =>
      ByName.TryGetValue(name, out var modifier)
         ? modifier
         : throw new ArgumentException($"\"{name}\" is no modifier key: they're Ctrl, Shift, Alt and Meta.", nameof(name));
}
