using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Mcp.Discovery;

// ReSharper disable InconsistentNaming

namespace JAStudio.Mcp.Specifications.Discovery;

/// <summary>
/// Builds of JAStudio from before 2026-12-03 announced the add-on folder they were started on, a source checkout's <c>src</c> folder, where newer<br/>
/// ones announce the source checkout itself (<see cref="RunningJAStudio.SourceCheckout"/>). The builds of every checkout share the announcements,<br/>
/// so each reads the other's (<see cref="RunningJAStudios.AnnouncementsAsJson"/>).
/// </summary>
public class When_builds_from_before_the_source_checkout_share_the_announcements
{
   static readonly DirectoryInfo TheSourceCheckout = new(Path.Combine(Path.GetTempPath(), "a-source-checkout"));
   static readonly DirectoryInfo ItsCorpusCheckout = new(Path.Combine(TheSourceCheckout.FullName, "corpus"));
   static readonly RunningJAStudios.AnnouncementsAsJson TheJson = new();

   public class an_announcement_by_such_a_build : When_builds_from_before_the_source_checkout_share_the_announcements
   {
      readonly RunningJAStudio _asThisBuildReadsIt;

      public an_announcement_by_such_a_build()
      {
         var json = JsonSerializer.SerializeToUtf8Bytes(new[]
         {
            new
            {
               host = "Standalone",
               mcpServer = "http://127.0.0.1:5000/",
               corpusCheckout = ItsCorpusCheckout.FullName,
               addOnFolder = Path.Combine(TheSourceCheckout.FullName, "src"),
               processId = Environment.ProcessId,
               processStartTime = DateTime.UtcNow
            }
         });
         _asThisBuildReadsIt = TheJson.Deserialize(json).Single();
      }

      [XF] public void names_as_its_source_checkout_the_folder_its_add_on_folder_is_in() =>
         _asThisBuildReadsIt.SourceCheckout.FullName.Must().Be(TheSourceCheckout.FullName);
   }

   public class an_announcement_by_this_build : When_builds_from_before_the_source_checkout_share_the_announcements
   {
      readonly JsonElement _asTheJson;

      public an_announcement_by_this_build()
      {
         var jastudio = RunningJAStudio.InThisProcess(JAStudioHost.Standalone, new Uri("http://127.0.0.1:5000/"), ItsCorpusCheckout, TheSourceCheckout);
         _asTheJson = JsonDocument.Parse(TheJson.Serialize([jastudio])).RootElement[0];
      }

      [XF] public void names_its_source_checkout() => _asTheJson.GetProperty("sourceCheckout").GetString().Must().Be(TheSourceCheckout.FullName);

      [XF] public void names_too_the_add_on_folder_such_a_build_finds_the_source_checkout_above() =>
         _asTheJson.GetProperty("addOnFolder").GetString().Must().Be(Path.Combine(TheSourceCheckout.FullName, "src"));
   }
}
