# Text-to-speech — Design

> **Status: in use (2026-11-08).** Increments 1 and 2 are built, and Magnus uses them in Anki. The facts about the
> tts-providers are verified against the real services. Increment 3, the batch TTS dialog, is built (2026-11-15), not yet
> tried in Anki. What's left is under [To do](#to-do) and increment 4.

## Why

Until JAStudio's own TTS, the TTS audio came from HyperTTS, an Anki add-on, through HyperTTS Pro, a vocab.ai
subscription that proxies the TTS services. HyperTTS wrote the audio into the Anki note, a save in Anki brought the
audio field into the corpus (`corpus-data-model.md`, "Anki's role and its consequences"), and the file only played in
JAStudio after a media import (`media-storage-and-import.md`).

JAStudio calling the TTS services itself:
- **gives the very best voices,** the ones that pronounce Japanese most correctly and naturally, including newer
  ones than those tried through HyperTTS, such as Azure's HD voices and Google's Chirp 3 HD voices. Paying for them
  is fine (Magnus, 2026-11-07);
- **puts the audio straight into the media layer,** with no media import before it plays;
- **removes a reason for Anki,** whose role is shrinking to reviewing and importing.

**Cost.** It's almost certainly cheaper than HyperTTS Pro, whose entry plan is $5 a month for 250,000 characters.
Azure's free tier includes 0.5 million neural characters a month. Paid neural voices cost about $15 per million
characters, and HD voices about $22, by third-party sources. Google's Neural2 costs about $16 per million, and
Chirp 3 HD about $30. A vocab question is a few characters, and a sentence a few dozen, so even several tries for
each of a few hundred notes a month comes to cents.

## What HyperTTS does today

Read from its configuration in the `Magnus` profile on 2026-11-07:
- **It runs through HyperTTS Pro,** so there are no Azure or Google accounts of Magnus's own.
- **The enabled automatic rules:** Vocab-Azure-Daichi, which writes `Audio_TTS`; Sentence-Azure-Daichi, which writes
  `Audio Sentence`; and the kanji primary readings, which are going.
- **The text spoken** is the `Q` field, with HTML removed and `〜` and `|` deleted.
- **The manual presets** also use the Azure neural voices Nanami, Mayu, Aoi, Shiori, Keita and Naoki, Google's
  Neural2 voices, and Forvo. Forvo is recordings by native speakers, not TTS, and it writes `Audio_g`.

## Decisions (Magnus, 2026-11-07)

- **Only the very best voices,** meaning those that pronounce Japanese most correctly and naturally most of the
  time, not the best audio encoding. The file format only needs to be good enough. Paying for them is fine.
- **The audio is kept in the format the tts-provider sends.** By ear (Magnus): Google's Neural2 voices sound fine,
  and sound best overall too; Chirp 3 HD's 32 kbit/s is borderline; Azure's is excellent.
- **Microsoft and Google from the start, built for more providers.** Google often gets right what Microsoft doesn't.
- **Forvo is left out of the first iteration.** It's rarely helpful.
- **Generation is manual:** Magnus listens to the results and picks. Nothing is generated when a note is created.
  For many notes at once, the batch TTS dialog uses each speech as it arrives, and Magnus listens afterwards, fixing the
  ones that sound wrong (Magnus, 2026-11-15; see increment 3).
- **The keys live in a settings file in the user's profile,** outside both repositories:
  `%APPDATA%\JAStudio\text-to-speech.json`.
- **JAStudio isn't Windows-only,** so the dialog's audio playback mustn't make it so. *(Done: SoundFlow, below.)*
- **Your voices, in priority order:** the TTS dialog offers only the voices chosen, in an order Magnus sets. The first is
  the default. One list serves vocab and sentences.
- **Listening without generating again:** every attempt stays in the dialog to replay, and generating again adds a new
  one. The dialog tells whether a new attempt actually differs from the one before it, and from the note's current
  audio.
