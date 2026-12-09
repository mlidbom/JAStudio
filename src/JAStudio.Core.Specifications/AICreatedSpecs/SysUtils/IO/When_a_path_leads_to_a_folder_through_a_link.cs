using System;
using System.IO;
using Compze.Internals.SystemCE;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.SysUtils.IO;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs.SysUtils.IO;

/// <summary>
/// A path that leads to a folder through a link, such as the path to a source checkout's corpus checkout through a link to the source checkout,<br/>
/// gives the same folder as the path to the folder itself (<see cref="DirectoryInfoExtensions.TheFolderItself"/>).
/// </summary>
public class When_a_path_leads_to_a_folder_through_a_link : IAIGeneratedSpec, IDisposable
{
   readonly DirectoryInfo _folder = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), $"JAStudio_links_{Guid.NewGuid():N}"));
   readonly DirectoryInfo _theSourceCheckout;
   readonly DirectoryInfo _theLinkToTheSourceCheckout;

   public When_a_path_leads_to_a_folder_through_a_link()
   {
      _theSourceCheckout = _folder.CreateSubdirectory("checkout");
      _theSourceCheckout.CreateSubdirectory("corpus");
      _theLinkToTheSourceCheckout = (DirectoryInfo)Directory.CreateSymbolicLink(Path.Combine(_folder.FullName, "a_link_to_the_checkout"), _theSourceCheckout.FullName);
   }

   static string TheFolderItselfThrough(DirectoryInfo folder, string subfolder) => new DirectoryInfo(Path.Combine(folder.FullName, subfolder)).TheFolderItself().FullName;

   [XF] public void a_path_through_the_link_gives_the_same_folder_as_the_path_to_the_folder_itself() =>
      TheFolderItselfThrough(_theLinkToTheSourceCheckout, "corpus").Must().Be(TheFolderItselfThrough(_theSourceCheckout, "corpus"));

   [XF] public void the_link_itself_gives_the_folder_it_links_to() =>
      _theLinkToTheSourceCheckout.TheFolderItself().FullName.Must().Be(_theSourceCheckout.TheFolderItself().FullName);

   [XF] public void the_folder_itself_is_not_the_link() =>
      TheFolderItselfThrough(_theLinkToTheSourceCheckout, "corpus").Must().Satisfy(it => !it.StartsWithOrdinal(_theLinkToTheSourceCheckout.FullName));

   public void Dispose()
   {
      _theLinkToTheSourceCheckout.Delete();
      _folder.Delete(recursive: true);
      GC.SuppressFinalize(this);
   }
}
