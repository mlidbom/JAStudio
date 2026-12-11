using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Presenters;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Threading;
using CommunityToolkit.Mvvm.Input;
using JAStudio.Core;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Vocabulary;
using JAStudio.UI.Menus;
using JAStudio.UI.Menus.UIAgnosticMenuStructure;
using JAStudio.UI.Utils;
using JAStudio.UI.ViewModels.Workspace;
using JAStudio.UI.ViewModels.Workspace.Navigation;
using JAStudio.UI.ViewModels.Workspace.Tagging;
using JAStudio.UI.Views.Workspace.Editors.Matching;
using JAStudio.UI.Views.Workspace.Tagging;
using JAStudio.UI.WindowPlaces;

namespace JAStudio.UI.Views.Workspace;

/// <summary>
/// JAStudio's workspace window: the main menu, the <see cref="Navigation.NavigationPane"/> on the left,<br/>
/// and tabs, each showing a note whose links are followed in the tab.<br/>
/// See <c>dev_docs/jastudio-workspace.md</c> for where it's heading: editors, and more workspaces.
/// </summary>
/// <remarks>
/// There is a single workspace for now. The standalone JAStudio ends when it's closed (<see cref="ClosingItEndsJAStudio"/>). In the headless<br/>
/// JAStudio, closing it only hides it, so it reopens instantly with its tabs intact.
/// </remarks>
/// <remarks>
/// Each tab's view is a <see cref="NoteTabView"/>, created by the item template of <c>TabViews</c>, given its tab's view model.<br/>
/// This code-behind owns the window's keyboard shortcuts, and the mechanics of showing and hiding the window.
/// </remarks>
public partial class WorkspaceWindow : Window
{
   static WorkspaceWindow? _instance;

   readonly WorkspaceViewModel _viewModel;
   readonly WindowPlaceKeeper _placeKeeper;

   /// <summary>
   /// The window's own shortcuts and its main menu's, by key in the form of <see cref="Core.UI.Shortcuts.NoteViewShortcut.KeyGesture"/>.<br/>
   /// They're bound as Avalonia key bindings for when the keyboard is outside the page,<br/>
   /// and run when a page reports their key (<see cref="TryRunWindowShortcut"/>), since keys pressed on a page go to its web view.
   /// </summary>
   readonly Dictionary<string, Action> _windowShortcuts;

   /// <summary>The shortcut for back in the shown tab, which a page also reports for the mouse's back button.</summary>
   internal const string GoBackKeyGesture = "Alt+left";

   /// <summary>The shortcut for forward in the shown tab, which a page also reports for the mouse's forward button.</summary>
   internal const string GoForwardKeyGesture = "Alt+right";

   [Obsolete("For XAML designer/previewer only")]
#pragma warning disable CS8618 // The XAML designer needs a parameterless constructor, and only the real constructor has the services for the view model.
   public WorkspaceWindow() => InitializeComponent();
#pragma warning restore CS8618

   /// <param name="services">The services of the JAStudio the workspace shows the notes of.</param>
   /// <param name="viewOfATab">Creates the view of a tab: <see cref="NoteTabView"/>, or <see cref="NoteTabImageView"/> where there is no screen.</param>
   WorkspaceWindow(TemporaryServiceLocator services, Func<NoteTabViewModel, Control> viewOfATab)
   {
      InitializeComponent();
      _placeKeeper = WindowPlaceKeeper.KeepThePlaceOf(this, services);
      DataContext = _viewModel = new WorkspaceViewModel(services);
      TabViews.ItemTemplate = new FuncDataTemplate<NoteTabViewModel>((tab, _) => viewOfATab(tab));

      var mainMenuSpec = new WorkspaceMainMenu(services).BuildMenuSpec(GetClipboardText);
      foreach(var item in SpecMenuRenderer.BuildMenuItems(mainMenuSpec))
         MainMenu.Items.Add(item);

      _windowShortcuts = new Dictionary<string, Action>
                         {
                            ["Ctrl+s"] = ToggleNoteSearch,
                            ["Ctrl+Shift+o"] = PutAway,
                            ["Ctrl+e"] = ToggleEditorSection,
                            ["Ctrl+w"] = _viewModel.CloseSelectedTab,
                            ["Ctrl+t"] = AddATagToTheShownNote,
                            ["Ctrl+Shift+t"] = RemoveATagFromTheShownNote,
                            ["Ctrl+m"] = () => OpenTheMatchConditionWindowOfTheShownVocab(services),
                            ["Ctrl+tab"] = _viewModel.SelectNextTab,
                            ["Ctrl+Shift+tab"] = _viewModel.SelectPreviousTab,
                            [GoBackKeyGesture] = _viewModel.GoBackInTheShownTab,
                            [GoForwardKeyGesture] = _viewModel.GoForwardInTheShownTab
                         };
      foreach(var (keyGesture, action) in SpecMenuItem.KeyboardShortcutsIn(mainMenuSpec))
         _windowShortcuts.Add(keyGesture, action);
      foreach(var (keyGesture, action) in _windowShortcuts)
         KeyBindings.Add(new KeyBinding { Gesture = KeyGesture.Parse(keyGesture), Command = new RelayCommand(action) });

      Activated += (_, _) => Dispatcher.UIThread.Post(GiveTheKeyboardBackToTheWindowUnlessAPageHasIt, DispatcherPriority.Background);
      Deactivated += (_, _) => _viewModel.SaveTheState();
      AddHandler(PointerPressedEvent, (_, _) => NativeKeyboardFocus.MoveToWindowItself(this), RoutingStrategies.Tunnel, handledEventsToo: true);
   }

