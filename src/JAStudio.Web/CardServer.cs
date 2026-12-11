using System;
using System.Collections.Frozen;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Compze.Abstractions;
using Compze.DependencyInjection;
using Compze.DependencyInjection.Abstractions;
using Compze.DependencyInjection.Extensions.Hosting;
using Compze.Threading.Tasks;
using JAStudio.Core;
using JAStudio.Core.Storage.Media;
using JAStudio.Core.SysUtils;
using JAStudio.Core.UI.Web;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using MudBlazor.Services;

namespace JAStudio.Web;

/// <summary>
/// Hosts a Blazor Server application on localhost: the pages of JAStudio's notes and of their cards, which JAStudio's workspace shows, and Anki's<br/>
/// reviewer and previewer in an iframe, and the requests the Anki add-on makes of JAStudio (<see cref="EndpointsForTheAnkiAddOn"/>).
/// </summary>
public class CardServer
{
   readonly IRootResolver _parentResolver;
   readonly INoteLinkOpener _noteLinkOpener;
   readonly IWorkspaceToggles _workspaceToggles;
   WebApplication? _app;

   /// <param name="parentResolver">JAStudio's services, which the pages and the requests are given.</param>
   /// <param name="noteLinkOpener">What opens the note of a note link clicked on a page, and the note Anki shows (<see cref="EndpointsForTheAnkiAddOn"/>).</param>
   /// <param name="workspaceToggles">What Anki's keys and its JA Studio menu toggle of JAStudio's workspace (<see cref="EndpointsForTheAnkiAddOn"/>).</param>
   public CardServer(IRootResolver parentResolver, INoteLinkOpener noteLinkOpener, IWorkspaceToggles workspaceToggles)
   {
      _parentResolver = parentResolver;
      _noteLinkOpener = noteLinkOpener;
      _workspaceToggles = workspaceToggles;
   }

   public int Port { get; private set; }

   /// <summary>
   /// The address the card pages are asked for at: the IPv4 loopback address, which the server listens on, not <c>localhost</c>.
   /// </summary>
   /// <remarks>
   /// On Windows, <c>localhost</c> resolves to the IPv6 loopback address first, which the server doesn't listen on, and a client such as<br/>
   /// <see cref="System.Net.Http.HttpClient"/> waits about 2 seconds for that connection to be refused before trying the IPv4 one: 2 seconds<br/>
   /// for every connection, which the CardServer's specifications spent in each of them.
   /// </remarks>
   public Uri BaseUrl => new($"http://127.0.0.1:{Port}");

   /// <summary>
   /// Starts the Kestrel web server on a port the system picks, which <see cref="Port"/> then gives: whoever calls the server is told the port, as<br/>
   /// the Anki add-on is by the primary JAStudio's access file, so no port has to be kept free for it.
   /// </summary>
   public void StartOnAPortTheSystemPicks()
   {
      var assemblyDir = JAStudiosAssemblies.Folder.FullName;
      var builder = WebApplication.CreateBuilder(new WebApplicationOptions
      {
         EnvironmentName = "Production",
         ApplicationName = typeof(CardServer).Assembly.GetName().Name!,
         ContentRootPath = assemblyDir,
         WebRootPath = Path.Combine(assemblyDir, "wwwroot"),
      });
      builder.WebHost.ConfigureKestrel(options => options.Listen(IPAddress.Loopback, 0));
      builder.WebHost.UseStaticWebAssets();

      builder.Services.AddRazorComponents()
                      .AddInteractiveServerComponents();

      builder.Services.AddMudServices();
      builder.Services.AddSingleton<WebRootFiles>();
      builder.Services.AddSingleton(_noteLinkOpener); // for the pages' right-click menu (RightClickMenu)

      builder.Services.AddCors(options =>
         options.AddDefaultPolicy(policy =>
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod()));

      // Hook the parent Compze container in as the service provider for this child host.
      // Singletons delegate to the parent; ASP.NET Core / MudBlazor / Razor services
      // registered above are added on top.
      _parentResolver.Resolve<IChildContainerHostIntegration>()
                     .UseChildContainerAsServiceProviderFor(builder.Host);

      _app = builder.Build();

      _app.UseCors();
      _app.UseStaticFiles();
      _app.UseAntiforgery();

      // UseAntiforgery() adds 'frame-ancestors: self' which blocks cross-origin iframes.
      // Override it so Anki's reviewer webview (on a different port) can frame our pages.
      _app.Use(async (context, next) =>
      {
         context.Response.OnStarting(() =>
         {
            context.Response.Headers["Content-Security-Policy"] = "frame-ancestors *";
            return Task.CompletedTask;
         });
         await next().caf();
      });

      _app.MapRazorComponents<Components.App>()
          .AddInteractiveServerRenderMode();

      ConfigureMediaEndpoint(_app);
      ConfigureOpenInBrowserEndpoint(_app);
      ConfigureOpenInWorkspaceEndpoint(_app);
      ConfigureOpenInPreviewerEndpoint(_app);
      EndpointsForTheAnkiAddOn.MapOn(_app, _noteLinkOpener, _workspaceToggles);

      try
      {
         _app.StartAsync().GetAwaiter().GetResult();
      }
      catch
      {
         _app.DisposeAsync().AsTask().GetAwaiter().GetResult();
         _app = null;
         throw;
      }

      // Resolve the actual port assigned by the OS
      var address = _app.Urls.First();
      Port = new Uri(address).Port;
      CardServerUrl.BaseUrl = BaseUrl;
      Console.WriteLine($"[CardServer] Listening on {BaseUrl}");
   }

