using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Compze.Abstractions;
using Compze.DependencyInjection.Abstractions;
using Compze.Must;
using Compze.xUnitBDD;
using JAStudio.Core.Specifications.Fixtures;

// ReSharper disable InconsistentNaming

namespace JAStudio.Web.Specifications.NoteLinks;

public class When_a_card_page_asks_the_CardServer_to_open_a_note : IAsyncDisposable
{
   readonly CollectionFactory.AppScope _appScope = CollectionFactory.InjectCollectionWithSelectData(DataNeeded.Vocabulary);
   readonly NoteLinkOpenerThatRecordsRequests _noteLinkOpener = new();
   readonly HttpClient _http = new();
   readonly CardServer _server;
   readonly EntityId _noteId;

   public When_a_card_page_asks_the_CardServer_to_open_a_note()
   {
      _server = new CardServer(_appScope.CoreApp.Services.Resolve<IRootResolver>(), _noteLinkOpener, new WorkspaceTogglesThatRecordRequests());
      _server.StartOnAPortTheSystemPicks();
      _noteId = _appScope.CoreApp.Collection.Vocab.WithQuestion("入れる")[0].Id;
   }

   void RequestAsACardPage(string path)
   {
      using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(_server.BaseUrl, path));
      using var response = _http.Send(request);
      response.EnsureSuccessStatusCode();
   }

   public async ValueTask DisposeAsync()
   {
      _http.Dispose();
      await _server.StopAsync();
      _appScope.Dispose();
   }

   public class in_the_workspace : When_a_card_page_asks_the_CardServer_to_open_a_note
   {
      public in_the_workspace() => RequestAsACardPage($"/api/open-in-workspace/{_noteId}");

      [XF] public void the_note_link_opener_opens_that_note_in_the_workspace() => _noteLinkOpener.NotesOpenedInWorkspace.Must().SequenceEqual(new List<EntityId> { _noteId });
      [XF] public void the_note_link_opener_opens_nothing_in_the_Anki_previewer() => _noteLinkOpener.NotesOpenedInAnkiPreviewer.Must().BeEmpty();
   }

   public class in_the_Anki_previewer : When_a_card_page_asks_the_CardServer_to_open_a_note
   {
      public in_the_Anki_previewer() => RequestAsACardPage($"/api/open-in-previewer/{_noteId}");

      [XF] public void the_note_link_opener_opens_that_note_in_the_Anki_previewer() => _noteLinkOpener.NotesOpenedInAnkiPreviewer.Must().SequenceEqual(new List<EntityId> { _noteId });
      [XF] public void the_note_link_opener_opens_nothing_in_the_workspace() => _noteLinkOpener.NotesOpenedInWorkspace.Must().BeEmpty();
   }
}
