namespace JAStudio.Mcp.Discovery;

/// <summary>What a running JAStudio runs in: one of JAStudio's own hosts, each a program of its own.</summary>
public enum JAStudioHost
{
   /// <summary>The standalone JAStudio, <c>JAStudio.StandaloneHost</c>: JAStudio with its workspace window, which the Anki add-on asks over HTTP.</summary>
   Standalone,

   /// <summary>The headless JAStudio, <c>JAStudio.HeadlessHost</c>, which Claude's MCP gateway starts: JAStudio without Anki or a screen.</summary>
   Headless
}
