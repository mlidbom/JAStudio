using System;
using System.Collections.Generic;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Compze.Internals.Logging;
using Compze.SystemCE;

namespace JAStudio.UI.ViewModels;

partial class ReadingsMappingsDialogViewModel : ObservableObject
{
   readonly Action _closeTheWindow;
   readonly Core.TemporaryServiceLocator _services;

   [ObservableProperty] public partial string MappingsText { get; set; }

   [ObservableProperty] public partial string SearchText { get; set; } = string.Empty;

   public RelayCommand SaveCommand { get; }
   public RelayCommand CancelCommand { get; }

   /// <param name="services">The services the dialog reads and saves the readings mappings through.</param>
   /// <param name="closeTheWindow">Closes the dialog's window, as saving and cancelling do.</param>
   public ReadingsMappingsDialogViewModel(Core.TemporaryServiceLocator services, Action closeTheWindow)
   {
      _closeTheWindow = closeTheWindow;
      _services = services;

      MappingsText = "\n" + _services.CoreApp.Config.ReadReadingsMappingsFile();

      SaveCommand = new RelayCommand(Save);
      CancelCommand = new RelayCommand(Cancel);
   }

   void Save()
   {
      // Parse, deduplicate, and sort mappings
      var sorted = SortedValueLinesWithoutDuplicatesOrBlankLines();

      // Save to file
      _services.CoreApp.Config.SaveMappings(sorted);

      this.Log().Info("Readings mappings saved");
      _closeTheWindow();
   }

   void Cancel() => _closeTheWindow();

   string SortedValueLinesWithoutDuplicatesOrBlankLines()
   {
      var lines = MappingsText.Split('\n', StringSplitOptions.RemoveEmptyEntries);

      // Reverse so later entries override earlier ones
      lines = lines.Reverse().ToArray();

      // Parse into dictionary (key: value format)
      var mappings = new Dictionary<string, string>();
      foreach(var line in lines)
      {
         if(!line.ContainsOrdinal(':'))
            continue;

         var parts = line.Split(':', 2);
         if(parts.Length != 2)
            continue;

         var key = parts[0].Trim();
         var value = parts[1].Trim();

         if(string.IsNullOrWhiteSpace(key) || string.IsNullOrWhiteSpace(value))
            continue;

         mappings[key] = value;
      }

      // Convert back to sorted lines
      var sortedLines = mappings
                       .Select(kvp => $"{kvp.Key}:{kvp.Value}")
                       .OrderBy(line => line)
                       .ToList();

      return string.Join("\n", sortedLines);
   }
}
