using System;
using System.IO;
using System.Text;
using Avalonia;
using Avalonia.Controls;
using Compze.Internals.Logging;
using JAStudio.SourceCheckouts;
using JAStudio.UI;

namespace JAStudio.StandaloneHost;

/// <summary>
/// The standalone JAStudio: JAStudio with its workspace window, as a program of its own, which the Anki add-on asks over HTTP. It's started on a<br/>
/// source checkout, such as <c>C:\Dev\JAStudio</c>, and works on it: on its corpus checkout, its configuration, its window places and its<br/>
/// workspace's state. So the JAStudios of two checkouts, such as main's and a branch's, can run side by<br/>
/// side, which Anki, one instance at a time, can't. Closing the workspace ends it. See <c>dev_docs/standalone-jastudio.md</c>.
/// </summary>
static class Program
{
   /// <summary>Avalonia's configuration of JAStudio's UI application, which Rider's Avalonia previewer calls too.</summary>
   public static AppBuilder BuildAvaloniaApp() => AppBuilder.Configure<UIApp>().UsePlatformDetect().LogToTrace();

   /// <param name="args">The source checkout to work on, such as <c>C:\Dev\JAStudio</c>.</param>
   [STAThread]
   public static int Main(string[] args)
   {
      Console.OutputEncoding = Encoding.UTF8;
      WriteTheLogToStandardOutput();
      CompzeLogger.LogLevel = LogLevel.Info;
      EndAtOnceOnAnExceptionNothingHandled();

      var jastudio = StandaloneJAStudio.StartOn(TheSourceCheckoutIn(args));
      var exitCode = BuildAvaloniaApp()
                    .AfterSetup(_ => jastudio.ShowTheWorkspace())
                    .StartWithClassicDesktopLifetime(args, ShutdownMode.OnMainWindowClose);
      jastudio.Stop();
      return exitCode;
   }

   /// <summary>
   /// Writes every log line, Compze's and JAStudio's, to the standard output rather than Compze's default, the standard error, where Rider's run<br/>
   /// console shows each line as an error (Magnus, 2026-12-07).
   /// </summary>
   static void WriteTheLogToStandardOutput() => CompzeLogger.Backend = ILogBackend.StandardOutput;

   /// <summary>
   /// Ends JAStudio at once on an exception nothing handled, as any program ends, writing the exception to the standard error and Windows' event log.<br/>
   /// What fails in the UI thread's work, such as a click's handler, is shown to the person instead, and JAStudio keeps running<br/>
   /// (<see cref="StandaloneJAStudio.ShowTheWorkspace"/>): this is for what fails on another thread, with nothing to handle it.
   /// </summary>
   /// <remarks>
   /// Otherwise the window stays open, hung: the generic hosts, JAStudio's and its card server's, hold the ending process for their shutdown timeouts,<br/>
   /// waiting to be disposed by code the exception skipped.
   /// </remarks>
   static void EndAtOnceOnAnExceptionNothingHandled() =>
      AppDomain.CurrentDomain.UnhandledException += (_, unhandled) =>
         Environment.FailFast("An exception nothing in the standalone JAStudio handled.", unhandled.ExceptionObject as Exception);

   static SourceCheckout TheSourceCheckoutIn(string[] args) =>
      args is [var path]
         ? SourceCheckout.In(new DirectoryInfo(path))
         : throw new ArgumentException($"Expected the source checkout to work on. Got: {string.Join(' ', args)}");
}