- **Nothing changes until one attempt is used.**
- **The text to speak can be edited** in the dialog, such as to write a word in kana to force its reading. Only what's
  spoken changes, not the note.
- **The default voice speaks as soon as the dialog opens.**

## Terms

- **tts-provider** — a TTS service JAStudio calls itself: Azure Speech or Google Cloud Text-to-Speech
  (`ITextToSpeechProvider`).
- **voice** — one of a tts-provider's voices, such as Azure's `ja-JP-DaichiNeural` (`TextToSpeechVoice`).
- **synthesized speech** — the audio a voice generated for a text, not yet used (`SynthesizedSpeech`).
- **using** a synthesized speech — storing it in the media layer and making it the note's TTS audio, replacing the TTS audio it
  had. *Called keeping until 2026-11-10 (Magnus: the verb said nothing about what happens to the note).*
- **chosen voice** — a voice chosen to be offered in the TTS dialog (`ChosenVoice`). The chosen voices are in priority
  order, and the first is the default.
- **attempt** — one speech in the TTS dialog, numbered in the order generated (`SpeechAttemptViewModel`).
- **normalizing** a speech — bringing it to ReplayGain's reference loudness, as `mp3gain /r /c` does, without
  re-encoding it (`SynthesizedSpeech.NormalizedToTheReplayGainReference`). See [Normalizing](#normalizing).
- **text-to-speech for a note** — the TTS dialog's content: the text to speak, the note's TTS audio now, the voice buttons,
  the attempts and Use (`TextToSpeechForANoteViewModel`, `TextToSpeechForANoteView`). The TTS dialog shows it, and so does
  the batch TTS dialog, for its selected note.
- **batch TTS dialog** — TTS audio for many notes at once, such as the selected search results (`BatchTextToSpeechDialog`).
- **the batch's voice** — the one voice the batch TTS dialog tries on a note and runs the batch with.
- **running the batch** — giving every note left for it TTS audio from the batch's voice, each speech used as it arrives.
- **discarding** a note's TTS audio — removing it from the corpus's own audio of the note, so that it has none, as when every
  voice says a text wrong, and deleting its file from the media layer unless another note uses it
  (`JPCollection.DiscardTheTextToSpeechAudioOf`, Magnus, 2026-11-15). Anki's copy is left to Anki's "Check Media", as a
  deleted note's files are.

## The tts-providers

Both are called over HTTPS with `HttpClient`, with no SDK. Each lists its Japanese voices and speaks a text with
one of them, as MP3. A refused request throws a `TextToSpeechRequestFailedException` that names the tts-provider
and the HTTP status. The code is in `JAStudio.TextToSpeech`. Its specs run against a fake of each web service
(`FakeTextToSpeechService`), which records what was sent.

There are no types mirroring the services' JSON: a request body is SSML or an anonymous object shaped like the
JSON, and a response is read through `JsonElement`, naming only the fields used. Types used only by the serializer
would be reported as never used.

### Azure Speech

- **Speaking:** `POST https://{region}.tts.speech.microsoft.com/cognitiveservices/v1`, with the resource key in
  `Ocp-Apim-Subscription-Key`, SSML as the body (`application/ssml+xml`), and
  `X-Microsoft-OutputFormat: audio-24khz-96kbitrate-mono-mp3`, MP3 at 96 kbit/s and 24 kHz. The body of a successful
  response is the audio.
- **The voices:** `GET https://{region}.tts.speech.microsoft.com/cognitiveservices/voices/list`. Each voice's
  `ShortName` is what the SSML names, and only the `ja-JP` locale is kept.
- **The best voices:**
  - the standard neural voices, such as `ja-JP-DaichiNeural`;
  - the DragonHD voices `ja-JP-Masaru:DragonHDLatestNeural` and `ja-JP-Nanami:DragonHDLatestNeural`, listed as
    generally available;
  - Dragon HD Omni, an HD version of nearly every released voice, named like `de-DE-Conrad:DragonHDOmniLatestNeural`.
- **Verified against the real service (2026-11-07):**
  - the key in `Ocp-Apim-Subscription-Key` works, on the free tier (F0), for the HD voices too;
  - **Azure lists 9 Japanese voices:** the two DragonHD voices, and the standard Nanami, Keita, Aoi, Daichi, Mayu,
    Naoki and Shiori;
  - **the Dragon HD Omni versions aren't listed, but each of the 7 works,** such as
    `ja-JP-Daichi:DragonHDOmniLatestNeural`. So `AzureSpeechProvider` adds one for each standard voice it lists,
    16 Japanese voices in all;
  - a made-up voice name is refused with 400 Bad Request, so the Omni voices aren't a fallback to some default;
  - **the format is MP3 at 96 kbit/s and 24 kHz, mono,** not Azure's best, 192 kbit/s at 48 kHz. By ear the two are all
    but indistinguishable, and the smaller one is half the size (Magnus, 2026-11-07). Nearly all the TTS audio HyperTTS
    made is in it too: 94% of a sample of 400 of its 32,043 files, which average 34.5 KB;
  - the standard neural voices seem to say a text the same way every time, so comparing formats with them is fair.
    The HD voices don't.
- **HD voices support fewer SSML elements.** DragonHD supports `<phoneme>` and `<sub>`, but no `<prosody>`.
  Dragon HD Omni has no `<phoneme>` either. That matters for pronunciation fixes later.
- **The region:** HD voices are only in some regions. In Europe those are France Central, Sweden Central and West
  Europe, so the recommendation is **Sweden Central** (`swedencentral`). The key only works with its own region.

### Google Cloud Text-to-Speech

- **Speaking:** `POST https://texttospeech.googleapis.com/v1/text:synthesize` with a JSON body naming the text, the
  voice and `"audioEncoding": "MP3"`. The response holds the audio as base64 in `audioContent`.
- **The voices:** `GET https://texttospeech.googleapis.com/v1/voices?languageCode=ja-JP`. The names look like
  `ja-JP-Neural2-B`, `ja-JP-Wavenet-A` and `ja-JP-Chirp3-HD-<name>`. Chirp 3 HD supports `ja-JP`.
- **The key** goes in the `X-Goog-Api-Key` header.
- **The text is sent as plain text,** not SSML, which Chirp 3 HD voices may not support.
- **Verified against the real service (2026-11-07):**
  - an API key restricted to the Text-to-Speech API works;
  - **Google lists 41 Japanese voices:** 30 Chirp 3 HD voices, named after stars and moons, such as
    `ja-JP-Chirp3-HD-Kore`, 3 Neural2 (B, C and D), 4 WaveNet and 4 Standard;
  - **its MP3 is encoded at a much lower bit rate than Azure's:** 32 kbit/s for Chirp 3 HD and 64 kbit/s for
    Neural2, both at 24 kHz, against Azure's 96 kbit/s. Google offers no better MP3. Its other formats are
    uncompressed WAV (`LINEAR16`, 24 kHz, about ten times the size) and OGG Opus, about as small as its MP3. Its MP3
    is good enough (Magnus, 2026-11-07), so that's what's kept.
  - **Chirp 3 HD doesn't say the same text the same way twice.** Three requests for `明日は学校に行きます。` with
    `ja-JP-Chirp3-HD-Kore` read 明日 once as あした and twice as あす, and sounded different beyond the format. It's
    a generative model, as Azure's HD voices are: Azure's documentation says they "introduce slight variations in
    each output". So asking again can fix a wrong reading, and listening before using one matters all the more.

## The settings file

`%APPDATA%\JAStudio\text-to-speech.json` (`TextToSpeechSettings`):

```json
{
  "azure": { "key": "…", "region": "swedencentral" },
  "google": { "apiKey": "…" },
  "chosenVoices": [ { "provider": "Azure", "name": "ja-JP-Daichi:DragonHDOmniLatestNeural", "gender": "Male" } ]
}
```

A tts-provider without settings isn't offered. With no file, none is. The settings types don't print their keys,
so logging one leaks nothing. The chosen voices are written by the dialog for choosing them, which keeps the keys.

The environment says where the file is (`IEnvironmentPaths.TextToSpeechSettingsFile`): in the user's profile, as above, in
the standalone JAStudio. The headless JAStudio has it in its own user files, and the specifications in their own temporary
folder, where there is none, so neither ever reads or writes Magnus's keys.

**The TTS dialogs get the rest from the services** (since 2026-12-11): the tts-providers for the settings' keys
(`ITextToSpeechProviderFactory`), and a player of their own on the environment's audio output (`IAudioOutput`), which
they dispose as they close. The standalone JAStudio calls the real services (`TextToSpeechProviderFactory`) and plays on
the computer's default output (`SoundFlowAudioOutput`). The headless JAStudio plays nothing (`NoAudioOutput`), and its
settings have no keys, so the voices dialog the MCP server's `render_window` renders offers no tts-provider, and makes no
sound. The
specifications play nothing, and speak with a fake tts-provider that calls no service (`FakeTextToSpeechProvider`), so a
window specification opens the TTS dialogs with voices chosen, and renders them with attempts and voices listed.

## The accounts

- **Azure** (created 2026-11-07, paid by Lidbom Solutions AB, Magnus's company): the Speech resource
  `jastudio-speech-ov1yu0`, in the resource group `jastudio-tts`, in Sweden Central, in the subscription "Lidbom
  Solutions AB". Its key 1 is in the settings file.
  - **On the standard tier (S0), pay-as-you-go, since 2026-11-15.** The free tier (F0) allowed only 20 requests a
    minute, too slow for TTS on many notes at once; S0 allows 30 a second
    ([quotas](https://learn.microsoft.com/azure/ai-services/speech-service/speech-services-quotas-and-limits)). It has
    no monthly fee: Azure's price list for Sweden Central gives $15 per million characters for the neural voices and
    $22 for Neural HD, and a kanji counts as two characters. Whether S0 keeps F0's 0.5 million free characters a month,
    Microsoft's sources disagree. Magnus (2026-11-15): cents or a few dollars a month are negligible. The key and the
    region stayed the same: checked with a request after the change.
  - **A budget of 100 SEK a month** on the resource group (`jastudio-tts-monthly`, the subscription bills in SEK) emails
    the subscription's owner when the actual cost reaches it. It's there for a bug that keeps generating: at S0's rate,
    that could cost around $80 an hour.
  - **To replace the key,** regenerate it in the portal's "Keys and Endpoint", or with
    `az cognitiveservices account keys regenerate`, and put the new one in the settings file.
- **Google** (created 2026-11-07): the project `jastudio-tts-rdxtcd` ("JAStudio-TTS"), in the organization
  `lidbomsolutions.com` of the Workspace account magnus@lidbomsolutions.com. Its billing account, "My Billing
  Account", uses the company's payment details.
  - **It started as a free trial:** $300 of credit for 90 days. When the trial ends, Google stops the services until
    the full account is activated, from a banner in the console.
  - **The API key** "JAStudio-text-to-speech" is restricted to the Text-to-Speech API, and is in the settings file.
    To replace it: create a new one with `gcloud services api-keys create`, put it in the settings file, and delete
    the old one.
  - The organization's other project, "My First Project" (`triple-router-514011-j7`), was made by the console on the
    first visit, held nothing, and was deleted on 2026-11-08. Until 2026-12-08 `gcloud projects undelete` restores it.
  - The billing account has a budget alert, set up by Magnus on 2026-11-08.

## Increments

1. **The tts-providers and their settings** (`JAStudio.TextToSpeech`): listing the Japanese voices and speaking a
   text, for Azure and Google, with specs against a fake HTTP handler. Then a first try against the real services,
   with Magnus's go-ahead, since it spends characters on his accounts. *(Built 2026-11-07, and verified against
   both real services.)*
2. **The dialog for one note, end to end.** *(Built 2026-11-07.)*
   - **Opening it** (`TextToSpeechDialog`, showing a `TextToSpeechForANoteViewModel` in a `TextToSpeechForANoteView` since
     2026-11-15, when the batch TTS dialog came to show it too): with the "TTS..." button beside the note's
     own audio, in the Corpus section of the workspace's editor section (`AudioListEditorViewModel`; until
     2026-11-10 a text field holding the TTS audio's markup). Or with "Text-to-speech audio..." in a vocab's or a sentence's note
     actions, in its right-click menu, which is also there while reviewing in Anki, where the editor section isn't.
     It opens where it was last (`WindowPlaceExtensions`), and the default voice speaks at once.
   - **The dialog:**
     - the text to speak, editable;
     - the note's current audio, its TTS audio as it was when the dialog opened (`CurrentAudioViewModel`);
     - a button per chosen voice, "Every voice", and "Voices..." for choosing them;
     - the attempts, each with ▶, its length, and how it compares with the attempt before it with the same voice and
       text, such as "same as #1" or "differs from #2: 0.25 s longer", and with the current audio, such as
       "differs from current: 0.40 s shorter". Selecting one plays it, and ▶ plays it again.
   - **Keys,** while the keyboard isn't in the text: 1 to 9 play attempts 1 to 9, even the one already selected, 0
     plays the current audio, and Enter uses the selected attempt. The ▶ buttons don't take the keyboard, so that
     Enter uses the attempt rather than pressing ▶ again.
   - **Comparing:** on the decoded audio, not on the files, since Azure's standard voices send slightly different bytes
     for the same speech every time (`DecodedAudio`). Two attempts sound the same when they're about as long, and their
     sample-by-sample difference is below 0.2 of the audio's strength. Measured: Azure's standard voice differed from
     itself by 0.025, an HD voice by 1.5, and two voices by 1.2. A new attempt is compared with the one before it with
     the same voice and text, and with the current audio, whatever its voice. HyperTTS's MP3s are 24 kHz mono, as
     JAStudio's are (checked 2026-11-07), so a HyperTTS file can sound the same as a new attempt.
   - **A current audio JAStudio doesn't play:** SoundFlow decodes MP3, WAV and FLAC, but Ogg Vorbis only with a codec
     package of its own, and four imported sentences have `.ogg` audio (2026-11-07). The dialog says it doesn't play
     such audio, and doesn't compare with it (`DecodedAudio.CanDecode`). *Decided 2026-11-08: the corpus holds only
     MP3, and the four are to be converted (`corpus-validity.md`).*
   - **Using** (`UsingASpeech`), the only step that changes anything:
     1. the MP3 is stored in the media layer under a new name naming its voice, such as
        `jastudio-tts-azure-daichi-dragonhdomnilatestneural-<guid>.mp3` (`MediaStorageService.StoreNewAudioFile`);
     2. *(Until 2026-12-11 the spaced repetition system was given a copy here, at once, which failed while Anki wasn't
        running.)* Since then the next Sync gives it one, as it writes the note's study-note (`ISRSMedia`): in Anki, it's
        copied into Anki's media folder through Anki's own `col.media.add_file`, for Anki's playback and the listening
        cards (Anki's media sync takes it to mobile). Using a speech touches only JAStudio;
     3. it replaces the TTS audio in the corpus's own audio of the note (`AudioReferenceList.ReplaceTheTextToSpeechAudioWith`),
        as ours, made by text-to-speech, with its voice and the voice's gender (`AudioReference`). Recordings stay: a
        sentence's recorded clip is its source's audio, and stays the audio played for it. *(Until 2026-11-10 it replaced
        the field holding the TTS audio, which for an imported sentence was its recorded clip.)*
   - **Choosing the voices:** Config > Text-to-speech voices, or "Voices..." in the TTS dialog (`ChosenVoicesDialog`).
     It lists every voice of every tts-provider with a key, the chosen ones first, in order, with ▶ for a sample of
     each, generated once and replayed from memory.
   - **Playing** is SoundFlow's (`SoundFlowAudioPlayer`, `IAudioPlayer`, opened on `SoundFlowAudioOutput`): a cross-platform .NET audio library built on
     miniaudio, a native library of 660 KB on Windows, which it brings for each platform. Tried on 2026-11-07: playback
     starts 9 to 27 ms after the call. JAStudio is built for one platform at a time, so `miniaudio.dll` sits beside
     its assemblies, as SkiaSharp's native library does.
   - **Verified in Anki** by Magnus on 2026-11-07: generating, playing, comparing and keeping (now using).
3. **The batch TTS dialog,** TTS audio for many notes at once. *(Built 2026-11-15, as Magnus described it; not yet tried
   in Anki.)* Asked for because few of the parsing cases had audio. With it came the search condition "Has audio"
   (`note-search.md`), which finds the notes without.
   - **Opening it** (`BatchTextToSpeechDialog`, `BatchTextToSpeechDialogViewModel`): "Text-to-speech audio..." (`p`) in the
     menu of the selected search results, for the selected vocab and sentences. Kanji have no TTS audio and are left out.
     One dialog serves vocab and sentences alike, since `IHasTextToSpeechAudio`, `UsingASpeech` and
     `TextToSpeechAudioFolders` already served both. It opens where it was last, and speaks nothing.
   - **The dialog:** the batch's voice on top, one of the chosen voices, the default at first, with "Try it on the selected
     note", "Run batch" and "Voices..."; below it the notes (`NoteInTheBatchViewModel`), each with ▶ for its TTS audio
     now and, beside it to compare, its button for the batch's voice, then its text, its TTS audio now and how far the
     batch has come with it (`NoteInTheBatchProgress`); and
     beside them, the selected note's text-to-speech for a note, as the TTS dialog shows it.
   - **A row's button for the batch's voice** says Generate until the note has a speech by the voice, then ▶
     (`NoteInTheBatchViewModel.TheBatchVoicesButton`, Magnus, 2026-11-15). Choosing another voice for the batch turns
     each back to Generate where the note has no speech by that voice.
   - **The batch's voice speaks a note's text only when there's no speech of it by that voice** (Magnus, 2026-11-15): the
     latest attempt with the voice in the note's own text-to-speech, else the note's TTS audio, when the voice made it and
     the text to speak isn't edited (`AudioReference.TextToSpeechVoice` against `TextToSpeechVoice.NameWithItsProvider`).
     A new rendition by the same voice is had from the voice's button in the note's own text-to-speech, which always speaks.
   - **Trying the batch's voice** on a note, with its row's Generate or ▶, with P, or with the button for the selected
     note, selects the note and plays its speech by the voice, which the voice speaks first, as a new attempt, if there's
     none. Nothing changes.
   - **Running the batch** gives every note not yet given TTS audio in the dialog a speech from the batch's voice, used at
     once, so each row's Generate turns to ▶ as its note is done. Its button says how many notes and characters it will run for.
     A note the batch's voice was tried on gets the attempt listened to, and a note whose TTS audio the voice already
     made keeps it ("had … already"). A refused request fails that note alone, saying why, and running the batch again
     tries it again. Stop, or closing the dialog, makes no more requests; the answers to those already made are still used.
   - **Discarding** a note's TTS audio, with Discard beside "The note's TTS audio now", in both dialogs, leaves it with
     none and deletes its file, and the batch leaves it so. The attempts stay, to use one after all.
   - **Reviewing:** selecting a note plays its TTS audio as it is now, and generates nothing; the note's own
     text-to-speech beside the list generates nothing by itself either. A note that sounds wrong is fixed there: another
     voice, or the text in kana, and Use. Keys, wherever the keyboard is but in the text to speak and the voice's list:
     ↑ and ↓ move between the notes in the list, 0 or Space plays the note's audio again, P tries the batch's voice, 1 to 9
     play its attempts, and Enter uses the selected attempt. The buttons don't take the keyboard, in the TTS dialog too,
     so that Enter always uses the selected attempt.
   - **Requests:** 4 at a time (`BatchTextToSpeechDialogViewModel.RequestsAtATime`), and a voice refused for the rate of
     requests waits and asks again: see [The rate of requests](#the-rate-of-requests). The work on each answer,
     normalizing and using it, runs on the UI thread, as in the TTS dialog: normalizing a speech of three seconds took
     about 10 ms (2026-11-15, one rough timing).
   - **Seen in a rendered window** (`When_opening_the_batch_tts_dialog`), and its behavior specified with the fake
     tts-provider (`When_generating_tts_audio_for_many_notes`).
4. **Later:** remembered favorite voices, and pronunciation help from a vocab's readings where the voice supports it.

## The rate of requests

The tts-providers limit how many requests an account makes. Azure's standard tier (S0) allows 30 a second, and its free
tier (F0) 20 a minute; Google allows 200 Chirp 3 HD requests a minute and 1,000 Neural2 requests, per project
([Azure](https://learn.microsoft.com/azure/ai-services/speech-service/speech-services-quotas-and-limits),
[Google](https://docs.cloud.google.com/text-to-speech/quotas), 2026-11-15). Above it, the service answers 429 Too Many
Requests. Azure also answers so while it scales up to more requests, and documents that every client should wait and ask
again.

So a voice refused for the rate waits and asks again (`TextToSpeechVoice.SpeakAsync`): after a second, then two, and so on
up to sixteen, about half a minute in all, before it reports the refusal as any other
(`TextToSpeechRequestFailedException.IsARefusalForTheRateOfRequests`).

## Normalizing

Every speech a voice gives JAStudio is normalized before anything else sees it (`TextToSpeechVoice.SpeakAsync`,
`SynthesizedSpeech.NormalizedToTheReplayGainReference`), so attempts and voice samples sound as loud as each other, and
as the TTS audio HyperTTS made, which Magnus's script (`mp3gainBatchNormalizer`) normalized with `mp3gain -c -r`. It also
lets an attempt sound the same as a HyperTTS file of the same speech: both got the same gain.

The normalizing is `Mp3LoudnessNormalization`'s, a library knowing nothing of JAStudio that does what mp3gain does, byte
for byte: see [mp3-loudness-normalization.md](mp3-loudness-normalization.md).

**Magnus's script skips JAStudio's files** (2026-11-08). Used files go into Anki's media folder, which the script
normalizes. Tried on 2026-11-08: mp3gain finds a JAStudio file needs no change, but adds its tag, of 174 bytes, so Anki's
copy would differ from the media layer's. So the script leaves out `jastudio-tts-*.mp3`.

## The text spoken

The note's question, cleaned as HyperTTS cleans it: markup removed, and `〜` and `|` deleted
(`IHasTextToSpeechAudio.SpeakableTextOf`). The dialog lets it be edited before speaking. JAStudio knows a vocab's
readings, so a later increment could tell a voice how to pronounce a kanji it gets wrong, through SSML's
`<phoneme>` or `<sub>` where the voice supports them.

**Chirp 3 HD takes no SSML,** so pronunciation help through SSML would work only for the other voices
([Google's pricing page](https://cloud.google.com/text-to-speech/pricing), 2026-11-08).

**Google may answer the same request with the same audio.** Two identical requests to Chirp 3 HD Kore gave
identical audio once (2026-11-07), and different audio an hour earlier, so Google may cache identical requests for a
while. Then generating again gives "same as #1", and a different rendition needs a change to the text, even a small
one.

## To do

- ~~**Playing audio in the dialog without tying JAStudio to Windows**~~ *Done 2026-11-07, with SoundFlow, chosen
  over the note page's web view, which would have needed glue code and a page to be shown, and Anki's own player,
  which isn't there outside Anki.*
- ~~**Normalizing the MP3s before we're done**~~ *Done 2026-11-07, as mp3gain does it. See [Normalizing](#normalizing).*
- ~~**Stop taking in audio from Anki.**~~ *Done 2026-11-08.* HyperTTS isn't used any more (Magnus, 2026-11-08). Nothing
  in it runs fully automatically, so it can stay in Anki until Magnus removes it, and nothing else writes audio in
  Anki. So a note saved in Anki changes nothing in the corpus now (`corpus-data-model.md`, "Anki's role and its
  consequences", point 2).
- **Activate Google's full account before the free trial ends, around 2027-02-05,** 90 days after 2026-11-07, or Google
  stops the service until it is (see [The accounts](#the-accounts)). Found 2026-11-08: activating keeps the unused
  credit until the trial would have ended, and there's no monthly fee, only use: each kind of voice has a free
  allowance a month, 1 million characters for Chirp 3 HD and for Neural2, then about $30 and $16 per million.
  ([trial](https://docs.cloud.google.com/free/docs/free-cloud-features), [pricing](https://cloud.google.com/text-to-speech/pricing))
- **Found meanwhile: JAStudio's UI doesn't run outside Windows as it is.** Tracked in `multiplatform.md` since
  2026-11-08, when windows stopped opening at the mouse cursor. `NativeKeyboardFocus` (`SetFocus`) still calls
  Windows' `user32`, and so does `MouseCursor` (`GetCursorPos`), for the note page's right-click menu only.

## Open questions

1. ~~**Which audio field a used speech replaces**~~ *Settled 2026-11-07:* a vocab's `Audio_TTS`, as HyperTTS's TTS
   presets did, and a sentence's `Audio Sentence`, which for an imported sentence holds its recorded clip. The dialog
   shows the audio being replaced. *Since 2026-11-10 (slice 9): the TTS audio in the corpus's own audio of the note, and
   recordings stay (`corpus-data-model.md`, Media).*
2. ~~**Recording the voice.**~~ *Settled 2026-11-07:* in the file name, since the media layer works by file name alone,
   with no sidecars (`media-storage-and-import.md`).
3. ~~**Where a used speech goes.**~~ *Settled 2026-11-07:* a vocab's into `free/TTS/vocab`, with HyperTTS's, and a
   sentence's into `free/TTS/sentences/jastudio` (`TextToSpeechAudioFolders`). HyperTTS's sentence audio is in a
   folder per source, named by import rules rather than by anything a note says, and TTS audio is free, so there's no
   takedown to split it by source for.
4. **The file a used speech replaces** becomes an orphan, still in the media layer and in Anki's media folder, as when
   HyperTTS regenerated audio. It's left there. Deleting it safely needs a check that no other note references the
   same name, which checking the whole corpus could do for every orphan at once (`corpus-validity.md`).

## Sources

- Azure: [text to speech REST API](https://learn.microsoft.com/en-us/azure/ai-services/speech-service/rest-text-to-speech),
  [HD voices](https://learn.microsoft.com/azure/ai-services/speech-service/high-definition-voices),
  [regions](https://learn.microsoft.com/azure/ai-services/speech-service/regions),
  [free tier](https://learn.microsoft.com/en-us/answers/questions/1654938/text-to-speech-s0-standard-tier-0-5-million-charac).
- Google: [Chirp 3 HD voices](https://docs.cloud.google.com/text-to-speech/docs/chirp3-hd),
  [pricing](https://cloud.google.com/text-to-speech/pricing).
- Prices from third parties: [developersdigest](https://www.developersdigest.tech/models/speech/azure),
  [beri.net](https://www.beri.net/article/elevenlabs-vs-cartesia-vs-azure-tts-latency-pricing-voice-cloning-2026),
  [costbench](https://costbench.com/software/ai-voice-tools/google-cloud-text-to-speech/).
- vocab.ai: [signup page](https://www.vocab.ai/signup), with the entry plan.