   /// <summary>
   /// When the window is activated, as after Alt+Tab back to it, Windows gives the keyboard back to the native window that had it last,<br/>
   /// which can be a tab's web view even when an Avalonia control, such as the search's condition tree, has Avalonia's focus.<br/>
   /// The keys then go to the page instead of the control. So unless a page is meant to have the keyboard, the window takes it back.
   /// </summary>
   /// <remarks>Clicking an Avalonia control takes the keyboard back too: the window's handler for pointer presses does that, before any control handles the press.</remarks>
   /// <remarks>
   /// Written on 2026-11-07 while Windows' keyboard input was broken system-wide, so the problem it answers may well have been that fault.<br/>
   /// It's kept because it's harmless and was tested together with the rest. See <c>dev_docs/jastudio-workspace.md</c>.
   /// </remarks>
   /// <remarks>
   /// It's posted, so a dialog may have opened over the window meanwhile, such as a search condition's editor.<br/>
   /// Taking the keyboard then would take it from the dialog. <see cref="Window.IsActive"/> can still say the window is active at that point,<br/>
   /// so the dialog itself is looked for too.
   /// </remarks>
   void GiveTheKeyboardBackToTheWindowUnlessAPageHasIt()
   {
      if(!IsActive) return;
      if(this.HasAWindowOpenOverIt()) return;
      if(FocusManager.GetFocusedElement() is NativeWebView) return;

      NativeKeyboardFocus.MoveToWindowItself(this);
   }

   static WorkspaceWindow Instance => _instance ?? throw new InvalidOperationException("The workspace window has not been created yet.");

