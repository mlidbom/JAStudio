using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Input;
using Testalonia;

namespace JAStudio.Mcp.TestaloniaBX;

static class KeyboardBX
{
   /// <summary>The key a person holds down for each modifier.</summary>
   static readonly Dictionary<KeyModifiers, PhysicalKey> ModifierKeys = new()
                                                                        {
                                                                           [KeyModifiers.Control] = PhysicalKey.ControlLeft,
                                                                           [KeyModifiers.Shift] = PhysicalKey.ShiftLeft,
                                                                           [KeyModifiers.Alt] = PhysicalKey.AltLeft,
                                                                           [KeyModifiers.Meta] = PhysicalKey.MetaLeft
                                                                        };

   extension(IKeyboard @this)
   {
      /// <summary>Holds the keys of <paramref name="modifiers"/> down while <paramref name="action"/> runs, such as a click.</summary>
      internal void HoldDownWhile(KeyModifiers modifiers, Action action)
      {
         var keys = ModifierKeys.Where(it => modifiers.HasFlag(it.Key)).Select(it => it.Value).ToList();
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
}
