using System;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using JAStudio.UI.ViewModels;

namespace JAStudio.UI.Views;

partial class ReadingsMappingsDialog : Window
{
   [Obsolete("For XAML designer/previever only")]
   // ReSharper disable once UnusedMember.Global
   public ReadingsMappingsDialog() {}

   public ReadingsMappingsDialog(Core.TemporaryServiceLocator services)
   {
      InitializeComponent();
      DataContext = new ReadingsMappingsDialogViewModel(services, Close);
   }

   void InitializeComponent()
   {
      AvaloniaXamlLoader.Load(this);
   }
}
