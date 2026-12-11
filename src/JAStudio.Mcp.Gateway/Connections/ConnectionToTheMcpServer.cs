using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Compze.Threading.Tasks;
using JAStudio.Mcp.Discovery;
using ModelContextProtocol.Server;

namespace JAStudio.Mcp.Gateway.Connections;

/// <summary>
/// The gateway's connection to the MCP server of a run of a JAStudio, and that server's tools, which the gateway offers Claude Code as its own, named<br/>
/// after the connection (<see cref="JAStudioTool"/>), for as long as the connection lasts, forwarding each call over it.
/// </summary>
sealed class ConnectionToTheMcpServer : IAsyncDisposable
{
   readonly McpClientOverHttp _mcpServerConnection;

   /// <summary>The JAStudio's tools, as the gateway offers them.</summary>
   readonly IReadOnlyList<JAStudioTool> _tools;

   readonly McpServerPrimitiveCollection<McpServerTool> _toolsOfferedToClaudeCode;

   ConnectionToTheMcpServer(RunningJAStudio jastudio, McpClientOverHttp mcpServerConnection, IReadOnlyList<JAStudioTool> tools, McpServerPrimitiveCollection<McpServerTool> toolsOfferedToClaudeCode)
   {
      JAStudio = jastudio;
      _mcpServerConnection = mcpServerConnection;
      _tools = tools;
      _toolsOfferedToClaudeCode = toolsOfferedToClaudeCode;
   }

   /// <summary>The run of the JAStudio whose MCP server this is connected to.</summary>
   public RunningJAStudio JAStudio { get; }

   /// <summary>The names the JAStudio's tools have in the JAStudio, for the gateway's reports.</summary>
   public IEnumerable<string> NamesOfTheTools => _tools.Select(it => it.NameInTheJAStudio);

   /// <summary>
   /// Connects to the MCP server of <paramref name="jastudio"/>, and offers its tools in <paramref name="toolsOfferedToClaudeCode"/>, named after the<br/>
   /// connection <paramref name="connection"/>: changing the collection tells Claude Code that the gateway's tools changed.
   /// </summary>
   public static async Task<ConnectionToTheMcpServer> OpenAsync(RunningJAStudio jastudio,
                                                                ConnectionName connection,
                                                                McpServerPrimitiveCollection<McpServerTool> toolsOfferedToClaudeCode,
                                                                CancellationToken cancellationToken)
   {
#pragma warning disable CA2000 //review: The connection made with it owns it, and disposes it with itself. Should listing the tools fail, the catch disposes it.
      var mcpServerConnection = await McpClientOverHttp.ConnectedToAsync(jastudio.McpServer, cancellationToken).caf();
#pragma warning restore CA2000
      try
      {
         IReadOnlyList<JAStudioTool> tools = [.. (await mcpServerConnection.Client.ListToolsAsync(cancellationToken: cancellationToken).caf()).Select(it => new JAStudioTool(it.ProtocolTool, connection, mcpServerConnection.Client))];

         var connectionToTheMcpServer = new ConnectionToTheMcpServer(jastudio, mcpServerConnection, tools, toolsOfferedToClaudeCode);
         connectionToTheMcpServer.OfferTheTools();
         return connectionToTheMcpServer;
      }
      catch
      {
         await mcpServerConnection.DisposeAsync().caf();
         throw;
      }
   }

   void OfferTheTools()
   {
      using var _ = _toolsOfferedToClaudeCode.DeferChangedEvents();
      foreach(var tool in _tools) _toolsOfferedToClaudeCode.Add(tool);
   }

   void WithdrawTheTools()
   {
      using var _ = _toolsOfferedToClaudeCode.DeferChangedEvents();
      foreach(var tool in _tools) _toolsOfferedToClaudeCode.Remove(tool);
   }

   /// <summary>Ends the connection: withdraws the tools, and closes the connection to the JAStudio's MCP server.</summary>
   public async ValueTask DisposeAsync()
   {
      WithdrawTheTools();
      await _mcpServerConnection.DisposeAsync().caf();
   }
}
