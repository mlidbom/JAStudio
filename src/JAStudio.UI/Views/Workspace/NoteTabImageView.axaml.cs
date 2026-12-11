using System;
using System.IO;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using JAStudio.Core.UI.Web;
using JAStudio.UI.ViewModels.Workspace;

namespace JAStudio.UI.Views.Workspace;

/// <summary>
/// The view of one workspace tab (<see cref="NoteTabViewModel"/>) where there is no screen to show a native web view on, as in the headless<br/>
/// JAStudio: the page of the note the tab shows as an image, rendered by a browser (<see cref="IWebPageImages"/>), where <see cref="NoteTabView"/><br/>
/// shows the page in a web view. The page can't be clicked, but its keys act on the note shown as the web view's do: the note view<br/>
/// shortcuts, such as those that toggle the sentence breakdown's settings. Back and forward show the notes the tab showed before.
/// </summary>
/// <remarks>
/// A <see cref="NativeWebView"/> needs a native window: on Avalonia's headless platform, creating one fails, and the workspace window with it,<br/>
/// since the workspace opens the tabs it had when it was last left.
/// </remarks>
#pragma warning disable CA1001 //review: A control is never disposed: it releases the image of its page as it is detached, which it is as its tab closes.
public partial class NoteTabImageView : UserControl, INoteTabView
#pragma warning restore CA1001
{
   readonly NoteTabViewModel _tab;
   readonly IWebPageImages _webPageImages;

   /// <summary>The image <see cref="Page"/> shows, disposed when another replaces it.</summary>
   Bitmap? _imageOfThePage;

   [Obsolete("For XAML designer/previewer only")]
#pragma warning disable CS8618 // The XAML designer needs a parameterless constructor, and only the real constructor has the tab's view model.
   public NoteTabImageView() => InitializeComponent();
#pragma warning restore CS8618

   internal NoteTabImageView(NoteTabViewModel tab, IWebPageImages webPageImages)
   {
      InitializeComponent();
      DataContext = _tab = tab;
      _webPageImages = webPageImages;
      NotePagePresenter.Present(tab);

      PageArea.SizeChanged += (_, _) => ShowThePageIfTheTabIsShown();
      PageArea.KeyDown += (_, keyPressed) => RunTheNoteViewShortcutOf(keyPressed);
      tab.PageOutdated += () => Dispatcher.UIThread.Post(ShowThePageIfTheTabIsShown);
      tab.ShowsAnotherNote += () =>
      {
         ShowThePageIfTheTabIsShown();
         FocusThePageIfShown();
      };
   }

   protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnAttachedToVisualTree(e);
      ShowThePageIfTheTabIsShown();
      FocusThePageIfShown();
   }

   /// <summary>
   /// Releases the image of the page as the view is detached, as it is when its tab closes. Attached again, it shows the page again as soon as it has<br/>
   /// the room to.
   /// </summary>
   protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnDetachedFromVisualTree(e);
      Page.Source = null;
      _imageOfThePage?.Dispose();
      _imageOfThePage = null;
   }

   protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
   {
      base.OnPropertyChanged(change);
      if(change.Property == IsVisibleProperty) FocusThePageIfShown();
   }

   /// <summary>
   /// When the tab is shown, the keyboard goes to its page, as <see cref="NoteTabView"/> gives it to its web view: as the tab opens, for one<br/>
   /// opened shown, as it's shown again, and as it shows another note, as after following a link.
   /// </summary>
   void FocusThePageIfShown()
   {
      if(IsVisible) FocusPage();
   }

   /// <summary>Posted, so that it runs after a click on the tab's header has finished focusing the header.</summary>
   public void FocusPage()
   {
      if(_tab.ShowsTheCardPage)
         Dispatcher.UIThread.Post(() => PageArea.Focus(), DispatcherPriority.Background);
      else
         NotePagePresenter.FocusThePage();
   }

   /// <summary>
   /// Runs the note view shortcut of the key pressed on the page, if any, as <c>card.js</c> has the web view's page report a key to<br/>
   /// <see cref="NoteTabView"/>. The workspace window's own shortcuts need nothing here: its key bindings take them from any control in it.
   /// </summary>
   void RunTheNoteViewShortcutOf(KeyEventArgs keyPressed)
   {
      if(NoteViewKeyGesture.Of(keyPressed) is {} keyGesture) _tab.KeyPressed(keyGesture);
   }

   /// <summary>
   /// Shows an image of the tab's card page as it is now, as large as the area the page has. A hidden tab's page isn't rendered: a tab opened in the<br/>
   /// background has its page rendered once it's shown, as <see cref="NoteTabView"/> loads it. Nor is it rendered while the tab shows a page in Avalonia.
   /// </summary>
   void ShowThePageIfTheTabIsShown()
   {
      var viewport = new ViewportSize((int)PageArea.Bounds.Width, (int)PageArea.Bounds.Height);
      if(!IsVisible || !_tab.ShowsTheCardPage || viewport.Width == 0 || viewport.Height == 0) return;

      using var png = new ReadOnlyMemoryStream(_webPageImages.OfTheViewport(_tab.ShownPageUrl, viewport).Png);
      var imageReplaced = _imageOfThePage;
      Page.Source = _imageOfThePage = new Bitmap(png);
      imageReplaced?.Dispose();
   }
}
