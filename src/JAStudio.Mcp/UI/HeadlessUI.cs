using System;
using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Threading;
using JAStudio.Core;
using JAStudio.Core.UI;
using JAStudio.Core.UI.Web;
using JAStudio.Mcp.UI.Screen;
using JAStudio.UI;
using Testalonia;

namespace JAStudio.Mcp.UI;

/// <summary>
/// JAStudio's UI where there is no screen, the headless JAStudio's: its windows open, are laid out and are drawn with Skia as on a screen, on a<br/>
/// <see cref="Desktop"/> that exists only in memory, and web pages, such as the workspace's note pages, are rendered as images by a browser<br/>
/// (<see cref="WebPageImages"/>), so that Claude can look at them, and drive them through <see cref="Screen"/>, on the real corpus.
/// </summary>
/// <remarks>
/// It runs on a thread of its own, which <see cref="Dispatcher.UIThread"/> is then. Avalonia sets its application up only once in a process, so a process starts one headless UI at most.
/// </remarks>
public sealed class HeadlessUI
{
   /// <summary>
   /// How long the UI is given, after it has handled what an action started, for work the action started in the background, such as a search:<br/>
   /// there's no telling when that work is done, and it reports back on the UI thread.
   /// </summary>
   readonly TimeSpan _howLongBackgroundWorkIsWaitedFor;

   HeadlessUI(IDesktop desktop, IWebPageImages webPageImages, TimeSpan howLongBackgroundWorkIsWaitedFor)
   {
      Desktop = desktop;
      Screen = new HeadlessScreen(desktop);
      WebPageImages = webPageImages;
      _howLongBackgroundWorkIsWaitedFor = howLongBackgroundWorkIsWaitedFor;
   }

   /// <summary>
   /// The desktop the windows are on, with the mouse and the keyboard that use them as a person does. <see cref="IDesktop.Run{TResult}"/> runs what<br/>
   /// reads the windows on the UI thread. If work that the UI did on its own before the call threw an exception, the call throws it in an<br/>
   /// <see cref="EarlierUnhandledException"/>, and does nothing else.
   /// </summary>
   public IDesktop Desktop { get; }

   /// <summary>The dispatcher of the UI thread, which every window lives on, and which the work JAStudio posts to its UI thread runs on.</summary>
   public Dispatcher UIThread { get; } = Dispatcher.UIThread;

   /// <summary>How the headless UI renders web pages, which it has no native web view to show in.</summary>
   public IWebPageImages WebPageImages { get; }

   /// <summary>What is on the <see cref="Desktop"/>, as the screen-tools show it to Claude.</summary>
   /// <remarks>Used on the UI thread only, through <see cref="IDesktop.Run{TResult}"/>.</remarks>
   public HeadlessScreen Screen { get; }

   /// <summary>
   /// Runs <paramref name="action"/> on the UI thread, such as a click, then waits until the UI has handled what it started, and has had<br/>
   /// <see cref="_howLongBackgroundWorkIsWaitedFor"/> for work in the background, so that what follows sees the UI as the action left it.
   /// </summary>
   public void Do(Action action)
   {
      Desktop.Run(action);
      WaitForBackgroundWork();
   }

   /// <summary>Runs <paramref name="function"/> on the UI thread as <see cref="Do(Action)"/> runs an action, and returns its result.</summary>
   public TResult Do<TResult>(Func<TResult> function)
   {
      var result = Desktop.Run(function);
      WaitForBackgroundWork();
      return result;
   }

   /// <summary>Opens a window with <paramref name="open"/>, on the UI thread, renders it as it is once it has handled what opening it started, and closes it.</summary>
   public PngImage RenderAndClose(Func<Window> open) => Desktop.Run(() =>
   {
      var window = open();
      var image = ImageOf(window);
      window.Close();
      return image;
   });

   /// <summary>
   /// Shows a window with <paramref name="show"/>, on the UI thread, lets <paramref name="prepare"/> change it once it has handled what showing it<br/>
   /// started, such as choose one of its tabs, and renders it as it then is. The window stays open, on the <see cref="Desktop"/>.
   /// </summary>
   public PngImage Render(Func<Window> show, Action<Window> prepare) => Desktop.Run(() =>
   {
      var window = show();
      Desktop.WaitUntilIdle();
      prepare(window);
      return ImageOf(window);
   });

   /// <summary>
   /// Creates the workspace window of the JAStudio whose services are <paramref name="services"/>, as the standalone JAStudio does as it starts,<br/>
   /// with its tabs showing their pages as images.
   /// </summary>
   public void CreateTheWorkspaceWindow(TemporaryServiceLocator services) =>
      Desktop.Run(() => UIApp.InitializeWorkspaceWindowShowingPagesAsImages(services, WebPageImages));

   /// <summary>
   /// Starts the headless UI, rendering web pages with <paramref name="webPageImages"/>, and waits until Avalonia's application is set up on its thread.<br/>
   /// <paramref name="howLongBackgroundWorkIsWaitedFor"/> is how long an action (<see cref="Do{TResult}"/>) gives the work it started in the background:<br/>
   /// a quarter of a second does for JAStudio's searches; the specifications' windows do no work in the background.
   /// </summary>
   public static HeadlessUI Start(IWebPageImages webPageImages, TimeSpan howLongBackgroundWorkIsWaitedFor) =>
      new(IDesktop.Start(() => AppBuilder.Configure<UIApp>().UseSkia()), webPageImages, howLongBackgroundWorkIsWaitedFor);

   /// <summary>Lets the UI handle what an action started, and gives work in the background <see cref="_howLongBackgroundWorkIsWaitedFor"/>.</summary>
   void WaitForBackgroundWork()
   {
      var waited = Stopwatch.StartNew();
      Desktop.WaitUntil(() => waited.Elapsed >= _howLongBackgroundWorkIsWaitedFor, "the work in the background had been given its time");
   }

   /// <summary><paramref name="window"/> as it's drawn once it has handled what was started, with what is open over it, such as a menu.</summary>
   PngImage ImageOf(Window window)
   {
      using var screenshot = Desktop.CaptureScreenshot(window);
      return screenshot.ToPngImage();
   }
}
