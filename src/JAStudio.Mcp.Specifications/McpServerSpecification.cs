using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using Compze.DependencyInjection.Abstractions;
using JAStudio.Core.Note.Collection;
using JAStudio.Core.Specifications;
using JAStudio.Core.TestUtils;
using JAStudio.Mcp.Gateway.Connections;
using JAStudio.Mcp.UI;
using ModelContextProtocol.Protocol;

namespace JAStudio.Mcp.Specifications;

/// <summary>
/// A collection that starts empty, served by JAStudio's MCP server, with a client connected to the server over HTTP as the MCP gateway connects<br/>
/// to it: specifications call the tools as Claude does, through the gateway. The collection is loaded before the server starts, as a JAStudio<br/>
/// loads its collection before it's used, unless a specification is of one not loaded yet (<see cref="TheCollection.NotLoadedYet"/>).
/// </summary>
public abstract class McpServerSpecification : SpecificationStartingWithAnEmptyCollection
{
   /// <summary>How tool results are read back: as the server writes them, with property names in camel case and enum values by name.</summary>
   static readonly JsonSerializerOptions ToolResultJsonOptions = new(JsonSerializerDefaults.Web) { Converters = { new JsonStringEnumConverter() } };

   readonly JAStudioMcpServer _server;
   readonly McpClientOverHttp _clientOverHttp;

   /// <summary>Whether the specification's JAStudio has loaded its collection when its server starts.</summary>
   #pragma warning disable CA1711 // "Collection" is the domain's word here: JAStudio's collection of notes, as Anki has its own, not a .NET collection (Magnus, 2026-12-09).
   protected enum TheCollection
   #pragma warning restore CA1711
   {
      Loaded,

      /// <summary>Not loaded yet, as in a live JAStudio whose server has started and whose collection is still loading, or failed to load.</summary>
      NotLoadedYet
   }

   protected McpServerSpecification() : this(NotesKept.InMemory) {}

   /// <summary>The server of a JAStudio whose notes are kept as <paramref name="notesKept"/> says.</summary>
   protected McpServerSpecification(NotesKept notesKept) : this(notesKept, TheCollection.Loaded, jastudio => JAStudioMcpServer.Start(jastudio, port: 0)) {}

   /// <summary>The server of a JAStudio whose collection is as <paramref name="collection"/> says.</summary>
   protected McpServerSpecification(TheCollection collection) : this(NotesKept.InMemory, collection, jastudio => JAStudioMcpServer.Start(jastudio, port: 0)) {}

   /// <summary>The server of a JAStudio whose UI is <paramref name="headlessUI"/>, as the headless JAStudio's is, with the tools that need it.</summary>
   protected McpServerSpecification(HeadlessUI headlessUI) :
      this(NotesKept.InMemory, TheCollection.Loaded, jastudio => JAStudioMcpServer.StartWithTheHeadlessUI(jastudio, port: 0, headlessUI)) {}

   McpServerSpecification(NotesKept notesKept, TheCollection collection, Func<IRootResolver, JAStudioMcpServer> startTheServer) : base(notesKept)
   {
      if(collection == TheCollection.Loaded) GetService<JPCollection>().ReloadFromBackend();
      _server = startTheServer(GetService<IRootResolver>());
      _clientOverHttp = McpClientOverHttp.ConnectedToAsync(_server.Url, CancellationToken.None).GetAwaiter().GetResult();
   }

   /// <summary>The address the server listens at.</summary>
   protected Uri ServerUrl => _server.Url;

   /// <summary>The tools the server offers, as the gateway lists them.</summary>
   protected IReadOnlyList<Tool> ListTools() => [.. _clientOverHttp.Client.ListToolsAsync().AsTask().GetAwaiter().GetResult().Select(it => it.ProtocolTool)];

   protected CallToolResult CallTool(string toolName, Dictionary<string, object?> arguments) =>
      _clientOverHttp.Client.CallToolAsync(toolName, arguments).AsTask().GetAwaiter().GetResult();

   /// <summary>The text a tool answered with: every tool here answers with a single text.</summary>
   protected static string TextOf(CallToolResult result) => result.Content.OfType<TextContentBlock>().Single().Text;

   /// <summary>
   /// A tool's answer read back into the type the tool answered with, which the tool wrote as JSON. A tool that failed answered with its exception<br/>
   /// instead, which this throws with, rather than failing to read the exception's text as JSON.
   /// </summary>
   protected static TResult ResultOf<TResult>(CallToolResult result)
   {
      if(result.IsError == true) throw new InvalidOperationException($"The tool failed: {TextOf(result)}");

      return JsonSerializer.Deserialize<TResult>(TextOf(result), ToolResultJsonOptions) ?? throw new InvalidOperationException($"The tool answered null: {TextOf(result)}");
   }

   public override void Dispose()
   {
      _clientOverHttp.DisposeAsync().AsTask().GetAwaiter().GetResult();
      _server.StopAsync().GetAwaiter().GetResult();
      base.Dispose();
      GC.SuppressFinalize(this);
   }
}