   /// <summary>Creates the workspace window, with <paramref name="viewOfATab"/> creating its tabs' views, as JAStudio's one workspace.</summary>
   internal static void CreateAndRegister(TemporaryServiceLocator services, Func<NoteTabViewModel, Control> viewOfATab)
   {
      _instance = new WorkspaceWindow(services, viewOfATab);
      if(Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
         desktop.MainWindow = _instance;
   }

   /// <summary>Shows the workspace window, and returns it. Called on the UI thread.</summary>
   public static WorkspaceWindow Shown()
   {
      Instance.Show();
      return Instance;
   }

   /// <summary>Ctrl+Shift+O in Anki: puts the workspace away while it shows, and brings it to the front while it doesn't.</summary>
   public static void ToggleVisibility()
   {
      if(Instance.IsVisible && Instance.WindowState != WindowState.Minimized)
         Instance.PutAway();
      else
         Instance.BringToFront();
   }

   /// <summary>
   /// Shows <paramref name="note"/> in the workspace, in the tab already showing it or else in a new tab, and brings the workspace to the front.<br/>
   /// Can be called from any thread.
   /// </summary>
   public static void OpenNote(JPNote note) => Dispatcher.UIThread.Post(() => Instance.ShowNote(note));

   /// <summary>
   /// Shows the vocab a person asked to create, as <see cref="OpenNote"/> does, and when it <see cref="CreatedOrExistingVocab.ExistedAlready"/> rather than<br/>
   /// being created, says so in a dialog over the workspace: otherwise a vocab that isn't new would show as though it were. Can be called from any thread.
   /// </summary>
   public static void OpenTheVocab(CreatedOrExistingVocab vocab) => Dispatcher.UIThread.Post(() => Instance.ShowTheVocab(vocab));

   /// <summary>
   /// Shows <paramref name="note"/> as <see cref="OpenNote"/> does, with the tab's editor section open, and brings the workspace to the front.<br/>
   /// Can be called from any thread.
   /// </summary>
   public static void EditNote(JPNote note) => Dispatcher.UIThread.Post(() => Instance.ShowNoteInEditor(note));

   /// <summary>
   /// Ctrl+S. In the active workspace with the navigation pane open on its search, closes the pane and gives the keyboard to the shown page.<br/>
   /// Otherwise brings the workspace to the front, opens the pane on its search, and puts the keyboard on the search's condition tree.<br/>
   /// Can be called from any thread.
   /// </summary>
   public static void ToggleNoteSearch() => Dispatcher.UIThread.Post(() => Instance.ToggleNoteSearchInThisWindow());

   /// <summary>
   /// Shows <paramref name="message"/> for <paramref name="shownFor"/>, or for 3 seconds when that's null, near the bottom of the workspace, then<br/>
   /// hides it (<see cref="PassingMessage"/>): for what a person is to know of work that has finished, and needs no answer. Can be called from any thread.
   /// </summary>
   public static void ShowAPassingMessage(string message, TimeSpan? shownFor = null) =>
      Dispatcher.UIThread.Post(() => PassingMessage.ShowOver(Instance, message, shownFor ?? TimeSpan.FromSeconds(3)));

   /// <summary>
   /// Lists <paramref name="noteList"/> in the navigation pane's "List" tab, instead of the list shown before, and brings the workspace to the front.<br/>
   /// Can be called from any thread.
   /// </summary>
   internal static void ShowNoteList(NoteList noteList) => Dispatcher.UIThread.Post(() => Instance.ShowNoteListInThisWindow(noteList));

   /// <summary>
   /// Reloads the pages that show one of <paramref name="vocab"/>, whose sentences were reparsed after a change made outside the workspace, as in a<br/>
   /// vocab's match-condition window or a shared-condition's: a vocab's page shows the sentences it matches. There are none to reload before the workspace<br/>
   /// was ever opened. Can be called from any thread.
   /// </summary>
   internal static void ShowTheSentencesReparsedFor(IReadOnlyCollection<VocabNote> vocab) =>
      Dispatcher.UIThread.Post(() => _instance?._viewModel.ShowTheSentencesReparsedFor(vocab));

   /// <summary>Runs the window's shortcut bound to <paramref name="keyGesture"/>, if there is one, and says whether there was.</summary>
   internal bool TryRunWindowShortcut(string keyGesture)
   {
      if(!_windowShortcuts.TryGetValue(keyGesture, out var windowShortcut)) return false;

      windowShortcut();
      return true;
   }

   void ShowNote(JPNote note)
   {
      _viewModel.OpenNote(note);
      BringToFront();
   }

   void ShowTheVocab(CreatedOrExistingVocab vocab)
   {
      ShowNote(vocab.Vocab);
      if(vocab.ExistedAlready)
         MessageDialog.ShowOver(this, "The vocab exists already", $"\"{vocab.Vocab.Question.DisambiguationName}\" exists already, so it's opened rather than created: no two vocab may share a question.");
   }

   void ShowNoteInEditor(JPNote note)
   {
      _viewModel.EditNote(note);
      BringToFront();
   }

   /// <summary>
   /// Ctrl+T: adds a tag, picked in a dialog over the window, to the note the shown tab shows.<br/>
   /// The search's results grid takes Ctrl+T itself while it has the keyboard, for its selected notes.
   /// </summary>
   void AddATagToTheShownNote() => _viewModel.SelectedTab?.AddATagToTheShownNote(PickATagInADialogOverTheWindow);

   /// <summary>Ctrl+Shift+T: removes one of the tags of the note the shown tab shows, picked in a dialog over the window.</summary>
   void RemoveATagFromTheShownNote() => _viewModel.SelectedTab?.RemoveATagFromTheShownNote(PickATagInADialogOverTheWindow);

   /// <summary>Ctrl+M: opens the match-condition window of the vocab the shown tab shows, where its match-condition is edited as a tree.</summary>
   void OpenTheMatchConditionWindowOfTheShownVocab(TemporaryServiceLocator services) =>
      _viewModel.SelectedTab?.OpenTheMatchConditionWindowOfTheShownVocab(vocab => MatchConditionWindow.Open(vocab, services));

   Task<string?> PickATagInADialogOverTheWindow(TagPickerDialogViewModel dialog) => TagPickerDialog.ShowCenteredOverAsync(this, dialog);

   /// <summary>Ctrl+E. Afterwards the keyboard is on the page, so the note view shortcuts work whether the section opened or closed.</summary>
   void ToggleEditorSection()
   {
      _viewModel.ToggleEditorSection();
      FocusShownPage();
   }

   void ToggleNoteSearchInThisWindow()
   {
      if(IsActive && _viewModel.Navigation is { IsOpen: true, ShownTab: NavigationPaneTab.Search })
         CloseNavigationPane();
      else
         ShowAndFocusNoteSearch();
   }

   void CloseNavigationPane()
   {
      _viewModel.Navigation.IsOpen = false;
      FocusShownPage();
   }

   void ShowNoteListInThisWindow(NoteList noteList)
   {
      _viewModel.Navigation.ShowNoteList(noteList);
      BringToFront();
   }

   void FocusShownPage()
   {
      if(_viewModel.SelectedTab is not {} shownTab) return;

      if(TabViews.ContainerFromItem(shownTab) is not ContentPresenter { Child: INoteTabView shownTabView })
         throw new InvalidOperationException($"The shown tab has no {nameof(INoteTabView)}.");
      shownTabView.FocusPage();
   }

   void ShowAndFocusNoteSearch()
   {
      _viewModel.Navigation.ShowSearch();
      BringToFront();
      Dispatcher.UIThread.Post(FocusNoteSearch, DispatcherPriority.Background);
   }

   /// <summary>
   /// Posted by <see cref="ShowAndFocusNoteSearch"/>, so that it runs after the window is activated and the pane is laid out.<br/>
   /// The keyboard is usually in a tab's web view, which keeps it unless the window takes it back first.
   /// </summary>
   void FocusNoteSearch()
   {
      NativeKeyboardFocus.MoveToWindowItself(this);
      NavigationPane.FocusSearch();
   }

   /// <summary>Shows the window where it was when it was hidden or minimized, maximized or snapped included, and activates it.</summary>
   void BringToFront()
   {
      _placeKeeper.ShowItWhereItWas();
      Activate();
   }

   string GetClipboardText() => Clipboard?.TryGetTextAsync().Result ?? string.Empty;

   /// <summary>Middle-clicking a tab's header closes the tab, as in a browser.</summary>
   void OnTabHeaderPointerReleased(object? sender, PointerReleasedEventArgs e)
   {
      if(e.InitialPressMouseButton == MouseButton.Middle && sender is Control { DataContext: NoteTabViewModel tab })
         tab.Close();
   }

   /// <summary>Closing the workspace saves its state, and then ends JAStudio, or, when that doesn't, only hides the workspace (<see cref="ClosingItEndsJAStudio"/>).</summary>
   protected override void OnClosing(WindowClosingEventArgs e)
   {
      base.OnClosing(e);
      _viewModel.SaveTheState();
      if(ClosingItEndsJAStudio) return;

      e.Cancel = true;
      Hide();
   }

   /// <summary>
   /// Puts the workspace away, as Ctrl+Shift+O does, here and in Anki, whose Ctrl+Shift+O brings it back. The standalone JAStudio minimizes it:<br/>
   /// hidden, it would have no window left to bring it back from while Anki doesn't run, and would hold its corpus checkout unseen. The headless<br/>
   /// JAStudio, which has no screen to minimize it on, hides it.
   /// </summary>
   void PutAway()
   {
      if(ClosingItEndsJAStudio) WindowState = WindowState.Minimized;
      else Hide();
   }

   /// <summary>
   /// Whether closing the workspace ends JAStudio: it does in the standalone JAStudio, whose application shuts down when its main window, the workspace,<br/>
   /// closes. The headless JAStudio has no desktop application.
   /// </summary>
   static bool ClosingItEndsJAStudio =>
      Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime { ShutdownMode: ShutdownMode.OnMainWindowClose };
}