   static void ConfigureMediaEndpoint(WebApplication app)
   {
      // Serve media files from the storage directory by original filename.
      // URL: /media?name={filename}
      app.MapGet("/media", (string name, MediaFileIndex index) =>
      {
         var attachment = index.TryGetByOriginalFileName(name)
                       ?? throw new InvalidOperationException($"No media file found for: {name}");

         var contentType = MediaContentTypesByExtension.GetValueOrDefault(Path.GetExtension(attachment.FilePath), "application/octet-stream");
         return Results.File(attachment.FilePath, contentType, enableRangeProcessing: true);
      });
   }

   /// <summary>The content type the media endpoint serves a file with, by its name's extension, whatever its case. A file of any other extension is served as <c>application/octet-stream</c>.</summary>
   static readonly FrozenDictionary<string, string> MediaContentTypesByExtension = new Dictionary<string, string>
   {
      [".mp3"] = "audio/mpeg",
      [".ogg"] = "audio/ogg",
      [".wav"] = "audio/wav",
      [".m4a"] = "audio/mp4",
      [".jpg"] = "image/jpeg",
      [".jpeg"] = "image/jpeg",
      [".png"] = "image/png",
      [".gif"] = "image/gif",
      [".webp"] = "image/webp",
      [".svg"] = "image/svg+xml",
   }.ToFrozenDictionary(StringComparer.OrdinalIgnoreCase);

   void ConfigureOpenInBrowserEndpoint(WebApplication app)
   {
      // API endpoint for opening a note card in the system browser.
      // Called by card.js on Shift+Click on a NoteLink.
      app.MapGet("/api/open-in-browser/{noteType}/{noteId}", (string noteType, string noteId) =>
      {
         //refactor: the note page's path is CardServerUrl.NotePagePath's, written out again here because this endpoint has the note's type and id,
         //   not the note. One method in CardServerUrl, given the type and the id, should build the path for both.
         var url = new Uri(BaseUrl, $"/card/{noteType}/back?NoteId={noteId}");
         Process.Start(new ProcessStartInfo(url.AbsoluteUri) { UseShellExecute = true });
         return Results.Ok();
      });
   }

   void ConfigureOpenInWorkspaceEndpoint(WebApplication app)
   {
      // API endpoint for opening a note in JAStudio's workspace.
      // Called by card.js on a plain click on a NoteLink inside Anki's reviewer.
      app.MapGet("/api/open-in-workspace/{noteId}", (string noteId) =>
      {
         _noteLinkOpener.OpenInWorkspace(EntityId.Parse(noteId));
         return Results.Ok();
      });
   }

   void ConfigureOpenInPreviewerEndpoint(WebApplication app)
   {
      // API endpoint for opening a note in the Anki previewer.
      // Called by card.js on Ctrl+Click on a NoteLink.
      app.MapGet("/api/open-in-previewer/{noteId}", (string noteId) =>
      {
         _noteLinkOpener.OpenInAnkiPreviewer(EntityId.Parse(noteId));
         return Results.Ok();
      });
   }

   /// <summary>
   /// Stops the web server, as JAStudio stops. The connections still open after <see cref="HowLongOpenConnectionsAreWaitedFor"/> are aborted.
   /// </summary>
   public async Task StopAsync()
   {
      if(_app != null)
      {
         using var waitingForTheOpenConnections = new CancellationTokenSource(HowLongOpenConnectionsAreWaitedFor);
         await _app.StopAsync(waitingForTheOpenConnections.Token).caf();
         await _app.DisposeAsync().caf();
         _app = null;
         Console.WriteLine("[CardServer] Stopped");
      }
   }

   /// <summary>
   /// How long stopping waits for the connections still open to close. They're the pages' live connections (Blazor's circuits), which last as long<br/>
   /// as their pages, and the pages close with JAStudio: waited for until they ended, they held the standalone JAStudio's process for 30 seconds,<br/>
   /// ASP.NET's own shutdown timeout, after its window closed (2026-11-13).
   /// </summary>
   static readonly TimeSpan HowLongOpenConnectionsAreWaitedFor = TimeSpan.FromSeconds(1);
}
