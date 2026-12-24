using System.Collections.Generic;
using System.IO;
using System.Linq;
using Compze.Internals.Contracts;
using JAStudio.Anki.AnkisFunctions;
using JAStudio.Core.Storage.Media;
using JAStudio.Core.Studying;

namespace JAStudio.Anki;

/// <summary>
/// Anki's media folder, of the collection Anki has open, as the media of the spaced repetition system (<see cref="ISRSMedia"/>): where Anki plays a<br/>
/// study-note's audio from, and what its media sync takes to the student's other devices. JAStudio adds files to it by calling Anki<br/>
/// (<see cref="IAnkisMedia"/>).
/// </summary>
/// <remarks>
/// Whether Anki has a file it looks for in the folder itself, which Anki names: Anki runs on the same computer, as the paths of the files JAStudio<br/>
/// gives it require too.
/// </remarks>
public sealed class AnkisMediaFolder(IAnkisMedia ankisMedia) : ISRSMedia
{
   readonly IAnkisMedia _ankisMedia = ankisMedia;

   public void AddTheFilesItLacks(IReadOnlyCollection<AudioAttachment> files)
   {
      if(files.Count == 0) return;

      var folder = _ankisMedia.Folder;
      foreach(var file in files.Where(it => !File.Exists(Path.Combine(folder, TheNameOf(it)))))
         Add(file);
   }

   void Add(AudioAttachment file)
   {
      var nameInAnki = _ankisMedia.AddFile(file.FilePath);
      Contract.State.Assert(nameInAnki == TheNameOf(file),
                            () => $"Anki stored {TheNameOf(file)} as {nameInAnki}, so a study-note referencing it would reference a file Anki doesn't have.");
   }

   /// <summary>The name of <paramref name="file"/>, which Anki keeps its copy under, and a study-note references it by.</summary>
   static string TheNameOf(AudioAttachment file) => Path.GetFileName(file.FilePath);
}
