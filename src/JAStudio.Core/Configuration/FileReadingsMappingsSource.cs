using System.Collections.Generic;
using System.IO;

namespace JAStudio.Core.Configuration;

/// <summary>
/// The readings mappings, kept in the corpus checkout (<see cref="IEnvironmentPaths.CorpusCheckoutDir"/>) as <c>readings-mappings.txt</c>: they are corpus<br/>
/// data, versioned with the notes whose readings they shape.
/// </summary>
/// <remarks>
/// A missing file is a broken corpus, and JAStudio fails as it starts. So it did while the file was among the user files, as part of the install<br/>
/// (Magnus, 2026-11-15: "Mappings are part of the install. If they are missing the install is broken."), and they became corpus data on 2026-12-03<br/>
/// (Magnus: "This is corpus data yes. Absolutely").
/// </remarks>
public class FileReadingsMappingsSource : IReadingsMappingsSource
{
   readonly string _filePath;

   public FileReadingsMappingsSource(IEnvironmentPaths paths) =>
      _filePath = Path.Combine(paths.CorpusCheckoutDir, "readings-mappings.txt");

   public Dictionary<string, string> GetMappings() => ReadingsMappingsParser.Parse(ReadRawMappings());
   public string ReadRawMappings() => File.ReadAllText(_filePath);

   public void SaveMappings(string mappings)
   {
      File.WriteAllText(_filePath, mappings);
   }
}
