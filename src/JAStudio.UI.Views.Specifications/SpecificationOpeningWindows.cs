using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.VisualTree;
using JAStudio.Core;
using JAStudio.Core.Specifications;
using JAStudio.Core.TaskRunners;
using JAStudio.UI.Utils;
using Testalonia;

namespace JAStudio.UI.Views.Specifications;

/// <summary>
/// A specification that opens JAStudio's windows: the application's real services with an empty collection, as for<br/>
/// <see cref="SpecificationStartingWithAnEmptyCollection"/>, and the windows on a <see cref="Desktop"/> that exists only in memory.<br/>
/// The windows are laid out and drawn as on a screen, so a specification can see whether they open at all, use them as a person does, with the<br/>
/// desktop's mouse and keyboard, and save pictures of them to look at.
/// </summary>
/// <remarks>Every window a specification leaves open is closed when it ends.</remarks>
public abstract class SpecificationOpeningWindows : SpecificationStartingWithAnEmptyCollection
{
   /// <summary>The desktop that all specifications share, one at a time. It saves its pictures in the folder <c>RenderedWindows</c> in the output folder.</summary>
   protected static IDesktop Desktop { get; } = IDesktop.Start(() => AppBuilder.Configure<UIApp>().UseSkia(),
                                                               new DesktopOptions { PicturesFolder = Path.Combine(AppContext.BaseDirectory, "RenderedWindows") });

   /// <summary>
   /// What the JAStudio of each specification posts to as its UI thread: Avalonia's, as in the standalone JAStudio, which is the <see cref="Desktop"/>'s.<br/>
   /// The JAStudio's view models then change on the thread their windows live on.
   /// </summary>
   /// <remarks>
   /// It's initialized after <see cref="Desktop"/>, which is started first: the first thread that asks Avalonia for its UI thread becomes it.
   /// </remarks>
   static readonly IUIThreadDispatcher TheUIThreadsDispatcher = new AvaloniaUIThreadDispatcher();

   /// <summary>A specification that failed as it set up, which then isn't disposed, may have left windows open, which would cover those of this one.</summary>
   protected SpecificationOpeningWindows() : base(uiThread: TheUIThreadsDispatcher) => Desktop.CloseAllWindows();

   protected TemporaryServiceLocator Services => GetService<TemporaryServiceLocator>();

   /// <summary>The view model <paramref name="window"/> shows, its <see cref="StyledElement.DataContext"/>.</summary>
   protected static TViewModel ViewModelOf<TViewModel>(Window window) where TViewModel : class =>
      Desktop.Run(() => window.DataContext as TViewModel ?? throw new InvalidOperationException($"The window shows no {typeof(TViewModel).Name}."));

   /// <summary>The one <typeparamref name="TControl"/> in <paramref name="window"/> that shows <paramref name="text"/>, such as a button or a tab, for the mouse to click.</summary>
   protected static TControl FindControlShowing<TControl>(Window window, string text) where TControl : Control =>
      Desktop.Run(() => window.GetVisualDescendants()
                              .OfType<TControl>()
                              .Single(control => control.GetVisualDescendants().OfType<TextBlock>().Any(it => it.Text == text && it.IsEffectivelyVisible)));

   public override void Dispose()
   {
      Desktop.CloseAllWindows();
      base.Dispose();
      GC.SuppressFinalize(this);
   }
}
