using System;
using System.IO;
using System.Linq;
using Compze.Internals.Contracts.Exceptions;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Reservoir;
using JAStudio.SpecificationSupport;
using Microsoft.Data.Sqlite;
using static Compze.Must.MustActions;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs.Reservoir;

/// <summary>
/// A reservoir file whose analyses are of an older version than the one <see cref="ReservoirFile"/> reads now, as one made before each word kept<br/>
/// whether it's a valid match: its analyses are never read as if they were of the current version, and are forgotten to be made anew.
/// </summary>
public class When_a_reservoir_keeps_analyses_of_an_older_version : IAIGeneratedSpec, IDisposable
{
   readonly DirectoryInfo _folder = SpecificationFolders.Create("reservoir-version");
   readonly ReservoirFile _reservoir;

   public When_a_reservoir_keeps_analyses_of_an_older_version()
   {
      var file = new FileInfo(Path.Combine(_folder.FullName, "reservoir.sqlite"));
      ReservoirFile.OpenOrCreate(file).Dispose();
      MarkItsAnalysesAsOfTheFirstVersion(file);
      _reservoir = ReservoirFile.OpenOrCreate(file);
   }

   [XF] public void it_is_known_to_keep_them() => _reservoir.KeepsAnalysesOfAnOlderVersion.Must().BeTrue();

   [XF] public void reading_its_analyses_fails() => Invoking(() => _reservoir.AnalyzedSentences().ToList()).Must().Throw<StateAssertionFailedException>();

   [XF] public void once_they_are_forgotten_it_keeps_none_of_an_older_version()
   {
      _reservoir.ForgetTheAnalysesOfAnOlderVersion();
      _reservoir.KeepsAnalysesOfAnOlderVersion.Must().BeFalse();
   }

   public void Dispose()
   {
      _reservoir.Dispose();
      SqliteConnection.ClearAllPools();
      _folder.Delete(recursive: true);
   }

   /// <summary>
   /// Marks the analyses the reservoir file <paramref name="file"/> keeps as of the first version, 0, as a reservoir's were before each word kept<br/>
   /// whether it's a valid match: the version is the file's <c>user_version</c>.
   /// </summary>
   static void MarkItsAnalysesAsOfTheFirstVersion(FileInfo file)
   {
      using var connection = new SqliteConnection($"Data Source={file.FullName};Pooling=False");
      connection.Open();
      using var command = connection.CreateCommand();
      command.CommandText = "pragma user_version = 0";
      command.ExecuteNonQuery();
   }

   public class a_reservoir_made_now : IAIGeneratedSpec, IDisposable
   {
      readonly DirectoryInfo _folder = SpecificationFolders.Create("reservoir-version");
      readonly ReservoirFile _reservoir;

      public a_reservoir_made_now() => _reservoir = ReservoirFile.OpenOrCreate(new FileInfo(Path.Combine(_folder.FullName, "reservoir.sqlite")));

      [XF] public void keeps_none_of_an_older_version() => _reservoir.KeepsAnalysesOfAnOlderVersion.Must().BeFalse();

      public void Dispose()
      {
         _reservoir.Dispose();
         SqliteConnection.ClearAllPools();
         _folder.Delete(recursive: true);
      }
   }
}
