using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net.Http;
using System.Security.Cryptography;
using Compze.Internals.Logging;
using Compze.Threading;
using Compze.Threading.Interprocess;

namespace JAStudio.Core.LanguageServices.MeCab;

/// <summary>
/// A release of UniDic, the dictionary JAStudio's tokenizer reads with (<see cref="TokenizerDictionary.UniDic"/>), as Japan's national language<br/>
/// institute (NINJAL) publishes it: a zip of MeCab's dictionary files, which JAStudio downloads from NINJAL the first time a machine needs it.
/// </summary>
/// <remarks>
/// UniDic is too big to come with JAStudio, as IPADIC comes in MeCab.DotNet's package: 1.3 GB unpacked and 0.7 GB zipped, past what NuGet and<br/>
/// GitHub take. So JAStudio downloads it into its folder of the user's local data, which every checkout and every JAStudio of the user shares:<br/>
/// once a machine, in about a minute. See <c>dev_docs/todo/switching-to-unidic.md</c>.
/// </remarks>
/// <remarks>
/// The zip must have the SHA-256 it had when JAStudio took the release in: if NINJAL ever changes or moves the file, the download fails saying so,<br/>
/// rather than JAStudio parsing with a dictionary nobody checked. JAStudios that start at once download it once: the one that takes the lock<br/>
/// between processes beside the folder downloads it, while the others wait for it. It's unpacked into a folder of its own, renamed into place<br/>
/// only once whole, so a download cut short never leaves a folder that JAStudio would read with.
/// </remarks>
public sealed class UniDicRelease
{
   /// <summary>The longest a download of the release may take before JAStudio gives up on it, and on waiting for another JAStudio's: it usually takes about a minute.</summary>
   static readonly TimeSpan LongestADownloadMayTake = TimeSpan.FromMinutes(30);

   readonly Uri _zipAddress;
   readonly string _zipSha256;

   UniDicRelease(string name, Uri zipAddress, string zipSha256)
   {
      Name = name;
      _zipAddress = zipAddress;
      _zipSha256 = zipSha256;
   }

   /// <summary>
   /// UniDic for contemporary spoken Japanese, release 2025.12, which JAStudio's tokenizer reads with. It reads colloquial speech, such as an<br/>
   /// imperative followed by よ, better than the one for written Japanese (unidic-cwj-202512), and JAStudio's sentences are mostly speech: see<br/>
   /// <c>dev_docs/todo/switching-to-unidic.md</c>.
   /// </summary>
   public static UniDicRelease ContemporarySpokenJapanese202512 { get; } =
      new("unidic-csj-202512", new Uri("https://clrd.ninjal.ac.jp/unidic_archive/2512/unidic-csj-202512.zip"), "e02f9d39bef87b2d8e80d6f09993139e6ee8662461fc7a518ba4ede28fdbc0c5");

   /// <summary>The release's name, as NINJAL names its zip and JAStudio the folder it's unpacked into, such as <c>unidic-csj-202512</c>.</summary>
   public string Name { get; }

   /// <summary>
   /// The folder of the release's dictionary files in <paramref name="jaStudiosLocalDataFolder"/>, named <see cref="Name"/>: downloaded from NINJAL<br/>
   /// and unpacked there first, when no JAStudio has done so yet.
   /// </summary>
   public DirectoryInfo DownloadedInto(DirectoryInfo jaStudiosLocalDataFolder)
   {
      var folder = new DirectoryInfo(Path.Combine(jaStudiosLocalDataFolder.FullName, Name));
      if(!folder.Exists) DownloadUnlessAnotherJAStudioDid();
      return folder;

      void DownloadUnlessAnotherJAStudioDid()
      {
         jaStudiosLocalDataFolder.Create();
         using var hold = IProcessLock.New(new FileInfo(folder.FullName + ".lock")).Take($"downloading {Name} from NINJAL", new WaitTimeout(LongestADownloadMayTake));
         folder.Refresh();
         if(!folder.Exists) DownloadAndUnpackInto(folder);
      }
   }

   void DownloadAndUnpackInto(DirectoryInfo folder)
   {
      var zip = new FileInfo(folder.FullName + ".zip");
      var unpacking = new DirectoryInfo(folder.FullName + ".unpacking");
      this.Log().Info($"Downloading {Name}, the dictionary JAStudio's tokenizer reads with, from {_zipAddress}: 0.7 GB, about a minute, once on this machine.");
      var stopwatch = Stopwatch.StartNew();
      try
      {
         DownloadTheZipTo(zip);
         AssertThatItIsTheRelease(zip);
         ZipFile.ExtractToDirectory(zip.FullName, unpacking.FullName, overwriteFiles: true); // over what a JAStudio that stopped while unpacking left
         unpacking.MoveTo(folder.FullName);
      }
      finally
      {
         zip.Delete();
      }

      this.Log().Info($"Downloaded {Name} into {folder.FullName} in {stopwatch.Elapsed.TotalSeconds:F0} seconds.");
   }

   void DownloadTheZipTo(FileInfo zip)
   {
      using var client = new HttpClient();
      client.Timeout = LongestADownloadMayTake;
      using var request = new HttpRequestMessage(HttpMethod.Get, _zipAddress);
      using var response = client.Send(request, HttpCompletionOption.ResponseHeadersRead);
      response.EnsureSuccessStatusCode();
      using var content = response.Content.ReadAsStream();
      using var file = zip.Create();
      content.CopyTo(file);
   }

   void AssertThatItIsTheRelease(FileInfo zip)
   {
      var sha256 = TheSha256Of(zip);
      if(sha256 != _zipSha256)
         throw new InvalidDataException($"The zip NINJAL served at {_zipAddress} isn't the release of UniDic JAStudio reads with: its SHA-256 is {sha256}, where {Name}'s is {_zipSha256}. " +
                                        "NINJAL may have changed or moved the file: see dev_docs/todo/switching-to-unidic.md.");
   }

   static string TheSha256Of(FileInfo file)
   {
      using var stream = file.OpenRead();
      return Convert.ToHexStringLower(SHA256.HashData(stream));
   }
}
