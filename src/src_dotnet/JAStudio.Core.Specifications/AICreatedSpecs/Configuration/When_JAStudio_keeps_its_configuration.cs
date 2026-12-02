using System.Collections.Generic;
using System.IO;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Configuration;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs.Configuration;

/// <summary>
/// JAStudio keeps its configuration in a file of its own among its user files (<see cref="ConfigurationFile"/>): each value has its default until it's<br/>
/// changed.
/// </summary>
public class When_JAStudio_keeps_its_configuration : SpecificationStartingWithAnEmptyCollection, IAIGeneratedSpec
{
   protected JapaneseConfig Configuration => GetService<JapaneseConfig>();

   protected Dictionary<string, object> TheConfigurationSaved() => GetService<IConfigDictSource>().Load();

   protected void SavedEarlier(string configurationJson) =>
      File.WriteAllText(Path.Combine(GetService<IEnvironmentPaths>().UserFilesDir, "configuration.json"), configurationJson);

   public class with_no_configuration_saved : When_JAStudio_keeps_its_configuration
   {
      [XF] public void every_value_is_its_default() => Configuration.ReanalysisThreads.Value.Must().Be(4L);
   }

   public class with_a_configuration_saved_earlier : When_JAStudio_keeps_its_configuration
   {
      public with_a_configuration_saved_earlier() =>
         SavedEarlier("""{"reanalysis_threads": 16, "autoadvance_vocab_hiragana_seconds": 0.7, "hide_all_compounds": true}""");

      [XF] public void it_has_the_whole_numbers_saved() => Configuration.ReanalysisThreads.Value.Must().Be(16L);
      [XF] public void it_has_the_other_numbers_saved() => Configuration.AutoadvanceVocabHiraganaSeconds.Value.Must().Be(0.7);
      [XF] public void it_has_the_booleans_saved() => Configuration.HideAllCompounds.Value.Must().BeTrue();
   }

   public class after_values_are_changed : When_JAStudio_keeps_its_configuration
   {
      public after_values_are_changed()
      {
         Configuration.ReanalysisThreads.Value = 8;
         Configuration.AutoadvanceVocabKanjiSeconds.Value = 2.5;
         Configuration.HideAllCompounds.Value = true;
      }

      [XF] public void the_whole_numbers_are_saved_as_whole_numbers() => TheConfigurationSaved()["reanalysis_threads"].Must().Be(8L);
      [XF] public void the_other_numbers_are_saved_as_such() => TheConfigurationSaved()["autoadvance_vocab_kanji_seconds"].Must().Be(2.5);
      [XF] public void the_booleans_are_saved() => TheConfigurationSaved()["hide_all_compounds"].Must().Be(true);
   }
}
