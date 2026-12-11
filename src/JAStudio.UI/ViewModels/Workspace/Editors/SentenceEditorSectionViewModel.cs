using System;
using System.Collections.Generic;
using Compze.Abstractions;
using JAStudio.Core;
using JAStudio.Core.Note;
using JAStudio.Core.Note.EditableFields;
using JAStudio.Core.Note.Sentences;
using JAStudio.Core.Storage.Media;
using JAStudio.Core.TaskRunners;
using JAStudio.UI.Controls.NoteFields;
using JAStudio.UI.ViewModels.Workspace.Editors.Parsing;
using JAStudio.UI.ViewModels.Workspace.NotePages;
using JAStudio.UI.ViewModels.Workspace.Tagging;
using JAStudio.UI.Views.TextToSpeech;
using JAStudio.UI.Views.Workspace.Editors;

namespace JAStudio.UI.ViewModels.Workspace.Editors;

/// <summary>
/// What the workspace's editor section shows for a sentence (<see cref="SentenceEditorSection"/>): its text fields, edited live, and how it parsed<br/>
/// (<see cref="Parsing"/>). Every keystroke is written to the note at once, and the sentence's generated data is updated with it: a change to its<br/>
/// question reparses the sentence, which is quick enough to do on every keystroke.
/// </summary>
/// <remarks>
/// Every field reads and writes through <see cref="CurrentSentence"/>, the sentence as the collection holds it now. See <see cref="INoteEditorSectionViewModel"/>.
/// </remarks>
class SentenceEditorSectionViewModel : INoteEditorSectionViewModel
{
   readonly TemporaryServiceLocator _services;
   readonly IUnhandledExceptionHandler _unhandledExceptionHandler;
   readonly EntityId _sentenceId;

   /// <param name="services">The application's services.</param>
   /// <param name="sentenceId">The sentence to edit.</param>
   /// <param name="tab">The workspace tab showing the sentence, which shows the notes the parsing view's menus open.</param>
   public SentenceEditorSectionViewModel(TemporaryServiceLocator services, EntityId sentenceId, INotePageHost tab)
   {
      _services = services;
      _unhandledExceptionHandler = services.Resolve<IUnhandledExceptionHandler>();
      _sentenceId = sentenceId;

      CorpusFields =
      [
         Field(SentenceEditableFields.Question),
         Field(SentenceEditableFields.Answer),
         Field(SentenceEditableFields.Comments),
         Field(SentenceEditableFields.Reading)
      ];
      SourceFields =
      [
         Field(SentenceEditableFields.SourceQuestion),
         Field(SentenceEditableFields.SourceAnswer),
         Field(SentenceEditableFields.SourceComments),
         Field(SentenceEditableFields.SourceExternalId)
      ];
      var media = services.Resolve<MediaFileIndex>();
      CorpusMedia =
      [
         new AudioListEditorViewModel("Audio", EditedNotePart.Of(CurrentSentence, it => it.Audio), media, WorkspaceAudioPlayer.Instance, () => TextToSpeechDialog.OpenFor(CurrentSentence(), _services)),
         new ImageListEditorViewModel("Screenshots", EditedNotePart.Of(CurrentSentence, it => it.Screenshots), media)
      ];
      SourceMedia =
      [
         new AudioListEditorViewModel("Audio", EditedNotePart.Of(CurrentSentence, it => it.SourceData.Audio), media, WorkspaceAudioPlayer.Instance),
         new ImageListEditorViewModel("Screenshots", EditedNotePart.Of(CurrentSentence, it => it.SourceData.Screenshots), media)
      ];
      OtherFields =
      [
         Field(SentenceEditableFields.SourceName)
      ];
      ParsingCase = new SentenceParsingCaseEditorViewModel([Field(SentenceEditableFields.ParsingCaseName), Field(SentenceEditableFields.ParsingCaseWhy)], CurrentSentence);
      Tags = new NoteTagsEditorViewModel(services, CurrentSentence);
      Parsing = new SentenceParsingViewModel(services, CurrentSentence, tab);
   }

   /// <summary>
   /// The corpus's own question and answer, which take the place of the source's, its comments, shown beside the source's, and the reading.
   /// </summary>
   public IReadOnlyList<TextFieldEditorViewModel> CorpusFields { get; }

   /// <summary>The corpus's own audio and screenshots of the sentence, added since its source. The audio has a button for generating new TTS audio.</summary>
   public IReadOnlyList<MediaListEditorViewModel> CorpusMedia { get; }

   /// <summary>What the sentence's source gave it (<see cref="SentenceNote.SourceData"/>): its question, answer and comments, and the id it has there.</summary>
   public IReadOnlyList<TextFieldEditorViewModel> SourceFields { get; }

   /// <summary>The audio and screenshots the sentence's source gave it (<see cref="SentenceNote.SourceData"/>).</summary>
   public IReadOnlyList<MediaListEditorViewModel> SourceMedia { get; }

   /// <summary>The name of the work or deck the sentence came from (<see cref="SentenceNote.SourceName"/>).</summary>
   public IReadOnlyList<TextFieldEditorViewModel> OtherFields { get; }

   /// <summary>The name and the why of the sentence's parsing case, shown while it is one.</summary>
   public SentenceParsingCaseEditorViewModel ParsingCase { get; }

   public NoteTagsEditorViewModel Tags { get; }

   /// <summary>How the sentence parsed: the matches shown, and under each what it covers, its Parsing tab.</summary>
   public SentenceParsingViewModel Parsing { get; }

   /// <summary>Shows everything as the sentence has it now, and as it parses under the settings as they are now.</summary>
   public void Refresh()
   {
      Parsing.Refresh();
      foreach(var field in AllFields()) field.Refresh();
      ParsingCase.Refresh();
      foreach(var list in (IEnumerable<MediaListEditorViewModel>)[..CorpusMedia, ..SourceMedia]) list.Refresh();
      Tags.Refresh();
   }

   IEnumerable<TextFieldEditorViewModel> AllFields() => [..CorpusFields, ..SourceFields, ..OtherFields];

   TextFieldEditorViewModel Field(EditableTextField<SentenceNote> field) =>
      new(_unhandledExceptionHandler, field.Label, field.Format, () => field.Read(CurrentSentence()), WritingToTheCurrentSentence(field.Write));

   /// <summary>Writes a field's text with <paramref name="write"/> to the sentence as the collection holds it now, and updates the sentence's generated data.</summary>
   Action<string> WritingToTheCurrentSentence(Action<SentenceNote, string> write) =>
      text => CurrentSentence().Edit(it =>
      {
         write(it, text);
         it.UpdateGeneratedData();
      });

   /// <summary>The sentence being edited, as the collection holds it now.</summary>
   SentenceNote CurrentSentence() => _services.CoreApp.Collection.Sentences.WithIdOrNone(_sentenceId)
                                  ?? throw new InvalidOperationException($"The sentence being edited, {_sentenceId}, is no longer in the collection.");
}
