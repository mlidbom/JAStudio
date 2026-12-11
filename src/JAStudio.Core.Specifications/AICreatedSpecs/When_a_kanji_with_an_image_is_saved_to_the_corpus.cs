using System.Linq;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Note;
using JAStudio.Core.Note.Media;
using JAStudio.Core.Storage;

// ReSharper disable InconsistentNaming

namespace JAStudio.Core.Specifications.AICreatedSpecs;

/// <summary>A kanji given an image with an alt text, written as the corpus's JSON and read back, as JAStudio saves and loads the corpus.</summary>
public class When_a_kanji_with_an_image_is_saved_to_the_corpus : SpecificationStartingWithAnEmptyCollection, IAIGeneratedSpec
{
   static readonly ImageReference Image = new("Ishikari-River.jpg") { AltText = "The Ishikari River, \"Japan's third longest\"" };
   readonly INoteReference<KanjiNote> _readBackReference;
   /// <remarks>review-naming: KanjiReadBack was _readBack (Claude, 2026-12-09): ReadBack alone reads as a verb. It is the kanji as read back from the corpus.</remarks>
   KanjiNote KanjiReadBack => _readBackReference.Current;

   public When_a_kanji_with_an_image_is_saved_to_the_corpus()
   {
      var kanji = CreateKanji("川", "river", "セン", "かわ");
      kanji.Edit(it => it.Images.Add(Image));
      var serializer = GetService<NoteSerializer>();
      _readBackReference = serializer.DeserializeKanji(serializer.Serialize(kanji)).Reference();
   }

   [XF] public void it_is_read_back_with_its_image_and_the_images_alt_text() => KanjiReadBack.Images.All.Must().SequenceEqual([Image]);

   [XF] public void the_image_counts_as_a_media_file_the_kanji_uses_so_deleting_another_note_never_deletes_it() =>
      KanjiReadBack.MediaReferences.Select(it => it.FileName).Must().SequenceEqual(["Ishikari-River.jpg"]);
}
