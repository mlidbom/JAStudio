using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Compze.Threading.Tasks;
using ModelContextProtocol.Client;

namespace JAStudio.Mcp.Gateway.Connections;

/// <summary>
/// An MCP client connected to the MCP server of a JAStudio over HTTP, as the gateway connects to it, together with the HTTP transport it was<br/>
/// created with. Disposing it disposes both.
/// </summary>
/// <remarks>
/// The MCP SDK's client doesn't dispose the transport it was created with, and the transport holds the HTTP client it makes, with its<br/>
/// connections to the server: left undisposed, they would wait for the finalizer, once for each connection the gateway made.
/// </remarks>
/// <remarks>review-naming: McpClientOverHttp is a name the disposal-warnings haigent chose (2026-12-09).</remarks>
sealed class McpClientOverHttp : IAsyncDisposable
{
   readonly HttpClientTransport _transport;

   McpClientOverHttp(HttpClientTransport transport, McpClient client)
   {
      _transport = transport;
      Client = client;
   }

   /// <summary>The client, which lists and calls the server's tools.</summary>
   public McpClient Client { get; }

   /// <summary>
   /// A client connected to the MCP server of a JAStudio at <paramref name="mcpServer"/>. It waits for the server's first answer for as long as<br/>
   /// connecting may take, without the MCP SDK's separate time limit of 5 seconds on it, and for each tool's answer for as long as the tool takes.
   /// </summary>
   /// <remarks>
   /// The SDK's transport otherwise makes its own <see cref="HttpClient"/>, which gives up on a request after 100 seconds. A tool that takes longer,<br/>
   /// such as <c>save_every_note</c>, which writes every note's file and took about 2 minutes on 2026-12-11, then failed in the gateway with no reason<br/>
   /// given, while the JAStudio went on with it, and the calls after it waited for it to end.
   /// </remarks>
   /// <remarks>
   /// By default the SDK's client gives the server 5 seconds to answer its first request, <c>server/discover</c>, then takes it for a server of an<br/>
   /// older revision of the protocol, and falls back to that revision's handshake (<see cref="McpClientOptions.DiscoverProbeTimeout"/>). A JAStudio's<br/>
   /// server speaks the current revision, so its clients need no fallback, and the fallback has failed against it: on 2026-11-15 specifications<br/>
   /// that took 7 seconds to connect, right after a build, failed in the fallback's handshake with "The MCP-Protocol-Version header value<br/>
   /// '2026-07-28' does not match body params.protocolVersion value '2025-11-25'". A limit of milliseconds didn't reproduce it, so what more than<br/>
   /// the limit passing it takes isn't known.
   /// </remarks>
   public static async Task<McpClientOverHttp> ConnectedToAsync(Uri mcpServer, CancellationToken cancellationToken)
   {
#pragma warning disable CA2000 //review: The McpClientOverHttp made with it owns it, and disposes it with itself. Should connecting fail, the catch disposes it.
      var transport = new HttpClientTransport(new HttpClientTransportOptions { Endpoint = mcpServer }, new HttpClient { Timeout = Timeout.InfiniteTimeSpan }, ownsHttpClient: true);
#pragma warning restore CA2000
      try
      {
         var client = await McpClient.CreateAsync(transport, new McpClientOptions { DiscoverProbeTimeout = Timeout.InfiniteTimeSpan }, cancellationToken: cancellationToken).caf();
         return new McpClientOverHttp(transport, client);
      }
      catch
      {
         await transport.DisposeAsync().caf();
         throw;
      }
   }

   public async ValueTask DisposeAsync()
   {
      await Client.DisposeAsync().caf();
      await _transport.DisposeAsync().caf();
   }
}
