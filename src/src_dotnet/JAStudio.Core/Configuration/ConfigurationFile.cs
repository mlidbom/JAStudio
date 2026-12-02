using System.Collections.Generic;
using System.IO;
using Compze.Threading;
using Newtonsoft.Json;

namespace JAStudio.Core.Configuration;

/// <summary>
/// Where JAStudio keeps its configuration: <c>configuration.json</c> in the user files folder (<see cref="IEnvironmentPaths.UserFilesDir"/>), each value<br/>
/// under its <see cref="ConfigurationValue{T}.Name"/>, written whenever a value changes. Each source checkout has its own.
/// </summary>
public class ConfigurationFile : IConfigDictSource
{
   readonly IMonitor _monitor = IMonitor.New();
   readonly string _filePath;

   public ConfigurationFile(IEnvironmentPaths paths) => _filePath = Path.Combine(paths.UserFilesDir, "configuration.json");

   /// <summary>The configuration saved, or none where nothing is saved yet, such as in a new checkout: each value then has its default.</summary>
   public Dictionary<string, object> Load() => _monitor.Locked(() => File.Exists(_filePath) ? ValuesIn(File.ReadAllText(_filePath)) : []);

   public void Persist(IReadOnlyDictionary<string, object> configuration) =>
      _monitor.Locked(() => File.WriteAllText(_filePath, JsonConvert.SerializeObject(configuration, Formatting.Indented)));

   /// <summary>The values in <paramref name="json"/>, as Newtonsoft reads them into objects: whole numbers as <see cref="long"/>, the others as <see cref="double"/>.</summary>
   static Dictionary<string, object> ValuesIn(string json) =>
      JsonConvert.DeserializeObject<Dictionary<string, object>>(json) ?? throw new InvalidDataException("The configuration file holds no configuration.");
}
