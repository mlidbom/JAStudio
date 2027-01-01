# Corpus Data Model — Tentative Draft

> **Status: tentative draft (2026-11-05, updated 2026-11-06). Only what is listed under "Settled so far" is
> decided.** It was written from a survey of the code and the corpus, plus Magnus's answers to questions. It is
> meant to be argued with. Sections marked **Open** have no proposal yet, or only a leaning.

## Why this document exists

JAStudio used to keep its data in Anki notes. The corpus now lives in JSON files in `corpus`, but the
move changed where the data lives, not what shape it has. Each corpus file is close to a one-to-one copy of the
old Anki fields. It keeps:

- the same fields;
- the same ways of hiding meaning in the characters of a string;
- the same values that are computed from other data yet stored anyway;
- Anki tags that hold configuration.

The domain model (`JPNote`, `VocabNote`, `KanjiNote`, `SentenceNote` and their components) and the editors still
work on those strings. The goal is a clear, well-designed object model with JSON storage that mirrors it, and
nothing stored only for Anki's sake.

## Terms used in this document

- **in-string-micro-syntax** — meaning hidden in a string's characters, which code has to parse back out. For
  example, brackets around a form (gone 2026-11-08), `question:disambiguation` (gone from the question 2026-11-08),
  `<primary>` HTML around a kanji reading, or `[sound:file.mp3]`.
- **persisted-derived-data** — a value computed from other data that is stored anyway, for example
  `activeAnswer` or `sentenceCount`.
- **Anki-projection** — the mapping from the domain model to Anki note fields and tags. It runs on every flush.
- **Anki-ingestion** — the mapping from an Anki note into the domain model. It runs when a note is added in
  Anki and when an Anki note is saved.
- **source data** — what a note's source (WaniKani, a dictionary, Immersion Kit, a JLab deck) gave it when it was
  imported: `VocabNote.SourceData`, `KanjiNote.SourceData`, `SentenceNote.SourceData`. *(Named 2026-11-08: WaniKani is a
  source; `{ 行く, go }` is source data.)*
- **corpus answer**, **corpus question** — the corpus's own answer or question for a note: the canonical value, not
  student data. While a note has none, its source data's is shown. (`CorpusAnswer`, `CorpusQuestion`.) The corpus's
  other own texts, such as comments, explanations and mnemonics, have no prefix. *Until 2026-11-08 these were "user"
  fields, a misnomer: they were never the student's.*
- ~~**overridable-text**~~ — *replaced 2026-11-08 by source data and the corpus's own fields: how the two combine is
  decided per field. The answer and the sentence question show the corpus's, else the source's; comments show both,
  side by side; the source's mnemonics and hints are never shown.*
- **word-reference** and **note-id-reference** — the two ways one entity can refer to another. See
  [References between entities](#references-between-entities-word-references).
- **vertical-slice** — one concept changed end to end in a single increment: the domain value type, the JSON
  shape, a one-time corpus migration, and the editor control.
- **study-note** — the trimmed Anki note. It exists so that Anki can schedule cards, HyperTTS can generate
  audio (vocab and sentences), and cards can be reviewed on mobile, where the add-on doesn't run. See
  [The minimal Anki note type](#the-minimal-anki-note-type-tentative).
- **mobile-review** — reviewing cards in an Anki mobile app. The JAStudio add-on doesn't run there, so the card
  is exactly what the installed card template renders from the note's fields.
- **raw note** — an Anki note an import takes, in a note type of its own, such as "Immersion Kit Sentence" or a
  subs2srs deck's note type. It arrives through a deck import or AnkiConnect. JAStudio ingests it into the corpus
  through an import profile (`import-profiles.md`, the word's home), tags included, and the raw note is then deleted
  or tagged as imported. Deck imports happen in a separate Anki profile (2026-11-06; see
  [Import and organization](#import-and-organization-needs-its-own-design)).
- **generated-html-field** — the one Anki field a study-note keeps for mobile-review, besides the question and
  the audio. JAStudio fills it with HTML generated from the note, and nothing reads it back. See
  [The minimal Anki note type](#the-minimal-anki-note-type-tentative).
- **student-data** — data about one student's studying rather than about the language: the studying status,
  priority, and the student-tags. It doesn't belong in the corpus.
- **student-tag** and **corpus-tag** — a tag that is student-data, such as a priority tag, and a tag that
  describes the language data itself, such as its source. See
  [Student-tags and corpus-tags](#student-tags-and-corpus-tags).

## Settled so far (Magnus, 2026-11-05)

| Question | Answer |
|---|---|
| Anki's role from now on | The review scheduler, a way to import notes, and a way to update audio. |
| Consumers of the corpus repository | Only Magnus, for the foreseeable future. One-time migrations are enough. |
| Origin of `-::priority::…` and `-::sentence::difficulty::…` tags | Priority: tagged by hand in Anki, usually a whole deck or season at a time. Difficulty, *corrected 2026-11-06*: written by JAStudio code that sorted sentences into decks by difficulty, which was deleted the same day (2024-10-30). See [Tags](#tags). |
| Renaming "note" (`JPNote`, `VocabNote`, …) now that JAStudio owns the data | Probably yes, but as a separate effort. Out of scope here. |
| The "unresolved design concerns" about removing media fields (in `media-storage-and-import.md`) | Not remembered. See [Media](#media-open). |
| Ids or text for references between entities | **2026-11-06:** for now, the word itself (word-reference), not ids, because of the problems ids cause when notes are deleted. Whether renames propagate is still open. See [References between entities](#references-between-entities-word-references). |
| Anki fields | Direction: remove every Anki field except those Anki needs to work, **plus what mobile-review needs**, which since 2026-11-06 is one generated-html-field (rows below). See [The minimal Anki note type](#the-minimal-anki-note-type-tentative). |
| Mobile-review (2026-11-06) | Basic review must work on mobile, for kanji, vocab and sentences, by reading or by listening. The card templates are designed to render well on mobile, wherever the add-on doesn't replace them. The mobile app is AnkiDroid. *Later the same day:* a single generated-html-field replaces the plan to keep fields such as `A` (next rows). |
| Work incrementally, not up front (2026-11-06) | Focus on eliminating the need to use Anki at all, one capability at a time. That makes it clear what has to stay in Anki and what doesn't. Questions about deleting or trimming fields, and the template work, are deferred until they are actually in the way. The existing installed templates stay for now. |
| Sync direction (2026-11-06) | No two-way sync except where it can't be avoided. |
| Tagging, organizing, batch import | Need their own design. Partly decided 2026-11-06 (rows below). See [Import and organization](#import-and-organization-needs-its-own-design). |
| Navigation and editing | A large part of this work is building proper navigation and editing into JAStudio itself, so Anki isn't needed for either. |
| Overall approach | Build out JAStudio's own UI until Anki is only used for TTS, reviewing, and importing sentences and Yomitan-created vocab. The model changes come after that, when they no longer have to keep the Anki format working. *2026-11-08: TTS no longer needs Anki: JAStudio generates it itself (`text-to-speech.md`). Yomitan no longer creates vocab: Magnus creates it in JAStudio (`import-profiles.md`, "Decided since").* |
| Study approach | Magnus studies sentences, but studying vocab and kanji stays fully supported. That includes mnemonics, studying status and everything else around them. Only the Anki notes become minimal (study-notes). The one removal is the complex kanji audio generation (primary-readings TTS): it's in the way of minimal notes and doesn't help much. Anything else is removed only if it is actually in the way of the refactoring. |
| Edits in Anki (2026-11-06) | Magnus doesn't edit questions or answers in Anki, on desktop or on AnkiDroid. JAStudio ignores edits made in Anki to the fields it writes, and its next write overwrites them. |
| Mobile-review content (2026-11-06) | Magnus's proposal: one generated-html-field instead of a set of fields. The back templates are the committed minimal ones (`JAStudio.Web/Styles/notes/`) plus that one field. See [The minimal Anki note type](#the-minimal-anki-note-type-tentative). |
| Corpus and Anki (2026-11-06) | Eventually the corpus holds far more sentences than are studied, and only what is studied has Anki cards. **For now** every note stays in Anki, and whether a note is in Anki and whether it's studied stay separate questions. Studied means unsuspended, using the existing suspend and unsuspend actions. Notes that aren't in Anki are dealt with later. |
| Import (2026-11-06) | Through Anki notes, not by JAStudio reading deck files: Anki imports the decks, and its batch editing gets the notes into shape first. Imports happen in a separate Anki profile, which keeps the decks' media out of the synced profile; that needs the corpus properly separated from the Anki collection. An import takes all the notes' tags along. |
| Organizing (2026-11-06) | Navigating and editing hierarchical tags in JAStudio is central. They can do most of what folders, tags and decks do in other programs. After import, JAStudio manages the corpus-tags. |
| Student-data (2026-11-06) | Doesn't belong in the corpus. That covers priority and every other tag about one student rather than the corpus. Priority most likely stays, read from Anki the way the studying status is. Student-tags might still be managed in JAStudio, but stored only in the Anki notes' tags. See [Tags](#tags). |
| Difficulty tags (2026-11-06) | Deleted, from the corpus and from Anki. Nothing uses them. |
| The workspace (2026-11-06) | Its remaining steps (multiple workspaces, reverting a note) are parked. They free nothing from Anki. |

## Anki's role and its consequences

Until 2026-11-07 Anki was a full two-way partner:

- **Outbound:** every domain flush writes all of a note's old Anki fields and all of its tags to the Anki note.
  The path is `NoteFlushGuard.Flush` → `NoteCache` update listeners → Python `_update_anki_note` →
  `JPNoteDataShim.sync_note_to_anki_note`, which writes `JPNote.GetData()`
  (= `ToDto().ToNoteData()`).
- **Inbound:** every save on the Anki side ran `MergeAnkiData` on the corpus data types. For vocab, that pulled
  `Question`, `ActiveAnswer`, the audio fields, `Image`, `UserImage` and **all tags** back into the corpus.
  Kanji and sentences pulled similar sets. *Since 2026-11-08 a save in Anki takes nothing: see point 2.*

With Anki reduced to scheduler, note import and audio updates, the tentative consequences are:

1. **The Anki-projection becomes one-way, and the Anki note types shrink to the fields Anki needs plus the
   generated-html-field.** This is Magnus's direction. Most fields disappear, so they can't be edited in Anki.
   Nothing reads the generated-html-field back, and the next Anki-projection of a note overwrites any edit made
   to it in Anki. *(Settled 2026-11-06: Magnus doesn't edit in Anki.)*
2. **The Anki-ingestion has one job, importing new notes.** *It had two until 2026-11-08.*
   - **New note import:** build a domain note from a new Anki note, tags included. *Since 2026-11-08* import
     profiles do this, from notes of note types of their own (`import-profiles.md`). Notes of JAStudio's own types
     added in Anki aren't taken in any more.
   - ~~**Audio update:**~~ *Gone 2026-11-08.* It took in the audio HyperTTS generated into an Anki note. JAStudio
     generates its own TTS audio now (`text-to-speech.md`), HyperTTS isn't used any more, and nothing else writes
     audio in Anki.

   Everything else Anki sends back is ignored: question, answer and corpus-tags. Student-tags, such as priority,
   are read from the Anki notes instead of being merged into the corpus (see [Tags](#tags)).

   **Done (2026-11-08): a note saved in Anki changes nothing in the corpus.** On 2026-11-07 the take-in was cut to
   the audio HyperTTS writes, and tags went with it, since JAStudio now edits them (`tags.md`). On 2026-11-08 the
   audio went too.
   - **Images** (Magnus, 2026-11-07) only come with an import: there's no point in editing them in Anki. JAStudio has
     no image editor, so a note's images are fixed after import.
   - **The code:** JAStudio doesn't listen to Anki's `note_will_flush` hook any more. *Since 2026-11-08* it doesn't
     take in notes of its own types added in Anki either: `NoteCache.ExternalNoteAdded` is gone, and the corpus-validity
     checks report such a note (`corpus-validity.md`).
   - **A note deleted in Anki stays in the corpus** (Magnus, 2026-11-08). JAStudio forgets its Anki note and cards
     (`NoteCache.StudyNoteRemoved`), so it's no longer studied in that Anki profile, and nothing recreates the Anki
     note. Anki holds the notes being studied; the corpus holds them all. Deleting a note for good is JAStudio's own
     delete (`JPCollection.Delete`). The media is part of the note (Magnus, 2026-11-08), so that delete also deletes its
     media files from the media layer, unless another note uses the same file. Their copies in Anki's media folder are
     left to Anki's "Check Media". *Until 2026-11-08 a note deleted in Anki left JAStudio's in-memory collection,
     though not the corpus files, and came back, without an Anki note, at the next reload.*
   - **What an edit made in Anki does now:** nothing in the corpus, and JAStudio's next write of the note undoes
     it in Anki.
   - The "Force flush all Anki notes by ID" batch, which made Anki save every note for the take-in, is gone.
3. **Tagging a whole deck in Anki doesn't reach the corpus, and already doesn't today** (found 2026-11-06).
   - Anki's tag operations go straight to Anki's backend and skip `note_will_flush`, the hook the
     Anki-ingestion listened to until 2026-11-08. That covers adding or removing tags in the browser, renaming or deleting a tag in
     the sidebar, and find and replace on tags. Only a note saved through Anki's Python API reached the corpus,
     and then its whole tag list did: the note editor, HyperTTS, and the "Force flush all Anki notes by ID"
     batch save notes that way. *Since 2026-11-07 no tags are taken from a save in Anki (point 2).*
   - Worse, the Anki-projection replaces the Anki note's whole tag list (`JPNoteDataShim.sync_note_to_anki_note`),
     so the next time JAStudio writes such a note it undoes the tag change made in Anki.
   - That is how priority tags were applied. Organizing gets its own design (see
     [Import and organization](#import-and-organization-needs-its-own-design)), centered on hierarchical tags in
     JAStudio.
4. **Both mappings move to `JAStudio.Anki`.** Today they live inside the corpus data types (`ToNoteData`,
   `PopulateAnkiNoteFields`, `FromAnki` in `VocabDto`, `KanjiDto`, `SentenceDto`), and
   `AnkiNoteData` and `NoteFieldsConstants` sit in `JAStudio.Core.Note`. That breaks the anti-corruption-layers
   code standard (foreign formats only at the boundary) and Core's own rule of having no Anki dependency.

### The minimal Anki note type (tentative)

Each note type keeps the fields Anki itself needs, plus the generated-html-field for mobile-review.

**Decided for the trim (Magnus, 2026-11-08).** Mobile-review is deferred, so the generated-html-field isn't added yet,
and HyperTTS isn't used any more, so its reasons below no longer apply. The study-notes keep:

| Note type | Fields |
|---|---|
| Vocab | `Q`, `Audio_b`, `Audio_g`, `Audio_TTS`, `jas_note_id` |
| Kanji | `Q`, `jas_note_id` |
| Sentence | `Q`, moved to be the first field, `Audio Sentence`, `jas_note_id` |

JAStudio writes only these since 2026-11-08 (`AnkiFieldNames`, `CorpusNoteDto.ToNoteData`), and reads only
`jas_note_id`. The installed templates already reference no other field, except the kanji answer template's
`{{_primary_readings_tts_audio}}` and the sentences' browser column, `{{source_question}}`, which become empty and
`{{Q}}`. Magnus trims the note types in Anki by hand, with syncing to AnkiWeb turned off until he has tested the result.

**Fields Anki itself needs:**

| Field | Why Anki needs it |
|---|---|
| `jas_note_id` | Links the Anki note to its corpus entry (`StudyNotesInAnkisDatabase`). |
| The question (`Q`; for kanji, the kanji character) | Reasons:<br>• Vocab and sentence HyperTTS presets read it.<br>• The reading card's front template is `{{Q}}`, and Anki generates a card only when its front side renders non-empty.<br>• I believe Anki also rejects a front template that references no field at all, but I haven't verified it.<br>• The first field is Anki's sort field in its browser. |
| Audio (vocab and sentences only) | `Audio_b`, `Audio_g`, `Audio_TTS` for vocab; `Audio Sentence` for sentences. Reasons:<br>• The listening card's front template is the audio fields, so a listening card exists only when the note has audio.<br>• Anki's own playback (auto-play and replay) comes from these fields (`web-rendering-architecture.md`, "Key Discovery: Anki Audio Behavior"). That is also the only audio playback on mobile.<br>• HyperTTS writes new audio into them. |

**The generated-html-field, for mobile-review (Magnus's proposal, 2026-11-06):**

On mobile the card is exactly what the template renders from the note's fields. Instead of keeping the fields
mobile-review would read (`A`, `Reading`, `Reading_On` and so on, as an earlier draft proposed), each study-note
keeps one field that JAStudio fills with HTML generated from the note. The back templates become the committed
minimal ones in `JAStudio.Web/Styles/notes/` plus that field. What the HTML shows is open (question 1).

Points to get right when it's built:
- **A vocab's reading and listening cards share the field.** Anki gives each card a class for its card type
  (`card1`, `card2`), so CSS can show or hide parts per card type. I believe AnkiDroid does the same; to verify
  on Magnus's phone.
- **The CSS goes in the note type's styling, not in each note's HTML,** so a visual change touches no notes. A
  change to the HTML itself means regenerating the field on every study-note, and the next sync uploads all of
  them.
- **To start with, the HTML holds only the note's own data.** If it showed other notes' data, such as a vocab's
  kanji meanings, editing those notes would leave it stale.
- **Images in the HTML still reach the phone.** Anki finds media through `<img src>` in any field.
- **No sentence reading.** A reading that guesses is worse than useless (Magnus, 2026-11-05).
- **On desktop it renders invisibly** under the add-on's iframe, as the old templates' bodies do today.

No tags are needed in Anki for Anki to work. Suspension and scheduling live on Anki's cards, not in fields.
Student-tags, such as priority, are stored in the Anki notes' tags (see [Tags](#tags)). Whether Magnus's own Anki
searches or filtered decks need any other tags is a separate question (see [Open questions](#open-questions)).

**What HyperTTS reads and writes** (from its preset configuration in the `Magnus` profile, 2026-11-05):

- **Vocab:** every preset reads `Q` and writes `Audio_TTS` or `Audio_g`.
- **Sentences:** every preset reads `Q` and writes `Audio Sentence`.
- **Kanji:** the presets use HyperTTS's advanced Python template. It reads `Reading_On`, `Reading_Kun` and
  `__reading_Nan`, parses the `<primary>` in-string-micro-syntax itself, and writes `_primary_readings_tts_audio`.
  **Decided (Magnus, 2026-11-05): this goes.** The kanji presets, the `_primary_readings_tts_audio` field, and
  any JAStudio code that exists for it are removed.

HyperTTS's automatic rules are keyed by note type id and deck id. Trimming the existing note types in place
keeps their ids, so the rules keep matching. I haven't verified whether automatic rules fire for notes created
by code rather than through Anki's Add dialog.

An earlier draft floated letting the JAStudio page play card audio, so that the audio fields could shrink to a
single marker field. Mobile-review rules that out: on mobile, Anki's playback from the audio fields is the only
playback there is.

### Anki dependencies to replace before their fields can go

| Done in Anki today | What it depends on | Replacement in JAStudio |
|---|---|---|
| ~~Searches that `JAStudio.Anki.QueryBuilder` builds for Anki's browser~~ | ~~Fields `F`, `Reading`, `A`, `Reading_On`, `Reading_Kun`, `__parsing_result`~~ | *Done 2026-11-06:* the note menus' "Open" items list their notes in the workspace's navigation pane, the old text searches into Anki are deleted, and what still opens Anki's browser passes it a `nid:` search of the Anki note ids. |
| The card templates installed in the Anki collection | Many fields, in the back templates | Install the minimal templates plus the generated-html-field, then remove the other fields. See [What the card templates actually use](#what-the-card-templates-actually-use). |
| Browsing and editing notes | All fields | *Done 2026-11-06:* JAStudio's workspace, navigation pane and editors. |
| Tagging whole decks and seasons | Tags | Navigating and editing hierarchical tags in JAStudio (own design) |
| ~~Yomitan adding vocab~~ | ~~The fields Yomitan fills in~~ | *Gone 2026-11-08:* Yomitan no longer adds notes. Vocab is created in JAStudio. |
| Searching on generated tags | `-::…` tags | JAStudio search |

### What the card templates actually use

Checked against the collections in the `Magnus` and `Anki-Development` profiles, 2026-11-05.

**The rendering is all Blazor.**

- Vocab, kanji and sentence cards all render as the card server's page in an iframe, sentences included
  (`SentenceCard.razor`). The Anki add-on puts the iframe on the card (`jastudio.ui.web.cards_as_jastudio_draws_them`),
  since 2026-12-02; until then JAStudio inside Anki did, through `AppendingPrerenderer`.
- The "Sentence Next" status in `web-rendering-architecture.md` is out of date.
- **Question side:** Anki's rendered HTML is thrown away and replaced by the iframe.
- **Answer side:** the iframe (fixed, full-window) is appended on top of Anki's rendered HTML.

**What that leaves the installed templates doing:**

- deciding which cards exist (`{{Q}}` on reading fronts, the audio fields on listening fronts);
- queuing audio for Anki to play;
- rendering an invisible body under the answer-side iframe.

**The installed templates are not the stubs in the repo.**

- `JAStudio.Web/Styles/notes/` has the stubs (`{{Q}}` and audio only). Both profiles still have the old full
  templates, and their back templates reference about 10 to 15 fields each, plus `{{Tags}}`.
- The old full templates look like the ones `src/web/notes/` held until 2026-12-03, which are in git history:
  `git show 2c62f00f5:src/web/notes/`.
- Nothing in the code reads the stubs.

**Consequences:**

- **The invisible body still costs something.** It loads images such as `{{Screenshot}}` and runs its
  `<script>`. I haven't checked what that script does there.
- **The stubs alone aren't enough any more.** They render only `{{Q}}` and audio, so a mobile card would show no
  answer. The stubs plus the generated-html-field are (2026-11-06). On desktop the add-on still replaces them
  (the question side) or covers them (the answer side).
- **Install the new templates before removing fields.** I don't know how Anki handles a template that
  references a field which has been removed, so the safe order is templates first, then removing fields.

### Removing fields from Anki note types

Two cautions:

- **A full sync.** Removing a field from an Anki note type changes the collection schema. As far as I know,
  Anki then requires a one-way full sync to AnkiWeb (to be verified). The removals should be batched into as
  few schema changes as possible.
- **Check for data first.** Before a field is removed, check that no Anki note holds a value in it that the
  corpus doesn't have.

## Current state

### In-string-micro-syntaxes

| Concept | Where | Encoding |
|---|---|---|
| ~~Owned form~~ | `VocabNoteForms.ComputeOwnedForms` | ~~`[form]` in the `forms` list~~ *Gone 2026-11-08 (slice 1): each form is `{ "text", "isOwned" }`.* |
| ~~Alternative compound part~~ | `VocabNoteCompoundParts` | ~~`[part]` in `userCompounds`~~ *Gone 2026-11-08 (slice 1): `compoundParts` is `{ "primary", "alternative" }`.* |
| Disambiguation | `VocabNoteQuestion` (`DisambiguationMarker`) | ~~`question:disambiguation` (32 vocab)~~ *Gone from the question 2026-11-08 (slice 2): it's `{ "text", "disambiguation" }`, 34 vocab with one. ~~References to a vocab still name it `text:disambiguation`, 115 of them in 111 vocab, until slice 8.~~ *Gone from a vocab's related vocab and compound parts 2026-11-09 (slice 8a): they're word-references, `{ "text", "disambiguation" }`. A sentence's configuration still names a vocab `text:disambiguation`, in 22 of its entries, such as the incorrect match `ちょっと:int`: it's matching's, and goes with the matching configuration's redesign.* |
| ~~Invalid / empty question~~ | `VocabNoteQuestion` | ~~Sentinel strings `InvalidQuestionMessage` and `"[EMPTY]"` stored as the question~~ *Gone 2026-11-08 (slice 2). None was stored in the corpus: the code made them up while it ran. A question can't be set empty, or to text containing `:`, now.* |
| Prefix / suffix marker | `Mine.VocabPrefixSuffixMarker` | `〜` in the question and forms, stripped as a "noise character". This is also standard dictionary notation, so it may rightly stay text. |
| ~~Parts of speech~~ | `VocabNotePartsOfSpeech` | ~~One comma-separated string, with duplicate spellings on disk (`"noun, suru verb"` 1,436 times, `"noun, する verb"` 774 times)~~ *Gone 2026-11-08 (slice 7b): `partsOfSpeech` is a list of the names of `PartOfSpeech`s, a closed set.* |
| ~~Primary kanji readings~~ | `KanjiNoteReadings` | ~~Comma-separated HTML: `<primary>ひ</primary>, ひつ` in `readingOnHtml` / `readingKunHtml` / `readingNanHtml`~~ *Gone 2026-11-08 (slice 7a): `readings` is `{ "on", "kun", "nanori" }`, each a list of `{ "kana", "isPrimary" }`. The cards still show a primary reading inside `<primary>`, made from the model (`KanjiReadingsHtml`).* |
| Primary kanji meaning | kanji `sourceAnswer` | `<primary>Stab</primary>, Thrust` |
| ~~Media references~~ | `AnkiMediaMarkup`, used only at Anki's boundary since slice 9's step 3 (until 2026-11-10: `MediaFieldParsing`, `WritableAudioValue`, `WritableImageValue`, then `TodaysMediaFields`) | ~~Anki's `[sound:x.mp3]` and `<img src="…">`~~ *Gone 2026-11-10 (slice 9's step 3): lists of references, each a file's name and the facts known about it: see [Media](#media-open).* |
| Word-break hints | `SentenceQuestionField` | `<wbr>` inserted into the question text by `SentenceQuestionField.SplitTokenWithWordBreakTag`, to force the tokenizer to split there. It writes the source question when there is no user question. 252 sentence files have one: 233 in `sourceQuestion`, 19 in `userQuestion`. *Goes with the matching configuration's redesign (Magnus, 2026-11-10).* |

The brackets caused two bugs: `a921f09cb` (alternative compound parts lost when editing a vocab) and `51a2ab4ae`
(owned forms lost when editing a vocab). About 217 vocab files used them. Two more turned up when they were removed
(2026-11-08):
- `VocabNoteKanji.ExtractAllKanji` cut `[…]` out of the forms *with its content*, so an owned form's kanji never counted
  among the vocab's kanji (`VocabCache`'s kanji-in-any-form index, and the kanji tags the full rebuild sets from it);
- `くれよ`'s alternative parts were typed as `[くれる, よ]` into the comma separated box, which split them into `[くれる`
  and `よ]`, so `よ]` was a primary part.

Two encodings look like in-string-micro-syntaxes but are probably fine as text:

- **WaniKani markup** in mnemonics (`<radical>`, `<kanji>`, `<reading>`, `<ja>`) is real rich text from the
  source.
- **Answer text** uses ` | ` between senses. This is a display convention produced by `DictEntry`, and nothing
  parses it back. **Open:** should an answer one day become a list of senses?

### Configuration stored as tags

These are settings, not labels, kept as `::`-path strings in the tag list (`Note/Tagging/Tags.cs`):

- **Requires/forbids flags:** 18 pairs such as `-::vocab::matching::requires::godan` /
  `…::forbids::godan`, read through `RequireForbidFlagField` in
  `VocabMatchingRulesConfigurationRequiresForbidsFlags`.
- **Boolean matching flags:** through `TagFlagField` in `VocabMatchingRulesConfigurationBoolFlags`.
- **Register:** 14 values (`VocabNoteRegister`).
- **Other system tags:** `_uk`, `_disable_uk`, `_tts_audio`.
- **Source:** `source::…`. A `SourceTag` domain type already exists, but `JPNote.SourceTag` derives it from the
  tag list.
- **Priority:** `-::priority::high::011_Natsume_01`. `JPNote.PriorityTagValue` parses out the number with
  `StringExtensions.FirstNumber`, and `VocabSentencesList.razor` orders sentences by it. `JPNote.GetMetaTags`
  turns it into CSS classes. It's student-data, not configuration of the corpus (2026-11-06; see [Tags](#tags)).

Until 2026-11-07, `MergeAnkiData` replaced the tag list with Anki's, so Anki co-owned all of this. The workspace's vocab
editors (`VocabMatchingConfigEditorViewModel` and `VocabMetadataEditorViewModel`) are already structured
(checkboxes over these flags); only the storage behind them is wrong.

*2026-11-08 (slice 4a): the requires/forbids flags, the boolean matching flags and the register are the vocab's own data
now, not tags (see [Vocab](#vocab)). What's left as tags is `_uk`, `_disable_uk`, `_tts_audio` and the source.*
*Slice 4b: `_uk` and `_disable_uk` became the vocab's `usuallyWrittenInKana`. What's left is `_tts_audio` and the source.*

### Persisted-derived-data

- **Active answer and question:** `activeAnswer`, and `activeQuestion` on sentences, are just "user value, else
  source value". They exist to fill Anki's display fields.
- **Sentence count:** `sentenceCount` on vocab. The vocab editor even lets you edit it.
- **Generated tags:** `LocalNoteUpdater.TagNoteMetadata` writes about 25 computed tags, such as
  `-::kanji::in-any-vocab-form` and `-::vocab::matching::uses::prefix-is-not`.
- **Study state:** some generated tags are one user's Anki card state saved into the corpus, that is
  student-data, for example `-::kanji::studying-vocab`. The card status itself (`JPNote._cardStatus`) is
  runtime-only, which is right. The tags derived from it are not.
- **Orphaned tags:** nothing produces `-::kanji::not-in-any-vocab-form` (148),
  `-::kanji::not-in-any-vocab-main-form` (162) or `-::vocab::has-no-studying-sentences` (17,382 vocab) any more.
- **`parsingResult`:** derived, but it's an expensive analysis cache that carries vocab ids. The tentative plan
  is to keep it, named as a cache.

*2026-11-08 (slice 6), decided with Magnus:*
- **`sentenceCount` stays, as derived data kept on purpose.** It's cheap to compute, but it shows in the corpus diff: a
  change to matching, or a few sentences added, changes the counts of the vocab it affects, which says what the change did
  from the vocab's side. An import touching many vocab files is part of what it did, too. (The workspace's editors
  don't let it be edited.)
- **The generated tags that follow from corpus data stay, as derived data, for now:** kanji `in-any-vocab-form`,
  `in-vocab-main-form`, `has-vocab-with-primary-on-reading`, `no-primary-on-readings`, `no-primary-readings`,
  `has-non-primary-on-reading-vocab`, `is-radical`, `is-radical-purely`, `is-radical-silent`, `single-kanji-vocab` and
  `single-kanji-vocab-with-different-reading`; vocab `is-ichidan-hiding-godan-potential` and `matching::uses::*`; sentence
  `uses::incorrect-matches` and `uses::hidden-matches`. Magnus searched by them a lot when studying kanji and may well want
  them again, and keeping them costs little: they're stale between rebuilds, and they add to the diff. They go once
  JAStudio's search can compute them. The code reads only `is-ichidan-hiding-godan-potential` (the "HG" on the vocab page).
- **The study-state tags are gone,** with the code that generated them: kanji `studying-vocab`,
  `studying-vocab-with-primary-on-reading`, `has-studying-vocab-for-each-primary-reading`,
  `has-primary-reading-with-no-studying-vocab`, `has-studying-vocab-with-no-matching-primary-reading` and
  `has-non-primary-on-reading-vocab-with-only-known-kanji` (4,670 tags). Help with choosing what to study next would be
  designed then, and its data won't live in the corpus.
- **The orphaned tags are gone:** kanji `not-in-any-vocab-form` and `not-in-any-vocab-main-form`, vocab
  `has-no-studying-sentences` (17,382) and `parser-metadata-only-vocab-not`, and a stray `-::vocab::question-overrides-form` on
  one sentence.
- **Every rebuild rewrote 185 kanji with identical content:** tagging a kanji with a single-kanji vocab unset
  `single-kanji-vocab-with-different-reading` and then set it again, writing the file twice. It's computed once now. That also
  removed the tag from 干 and 莫, which have no single-kanji vocab, where it was stale.

### Overridable-text without a type

`sourceAnswer`/`userAnswer`/`activeAnswer`, `sourceQuestion`/`userQuestion`/`activeQuestion`,
`sourceComments`/`userComments`, and the kanji meaning mnemonic (`sourceMeaningMnemonic`/`userMnemonic`, with
`KanjiNote.ActiveMnemonic` falling back) are all one concept. In code it's sibling strings plus
`FallbackStringField`.

*2026-11-08 (slice 3), decided with Magnus:* they're not one concept but two, and "user" was a misnomer. See
[source data and the corpus answer](#terms-used-in-this-document). The source's mnemonics, and the kanji's
meaning and reading hints, are WaniKani's and never shown: the kanji card shows the corpus's own mnemonic, or else a
default one made from the kanji's readings (`KanjiNote.ShownMnemonic`), and the option that showed WaniKani's
instead is gone.

### A domain model shaped like Anki fields

- ~~`KanjiNote` joins the JSON lists `radicals`, `primaryVocab`, `similarMeaning` and `confusedWith` back into
  comma strings in memory, then re-parses them on every read.~~ *Gone 2026-11-10 (slice 10): they're lists in the model too.*
- `VocabNotePartsOfSpeech` holds one raw string.
- `RelatedVocabDataSerializer` (*deleted 2026-11-09: nothing used it*), `VocabNoteMatchingRulesSerializer` (*deleted
  2026-11-08: nothing used it*), `ISentenceConfigurationSerializer` and `ParsingResultSerializer` exist only to produce Anki field strings and feed editor text boxes.
- There are two tables of Anki field names: `AnkiFieldNames` in `JAStudio.Anki`, and
  `NoteFieldsConstants` / `SentenceNoteFields` / `MyNoteFields` in `JAStudio.Core.Note`.
- `AnkiNoteData` is declared in `Note/JPNoteData.cs`, where the file name and the type name disagree.

### Editors

The editors are in the workspace (`VocabTextEditorViewModel`, `KanjiEditorSectionViewModel`,
`SentenceEditorSectionViewModel`). ~~They still mostly copy Anki's note editor: one text box per stored string.~~
*As of 2026-11-10, a text is still one text box, but what the model holds as a list is mostly edited one item at a time.*

- *(Until 2026-11-08 the brackets and `question:disambiguation` were typed by hand. Each form now has an "owned" check
  box, compound parts have a box each for the primary and the alternative ones, and the question and its
  disambiguation have a box each.)*
- A vocab's forms are a list, with entries added and removed one at a time. Its readings and compound parts are still
  comma separated text. *The kanji's radicals and related kanji are chips since 2026-11-10 (slice 10), and its primary
  vocab are typed as names, as compound parts are.*
- ~~Parts of speech are free text, and audio is raw `[sound:…]`.~~ *As of 2026-11-10, parts of speech are chips, with a box
  offering only those JAStudio knows (`PartsOfSpeechEditorViewModel`), and audio is a list of files, each with a button
  playing it (`AudioListEditorViewModel`).*
- ~~Related vocab can't be edited: its raw JSON text box went with the vocab editor dialog, and a proper editor is
  still to come.~~ *Since 2026-11-09 (slice 8c), the vocab editor's "Related" tab has chips with a box offering the
  corpus's vocab (`VocabRelatedEditorViewModel`).*
- ~~Kanji readings are edited as HTML.~~ *As of 2026-11-10, a kanji's on, kun and nanori readings are chips, each primary or
  secondary (`KanjiReadingListEditorViewModel`).*
- The source fields are editable and get saved back.

## Target model principles (tentative)

1. **The JSON mirrors the domain model.** Every concept with meaning has its own JSON structure. No
   in-string-micro-syntax for anything the code interprets. Rich text that is only displayed stays text.
2. **Store facts, not conclusions.** No persisted-derived-data, except caches that are expensive to recompute
   and named as caches (`parsingResult`), and derived data kept on purpose: `sentenceCount`, whose changes in the diff show
   what a change did, and for now the generated tags derived from corpus data (slice 6, 2026-11-08).
3. **Tags hold only labels the domain does not interpret.** Anything the code reads or reasons about is a
   typed field.
4. **Nothing in the corpus is there for Anki.** The Anki-projection derives what Anki needs, in `JAStudio.Anki`.
5. **The corpus is shared language data; student-data stays out.** That covers the studying status, priority and
   every other student-tag. Student-data belongs with the scheduler (Anki) or in a per-student store.
6. **Editors edit the model, not the storage.** Each concept gets a control that fits it: a list with an
   "owned" checkbox, a vocab picker, a reading list with a primary toggle. Derived values are shown read-only.

## Target shapes (sketches, not specifications)

The key names are placeholders that follow the camelCase serializer of the time: since 2026-12-01, Compze's serializer
writes them in PascalCase. Each domain type's final name should drive its JSON key, not the reverse.

Before a note's own keys, its file holds the note's version, `"$version": 7`, which Compze's memory image state store
writes: how many changes the note has been through. *(Since Compze 0.126.0-alpha, 2027-01-01, decided by Magnus. Each
file that had none got version 1 on the same day, in the corpus repository's commit ef73193f2fa.)*

### Vocab

```json
{
  "id": "00b4a087-8057-41b4-9172-c17752e65455",
  "question": { "text": "剥ぐ", "disambiguation": "" },
  "corpusAnswer": "",
  "readings": ["はぐ"],
  "forms": [
    { "text": "剝ぐ", "isOwned": true }
  ],
  "compoundParts": { "primary": [{ "text": "見", "disambiguation": "" }, { "text": "出す", "disambiguation": "masu" }], "alternative": [] },
  "partsOfSpeech": ["godan verb", "transitive verb"],
  "register": [],
  "usuallyWrittenInKana": null,
  "explanation": { "short": "", "long": "" },
  "mnemonic": "",
  "matching": {
    "requiredOrForbidden": { "godan": "required", "ichidan": "forbidden" },
    "flags": ["isInflectingWord"],
    "rules": { "prefixIsNot": [], "suffixIsNot": [], "surfaceIsNot": [], "yieldToSurface": [], "requiredPrefix": [] }
  },
  "relatedVocab": {
    "ergativeTwins": [{ "text": "剥がれる", "disambiguation": "" }],
    "derivedFrom": null,
    "perfectSynonyms": [], "synonyms": [{ "text": "剥ぐ", "disambiguation": "" }], "antonyms": [], "confusedWith": [], "seeAlso": []
  },
  "technicalNotes": "",
  "references": "",
  "sourceData": { "answer": "to tear off; to peel off", "mnemonic": "…", "readingMnemonic": "…" },
  "tags": []
}
```

`forms` holds only the forms besides the question. The question is always a form, and always owned, so it isn't
repeated there. *(Already so in today's files, since 2026-11-06.)*

`ergativeTwins` is a list, kept mutual as `synonyms` and `antonyms` are: adding or removing a vocab's twin adds or removes
the vocab as the twin's twin too. *(Since 2026-11-09, agreed with Magnus. It was one text, `ergativeTwin`, which couldn't
hold a verb with two counterparts, such as 起こす for both 起きる and 起こる, nor a verb whose kana and kanji spellings are
vocab of their own, such as かける and 掛ける for 掛かる: 24 of its 242 links went one way only.)*

**`forms` and `compoundParts` are as above since 2026-11-08 (slice 1).** A form's text is unique within a vocab. The
primary compound parts are the vocab split into words, in order, and a word may repeat (`どいつもこいつも`). The
alternative ones are a set of words from other ways of understanding the vocab (Magnus, 2026-11-08): stored in a fixed
(ordinal) order, and never a word that's also a primary part, since it would add nothing. `VocabNoteCompoundParts.Alternative`
applies that rule when read, so typing the primary parts can't drop an alternative part on the way.

What disappears from vocab JSON:

- `activeAnswer` and `sentenceCount` (persisted-derived-data);
- `audioB`, `audioG`, `audioTTS`, `image`, `userImage` (media; see [Media](#media-open));
- every configuration tag, which moves into `matching`, `register` and `source`.

**`usuallyWrittenInKana` is as above since 2026-11-08 (slice 4b):** true, false, or null while undecided, placed after
`register`. It replaced the tags `_uk` (true) and `_disable_uk` (false); the three vocab with both, つづり, ていく and いく,
became true, since `_disable_uk` had no effect once `_uk` was set. While it's null, generating the vocab's data may set it
to true, and once it's decided it's never changed automatically (Magnus, 2026-11-08). The editor shows it as Undecided,
Yes and No, and true shows as "uk" on the vocab page and in the sentence breakdown. **Found while doing it:** the
dictionary half of the automatic decision never runs. Its condition is that the vocab has no parts of speech, but an
empty parts of speech parses as `{""}`, never an empty set, so only a kana-only question without readings sets it. That's
been so since before the slice, which kept it as it was. *Slice 7b removed that never-running branch, which also filled
the vocab's parts of speech from the dictionary, to keep behaviour as it is now that parts of speech can be empty: see 7b.
It came back on 2026-11-09 (Magnus), but only when JAStudio creates a vocab: see 7b.*

**`register` and `matching` are as above since 2026-11-08 (slice 4a).** `register` is placed after `partsOfSpeech`.
`requiredOrForbidden` holds only the require/forbid rules that are set, each under its name (`RequireForbidFlagField.Name`),
so a rule can't be both required and forbidden. One vocab had both tags, which the old code read as failing every match:
笊, the noun, now forbids irrealis, which the auxiliary `ざる:masu` requires. The flags, the register and the rules' sets are
written in ordinal order. A name JAStudio doesn't know fails loudly when the vocab is read, since saving would lose it.
`isCompositionallyTransparentCompound` is a matching flag because only matching reads it, though the editor shows it
under Metadata. `matchWithPrecedingVowel` is a to-do flag that nothing reads and no vocab has.

Parts of speech are harmonized to one spelling per part during migration.

**Checked (2026-11-06):** vocab `sourceMnemonic` and `userMnemonic` are not overridable-text. The vocab card
(`VocabMnemonic.razor`) shows only the user mnemonic, with no fallback to the source mnemonic, which appears
only in the editor. So they're two separate fields, unlike the kanji mnemonic (`KanjiNote.ActiveMnemonic`
falls back). *2026-11-08: no mnemonic falls back to the source's any more; see
[Overridable-text without a type](#overridable-text-without-a-type).*

### Kanji

```json
{
  "id": "…",
  "kanji": "突",
  "corpusAnswer": "sudden/abrupt | stab/thrust/pierce/prick",
  "readings": {
    "on":     [{ "kana": "とつ", "isPrimary": true }],
    "kun":    [{ "kana": "つ",   "isPrimary": true }],
    "nanori": []
  },
  "radicals": ["穴", "大"],
  "mnemonic": "",
  "primaryVocab": [],
  "similarMeaning": [],
  "confusedWith": ["空"],
  "references": "",
  "sourceData": { "answer": "Stab, Thrust, Sudden", "meaningMnemonic": "…", "readingMnemonic": "…", "meaningInfo": "…", "readingInfo": "…" },
  "tags": []
}
```

**Checked (2026-11-06):** `<primary>` also marks the primary meaning in the source answer, but no code reads
it there. Only the readings are parsed (`KanjiNote.PrimaryReadingPattern`). So the source answer is rich text
from the source, like the WaniKani markup in mnemonics, and stays text.

### Sentence

```json
{
  "id": "…",
  "corpusQuestion": "",
  "corpusAnswer": "",
  "comments": "",
  "reading": "…",
  "sourceData": { "question": "…", "answer": "…", "comments": "", "externalId": "…" },
  "configuration": {
    "highlightedWords": ["強制"],
    "incorrectMatches": [{ "word": "思える", "index": 11 }],
    "hiddenMatches": []
  },
  "parsingResultCache": { "sentence": "…", "parserVersion": "…", "parsedWords": [] },
  "tags": []
}
```

The sentence shape is already close. What changes:

- `activeQuestion` and `activeAnswer` go (persisted-derived-data);
- `audio` and `screenshot` become lists of media references (slice 9, see [Media](#media-open));
- `<wbr>` word-break hints move out of the question text into `configuration`, for example as a list of
  positions where the tokenizer must split (tentative). They're Magnus's own instructions to the tokenizer,
  set through `SentenceQuestionField.SplitTokenWithWordBreakTag`, not part of the sentence. Today they are even
  written into the source question;
- the parsing result is named as a cache.

*The last two go with the matching configuration's redesign (Magnus, 2026-11-10), as the configuration naming a vocab
`text:disambiguation` does: they're parsing's data, which the redesign reshapes anyway.*

## References between entities (word-references)

**Decided (Magnus, 2026-11-06): for now, references store the word itself, not ids,** because of the problems
ids cause when notes are deleted. That rules out option A below. ~~**Open:** option B or C, that is, whether a
rename propagates.~~ *Built 2026-11-09 (slice 8): C, word-references (`WordReference`) whose renames propagate. See slice 8 in
[Order of work](#order-of-work-tentative).*

The three options as they were weighed:

**A. note-id-reference.** Store the referenced note's id.

- Exact, and it survives renames.
- A delete leaves a dangling id that carries no information: you can't even display what it pointed to. That
  needs either cascading removal on delete or tombstones.
- It can't refer to a word that has no vocab yet.
- Merging duplicate vocab must rewrite every incoming reference.

**B. word-reference.** Store the word: the question text, plus a disambiguation when needed, as a typed value
instead of today's bare string.

- A delete is harmless. The word still exists, the reference simply resolves to nothing, and it resolves again
  if the vocab is re-created.
- It can name words that aren't in the corpus yet.
- It's readable.
- It breaks silently when a vocab's question is renamed.
- It's ambiguous when several vocab share a question and no disambiguation is given.

**C. word-reference plus rename propagation.** Option B, with renaming a vocab's question (or adding a
disambiguation) as a domain operation that rewrites every incoming word-reference.

- `NoteCache` holds the whole corpus in memory, so finding incoming references is cheap.
- It keeps B's harmless deletes and fixes B's rename weakness.
- Cost: a rename becomes a write to several notes, and shared questions still need disambiguation discipline.

**Tentative leaning: C.** In my first report I leaned towards ids. I changed my mind, for two reasons:

- Magnus's point about deletes.
- A second look at what these relationships *are*. "Synonym", "antonym", "ergative twin" and "confused with"
  are relationships between **words**. A word exists whether or not the corpus has a vocab note for it, so the
  truthful reference identifies the word, and finding the note is a lookup.

That reasoning gives one rule for the other references too:

- Kanji references (`radicals`, `similarMeaning`, `confusedWith`) use the kanji character itself, which never
  changes. That's a natural key, so text is simply right there.
- Kanji `primaryVocab` refers to words, so it gets the same treatment as vocab relationships.

*Built 2026-11-10 for the kanji (slice 10): the kanji's lists hold kanji characters, and its primary vocab word-references.*
- Forms and compound parts are spellings and words, not links to notes, so they stay text.
- Sentence `configuration` entries are words at positions, so they stay text.
- `parsingResult` keeps vocab ids, because it's a cache: a re-parse repairs any dangling id.

## Tags

After the configuration and the student-data move out, `tags` holds only corpus-tags. Navigating and editing
hierarchical tags in JAStudio is central to organizing (Magnus, 2026-11-06).

- **Difficulty** (`-::sentence::difficulty::N`, was on 48,550 sentences): **deleted 2026-11-06**, from the corpus
  and from Anki. Nothing read it.
  - It was written by JAStudio code from 2024-10-30 that sorted sentences into decks by difficulty. That code was
    deleted the same day in favor of custom auto-advance timings. The `DifficultyCalculator` still in Core is
    that replacement: it computes the auto-advance time from a card's character counts and doesn't read the tag.
  - The data agrees that it's a computed value, not a hand-tagged one. Within every episode it ranges from 1 to
    6, and it roughly follows sentence length: the median length is 5 characters at difficulty 1, 23 at 5 and
    67 at 8, with wide overlap.
- **Generated tags:** removed from the corpus. If any of them matter for searching in the Anki browser, the
  Anki-projection can still write them to Anki only. The study-state ones are student-data and are computed in
  memory from the studying status.
- **Orphaned tags:** deleted by the migration.
- **Source** (`source::…`) is a branch of the hierarchical tags.
  - The code reads it: the source is shown next to each sentence in a vocab's sentence list
    (`VocabSentencesList.razor`). The media import rules picked a note's media folder by it until they were retired
    on 2026-11-08.
  - The source tags are a tree written out as separate tags. 17,304 sentences carry several levels of one branch,
    such as both `source::wani` and `source::wani::current`, and 680 carry two unrelated sources, such as JLab
    booster plus inter. *2026-11-10 (Magnus): a parent tag beside a tag below it is gone, removed by hand: `source::wani`
    from 14,597 sentences and 72 vocab, `source::anime::girls-last-tour` from 2,706 sentences and `…::songs` from one,
    and `-::grammar-term` and two `-::TODO` tags from 8 vocab. Where a note had the parent, its source now shows the tag
    below it, such as `source::wani::current`: `JPNote.SourceTag` is the note's shortest source tag.*
  - **Open (question 9):** does the code keep reading it from the tag, or does it become a typed field? Moving
    source information out of the core corpus entirely (`media-storage-and-import.md`, "Source-Revealing Tags")
    remains a separate, deferred decision.
- **Priority** (`-::priority::…`, about 48,500 sentences): **decided 2026-11-06, student-data, not corpus.** It
  records Magnus's preferences, such as preferring sentences from Natsume's Book of Friends, not facts about the
  sentences. Priority most likely stays.
  - **What it's used for:** only a vocab's sentence list. Its number is one of the keys the list is sorted by,
    after highlighted, studying, displayed and has-an-answer, and the list shows only the first 30 sentences.
    "high" or "low" in the tag colors the sentence's source label. As the corpus grows, this ordering decides
    which sentences a vocab shows.
  - **Leaning:** read it from the Anki notes' tags when JAStudio loads, as the studying status is. The loader
    already reads every Anki note's `jas_note_id` (`StudyNotesInAnkisDatabase`), and the tags are in the
    same row. *The Anki-projection stopped replacing the Anki note's tag list on 2026-11-10: it writes no tags at all
    ([the two sets are separate](#the-corpuss-tags-and-ankis-tags-are-separate-magnus-2026-11-10)).*
  - **For later:** a corpus note with no Anki note has nowhere to carry a priority tag. The alternative then is a
    per-student priority table keyed by source tag prefix, resolved by longest prefix, the way
    `MediaImportRuleSet` resolves import rules. The data supports that: every note with a priority tag also has
    a source tag, 17 distinct priority tags are spread over 143 source tags, and only 4 source tags carry more
    than one priority tag. The name part of a priority tag is just a label, and is sometimes wrong:
    `source::anime::girls-last-tour` notes carry `-::priority::high::011_Natsume_01`.
  - **Done (2026-11-10), after all:** read from the study-notes' tags, below `anki::`, once JAStudio stopped writing
    tags into study-notes ([the two sets are separate](#the-corpuss-tags-and-ankis-tags-are-separate-magnus-2026-11-10)).
    *What follows is the deferral it ended.*
  - **Deferred (Magnus, 2026-11-10), with slice 5:** moving it out means reading it from the Anki notes' tags and
    JAStudio no longer owning the Anki note's tag list, partly a two-way sync, which the settled rules argue against.
    The leak it was to stop, a rebuild in the Anki profile for importing rewriting the study-state tags, went with those
    tags in slice 6. With Magnus the corpus's only user, it costs more than it buys. It comes back when the corpus gets a
    second user, or notes without an Anki note.

### The corpus's tags and Anki's tags are separate (Magnus, 2026-11-10)

**JAStudio writes no tags into a study-note, and stores no tag of Anki's in the corpus.** A note's tags are the
corpus's, edited in JAStudio. A study-note's tags in Anki are the student's: Anki's own `leech` and `marked`, and any
tag added in Anki. JAStudio is to read Anki's tags, for filtering, ordering by priority and searching in JAStudio, but
never store them (Magnus: "I could do all complex filtering and searching I need in jastudio then").

**Why:** until 2026-11-10 the Anki-projection replaced a study-note's whole tag list with the note's tags on every write
(`JPNoteDataShim`), so a tag added in Anki, by Anki or by hand, was gone at the next write. Not one study-note had
`leech`, after years of reviews, which that would explain. It broke the principle that JAStudio is the master of the
notes and Anki only of a student's studying. Found when `list_the_study_notes_that_differ` (`jastudio-mcp.md`) showed
21,236 study-notes carrying tags the corpus had dropped.

- **Done (2026-11-10):** the Anki-projection writes only the fields (`JPNote.StudyNoteFields`), and the comparison of
  study-notes compares only them. Anki's `marked` (on 2 notes) left the corpus, and so did the student-tags
  `legacy_scheduling`, `_only_studying_listening`, `active_kanji` and `preparing-cards` (10,996 notes; Magnus). Anki
  keeps them all on the study-notes, but for one JLab sentence with no Anki note.
- **Next, whenever it suits (Magnus):** a cleanup drive removing from Anki the corpus-tags JAStudio wrote there, including
  the tags the corpus no longer has, on 21,236 study-notes. It keeps the student-tags, which JAStudio wrote there too
  (priority, `legacy_scheduling`, `_only_studying_listening`, `active_kanji`, `preparing-cards`), and any tag of Anki's,
  such as `marked`: which tags are JAStudio's can't be told from whether the corpus still has them.
  *Done 2026-11-10, with Magnus's word on the list, after he backed up the collection:* 24 branches below `anki::` deleted
  in Anki with `delete_a_tag_branch`, one Anki operation each: `_uk`, `_disable_uk`, `_tts_audio`,
  `fixed_primary_readings`, `tmp`, every branch below `-::` but `-::priority`, and every branch below `source::` that
  JAStudio's notes had. `source::jlab` was removed from the study-notes only, one tag below it at a time, since 2 notes of
  the note type `JlabInfoNote` have `source::jlab::beginner` too. Every note that had a branch in Anki had it in the
  corpus too, but for `_uk`, `_disable_uk`, `_tts_audio` and most of `-::vocab`, which the corpus had dropped on purpose
  (Magnus: "It is all now in better structured form in the notes"). Left in Anki: priority, `legacy_scheduling`,
  `_only_studying_listening`, `active_kanji`, `preparing-cards` and `marked`, and other note types' `source::jo-mako-grammar`
  and `source::grammar`. Anki keeps the deleted tags in its tag list until Clear Unused Tags (or Check Database).
- **Done (2026-11-10): JAStudio reads Anki's tags, below `anki::`** (Magnus's idea: "putting all the anki tags under
  anki:: and otherwise treating them the same as other tags except them being readonly and in-memory only"; no longer
  read only since 2026-11-10, see the next item). A note's
  Anki tags (`JPNote.AnkiTags`) are read with the studying statuses as the collection loads, held in memory, never stored
  and never changed in JAStudio; a change made in Anki shows at the next load. A person browses and searches them with
  the note's own tags (`JPNote.AllTags`): the search, the tag tree, the paths a search condition offers, the search
  results and the note's tags editor, which shows them dimmed, without a remove button. No tag of a note's own can be
  in the branch, and the branch is never renamed or deleted (`Tags.Anki`). It came before the cleanup drive after all:
  until then the branch also mirrors the corpus-tags JAStudio wrote into Anki, such as `anki::source::…`, but the noise
  stays in one branch, and shows what the cleanup has to do. *Done 2026-11-10: a change to them in Anki during a session
  shows at once, see `tags.md`.*
- **Decided (Magnus, 2026-11-10), built 2026-11-10: JAStudio changes Anki's tags too,** with the same features as for a note's
  own tags (Magnus: "jastudio is the only place I have all the information to work effectively with them. So feature
  parity for working with anki tags would be quite nice"). They stay the student's, stored only in Anki: JAStudio writes
  a change to the study-note's tags in Anki.
  - **Renaming and deleting a tag below `anki::` works as in Anki: on every Anki note with the tag** (Magnus,
    2026-11-10), not only on JAStudio's study-notes: "renaming and deleting working the same way they would in anki is
    the most intuitive and simple for me. If in doubt, I have to check in anki, but I don't end up with strange
    in-between results and having to do the work twice". Anki's `col.tags.rename(old, new)` and `col.tags.remove(tags)`
    do it, children included, each one call to Anki's backend; adding and removing a tag on given notes are
    `bulk_add` and `bulk_remove`, though `bulk_remove` takes the tags below the tag too (see "Built" below). They run as
    Anki operations, so Anki's undo covers them, and the headless JAStudio refuses them. The `anki` branch itself is still never renamed or deleted.
  - **What that means for the cleanup drive:** 793 Anki notes of other note types, such as Jo Mako's grammar notes, have
    tags too (counted 2026-11-10 on a copy of the collection): `source::jo-mako-grammar` (370), `legacy_scheduling`
    (202), `source::grammar` (181), `-::priority` (2) and `source::jlab` (2). Deleting `anki::source` would strip theirs,
    so the cleanup deletes the branches below `source` that are JAStudio's, unless Magnus decides otherwise then. Anki
    keeps a tag in its tag list until `clear_unused_tags` (what Check Database does) drops it: run it after the cleanup.
  - *Built 2026-11-10:* `AnkiTagChanges` makes each change through `ISRSTagOperations`, which `AnkiTagOperations`
    implements with Anki's `bulk_add`, `find_and_replace` (removing exactly the tag: Anki's `bulk_remove` removes the tags
    below it too, and Magnus chose on 2026-11-10 that removing a tag works as for a note's own tags, "definitely safest"),
    `rename` and `remove`, each announced to Anki's windows as Anki announces an operation (`on_op_finished`), so its undo
    menu and browser follow it. Then JAStudio reads the
    study-notes again itself, and the hook leaves out that operation (`JASTUDIOS_OWN_OPERATION`). Every place that
    edits tags handles both kinds: the note's tags editor, Ctrl+T and Ctrl+Shift+T on a tab, the tag picker, the
    selection's Add and Remove a tag (`BulkNoteChanges`), the tag tree's Rename and Delete, and the MCP server's
    `add_a_tag_to_the_notes_found` and `remove_a_tag_from_the_notes_found`. The rules are in `tags.md`, "Rules". The
    priority tags' branch keeps its name, since JAStudio finds the priorities by it (`Tags.PriorityBranch`).
- **Decided, not built (Magnus, 2026-11-10): JAStudio re-reads the Anki state, and only it, whenever Anki's may have
  changed.** *Since 2026-11-15 it re-reads at a sync a person starts, and Anki no longer tells it of what changed: of
  what is described below, `follow_the_study_notes_in_anki.py`, `CatchingUpWithAnki`'s re-read after each operation
  and `StudyNoteWrites` are gone, and JAStudio writes the study-notes at a sync only. See
  `moving-jastudio-out-of-anki.md`, "Part 4 as built".* The Anki state is all JAStudio takes from Anki, through `ISRSStudyNotes.ReadAll`: which Anki note is each
  note's study-note (the id mappings), the studying statuses of the study-notes' cards, and the study-notes' tags.
  Nothing else depends on the Anki profile or on a sync: the corpus and its media layer live in the source checkout, the
  configuration is JAStudio's own, and JAStudio only writes a study-note's fields, never reads them back but for its id.
  - **When:** after every Anki operation that changed notes, undo and redo included (Anki's own undo, not a text box's
    undo in Anki's editor, which isn't an operation), after a sync, and when a profile opens. In the background, one
    re-read at a time, announcing through `JPCollection.StudyNoteChanged` only the notes whose study-note differs. It
    replaces the hook's scan of the notes changed since it last looked (`follow_the_tags_of_the_study_notes.py`), which
    misses an undo, since undo restores a note's modification time. *Done 2026-11-10 for Anki operations, undo and redo
    included, which run as operations: `follow_the_study_notes_in_anki.py` asks for `JPCollection.ReadTheStudyNotesFromTheSRSAgain`,
    in the background, one read at a time (`BackgroundRefresh`). It reads as the load does (`StudyNotesInAnkisDatabase`):
    through Anki's own connection since 2026-11-10, see the undo fix below.*
    - *Fixed 2026-11-10, after Magnus found it live: the re-read showed the load's progress window, and it looped.*
      Anki's editor saves its note each time typing pauses, and each save is an operation that changed notes. The
      progress window took the focus from the editor's field, the editor saves its note when its field loses the
      focus, and that save started the next re-read, until another note was selected. The re-read now shows no
      progress. It still runs after each such save, in the background.
    - *A sync announces itself, 2026-11-10:* once a sync finishes, Anki fires `operation_did_execute` with every kind
      of change flagged (`mw.reset()` after `sync_did_finish`, in `_sync_collection_and_media`), as its own screens need
      it to. JAStudio's own catch-up after a sync made a second re-read, so a sync no longer has one: the hook's re-read
      is the sync's.
    - *Fixed 2026-11-10, after Magnus found it live: "database disk image is malformed", then on every edit, until
      Anki restarted.* Every read of Anki's database left its connection open, and Microsoft.Data.Sqlite's pool took
      each back once it was garbage collected, and handed it to a later read. Opened as immutable, the only way past
      Anki's exclusive lock, a connection never notices the file change: it read the pages it had cached before Anki
      changed them, so wrong data, or SQLite's "malformed" from then on. Reproduced on copies of collections: through
      a reused connection, every read failed, or read wrong tags without failing; through a new connection per read,
      none. The bug was as old as the loaders, which is why Magnus saw it now and then after a sync before; a re-read
      after every save made it show within minutes. A read of the file now pools no connection and closes each with
      its read (`AnkiCollectionFile`, `When_the_study_notes_have_been_read_from_an_Anki_collection_file`). Since the
      undo fix below, only the headless JAStudio reads the file. What remains there: a read that meets Anki writing
      into the file itself, which Anki does only when it checkpoints, after big writes such as a sync, can still fail
      or read wrong data, that once.
    - *Fixed 2026-11-10, after Magnus found it live: Anki's Edit > Undo did nothing after any change, Anki's own
      included.* Before each read of the file, JAStudio had Anki checkpoint its write-ahead log into it
      (`PRAGMA wal_checkpoint` through `col.db`), and Anki discards its undo history whenever anything but a SELECT runs
      through `col.db` (`is_dql` in Anki's `rslib/src/backend/dbproxy.rs`). With a re-read after every operation, undo
      never had anything to undo. Anki has no way to checkpoint that keeps undo: its own checkpoint runs only as it
      makes a backup or closes the collection. So JAStudio inside Anki now reads Anki's database through Anki's own
      connection, with SELECTs only (`AnkisOwnConnection`), which see Anki's latest changes without a checkpoint, and
      the headless JAStudio reads the file with the same SELECTs (`AnkiCollectionFile`), both through
      `AnkiCollectionDatabase`. Each read is one SELECT whose value is a JSON array SQLite builds, of one object per
      row, which .NET deserializes: converting each value from Python to .NET costs far more than one string (20 to
      185 ms a read rather than 4 to 15, on a copy of Magnus's collection), and SQLite's JSON holds any text a field
      may. The import's reads and the MCP server's study-note comparison go the same way. Magnus checked it live the
      same day: "undo in anki works and things are nice and fast. Major improvement."
  - **Cost, measured 2026-11-10 on a copy of the collection:** reading every study-note's tags takes about 40 ms for
    80,512 notes; the hook's scan takes 13 ms, since Anki has no index on a note's modification time. If the whole
    re-read is cheap enough, it may also replace the separate ways JAStudio follows a card suspended and a study-note
    deleted in Anki: measure first. *The whole re-read, through Anki's own connection, measured 2026-11-10 on a copy of
    Magnus's collection (79,719 study-notes, 159,461 cards): about 300 ms, of which about 125 ms is Anki reading and
    Python handing over the JSON, about 90 ms deserializing it, and about 80 ms building what the notes take from it.
    Reading the file as before took about 340 ms, plus the checkpoint: its join of the cards with the templates, for
    their names, alone took 200 ms, so the cards are now read on their own, and each card's template name looked up
    from its note type.*
  - **A sync and a profile switch no longer load the corpus again** (today `ClearCaches`, then `ReloadFromBackend`). The
    notes stay the same objects, so open tabs keep their state. Magnus doesn't rely on a sync to take in changes made to
    the corpus checkout by hand: Local Actions > "Reload the collection from disk" and the live fast-forward tool do that.
    When a profile closes, JAStudio forgets the Anki state and keeps the notes; when one opens, it reads that profile's.
    *Done 2026-11-10: `CatchingUpWithAnki` re-reads the study-notes after every Anki operation that changed notes, a
    sync's included, and as a profile opens, and loads the collection the first time instead. It does so only while
    JAStudio may use Anki's collection: while a profile is open and no sync is under way. Anki syncs as a profile
    closes, when set to, and that sync's operation then re-reads nothing. A profile closing forgets nothing after all:
    the re-read as the next one opens replaces what JAStudio held of the study-notes anyway.*
  - **During a sync JAStudio writes no study-notes**, since today's emptied collection no longer keeps a person from
    editing then, and a full sync replaces Anki's collection: it writes those of the notes changed meanwhile once the
    sync is over. How Anki handles a write during a sync isn't known yet. *Done 2026-11-10: `StudyNoteWrites` holds them
    from a sync's start, or a profile's closing, until the next catch-up, and makes each held note's write once, after
    the catch-up has read the study-notes, so that each goes to the Anki note the open collection has for it. Creating a
    study-note and suspending or unsuspending cards from JAStudio aren't held: they were possible during a sync before too.*
- **Decided, not built (Magnus, 2026-11-10), in this order:**
  1. A creating command that opens a vocab that existed already, rather than create one, says so in a simple dialog
     ("could be very confusing without information about what happened"). *Done 2026-11-10: the creating methods give back a
     `CreatedOrExistingVocab`, and `WorkspaceWindow.OpenTheVocab` shows a `MessageDialog` when it existed already.*
  2. A note's tab shows a change to its study-note (`StudyNoteChanged`) at once, as it does an update of the note: today
     it shows only when the tab opens again. *Done 2026-11-10: `NoteTabViewModel` follows `StudyNoteChanged`.*
  3. The re-read of the Anki state, above. *Done 2026-11-10.*
  4. Changing Anki's tags in JAStudio, above. *Done 2026-11-10.*
  5. The cleanup drive, with Magnus's word before anything is removed, then `clear_unused_tags`. *Done 2026-11-10, see
     above.*
  6. The orphaned study-note of the deleted jamdict ましょうか: deleted in Anki's browser, or by a live MCP tool that deletes
     the study-notes whose note is gone. *Done 2026-11-10: Magnus deleted it in Anki's browser (Anki note 1767941451785, one
     suspended card, never studied). It was the only study-note of no note; `list_the_study_notes_that_differ` now lists
     them, rather than counting them.*
- **Priority is an Anki tag:** JAStudio reads it from `anki::-::priority::…` (`Tags.PriorityFolder`), to order a vocab's
  sentence list and color its source labels (`JPNote.PriorityTagValue`, `JPNote.GetMetaTags`), and it leaves the
  corpus. The one sentence with no Anki note loses its priority, medium.

### Student-tags and corpus-tags

How today's tags split, as read on 2026-11-06 (the numbers count notes):

- **Student-tags:**
  - priority (about 48,500 sentences): *an Anki tag since 2026-11-10, read below `anki::`;*
  - ~~`legacy_scheduling` (9,355)~~ *left the corpus 2026-11-10;*
  - ~~`_only_studying_listening` (1,065 sentences)~~ *left the corpus 2026-11-10;*
  - ~~Anki's `marked` (2)~~ *left the corpus 2026-11-10: it's Anki's;*
  - ~~the kanji tags generated from what is studied~~, such as `-::kanji::studying-vocab`: *gone since 2026-11-08 (slice 6),
    with the code that generated them.*
  - ~~`active_kanji` (1,531 kanji)~~ and ~~`preparing-cards` (20)~~ *student-tags (Magnus), left the corpus 2026-11-10.*
- **Not yet classified:** `tmp` (18), `-::TODO…` (about 40).
- **Corpus-tags:**
  - `source::…`;
  - labels about the words, such as `-::counting`, `-::formal-noun`, ~~`_uk`~~ *(the vocab's `usuallyWrittenInKana` since slice 4b)*;
  - `_tts_audio` and `fixed_primary_readings`;
  - ~~the matching configuration~~, *moved out of tags 2026-11-08 (slice 4a), with the register*;
  - the generated tags that don't depend on studying: *kept as derived data for now (slice 6, 2026-11-08), until JAStudio's
    search can compute them.*

## Media (Open)

**Decided (Magnus, 2026-11-10): the corpus keeps its media references, as data rather than Anki's markup.** The goal that
the corpus hold no media references came from the sidecar design; with media working by file name alone, a note is the
only place that says which files are its. The Anki-projection writes the `[sound:…]` markup Anki needs. The Forvo files'
move to `commercial-01` comes along (see [TTS audio](#tts-audio-only-what-we-know-for-sure-is-tts-magnus-2026-11-08)).
What becomes of the vocab's three audio slots is settled in the slice, from the data. That settles the three guesses
below. *What follows the survey is history.*

### The survey (2026-11-10)

- **Every file a note references is in the media layer,** but one: 甘ったるい's web image `zhoti610522.jpg`, whose `img`
  tag's alt text holds `>`, so the media import, and this survey, read the tag short and missed its file name. Found and
  added from Anki's media folder later on 2026-11-10. 15 files there are referenced by no note.
- **References per field:** vocab `audioB` 12,802 vocab, `audioG` 6,744, `audioTTS` 14,718, `image` 477, `userImage`
  516; sentence `audio` 49,162 (every sentence, always exactly one file), `screenshot` 34,454; kanji `image` 71.
- **A field often holds several files:** 216 vocab `audioB`, 163 `audioG`, 7 `audioTTS`, 82 `userImage`, 7 kanji
  images, 7 screenshots. Between them, and around them: `,`, `<br>` and `&nbsp;`. The same file twice in one field (3)
  or in two fields of one vocab (34). 愛しい's `audioTTS` is just `u`.
- **Which audio is TTS,** by the rules above (a file name proving a TTS voice for vocab; the tag or a TTS file name for
  sentences):

  | Field | TTS | Not TTS |
  |---|---|---|
  | vocab `audioB` | 1,099 (844 Azure, 222 `ATTS`, 33 Google) | 11,929 (211 of them Forvo, 3 unproven) |
  | vocab `audioG` | 5 | 6,911 (23 Forvo) |
  | vocab `audioTTS` | 14,708 (3 JAStudio's own) | 16 (2 Forvo, 11 unproven, 3 others) |
  | sentence `audio` | 14,653 | 34,509 |

  So a vocab has: no audio (476), only TTS (15,760), only recordings (11,731: one 4,996, two 6,562, three or more 173),
  or both (37). In 11 of them a TTS file in `audioB` comes before a recording.
- **`_tts_audio`:** on 14,607 sentences, each with a HyperTTS file, and 46 more have one untagged: all 14,653 count as
  TTS. On 245 vocab: 221 `ATTS`, 13 proven HyperTTS and 12 not TTS (4 of them Forvo).
- **Images:** most carry an `alt` text, the title of the web page the image was found on: 490 vocab `userImage` images,
  16 `image`, 50 kanji, 3 screenshots. 13 carry a height. Some alt texts hold `<` and `>`, so a migration must parse the
  HTML properly. Vocab `image` is mostly Core 2000's (462 of 477; the rest web images), `userImage` Magnus's own: pasted,
  from the web, AI. **Neither is shown anywhere:** JAStudio's vocab and kanji pages show no images, and the study-notes
  carry none. Sentence screenshots show on the sentence page.
- **In the media layer:** 824 file names are in two folders, with the same content: 431 Core 2000 images in both
  `commercial-01/vocab/core2000/images` and `commercial-02/studying/core2000/images`, 45 images in both
  `commercial-01/vocab/wani/user-image` and `free/AI/kanji/images`, and smaller groups. Which folder is right decides the
  copyright partition, so which copy goes is a question per group. 3 HyperTTS files are in `media/vocab/TTS`, outside the
  three folders. `media/free/.git` points git at the old `free` repository's data, as `media/.git` did. *Later on
  2026-11-10, 186 of the copies in `free/` went, with the files there not proven ours: see
  [Whether a file is ours](#whether-a-file-is-ours-magnus-2026-11-10).*

### Facts about a file, and the files several notes share (2026-11-10)

Magnus wants a voice's gender kept where it's known (users prefer one gender or the other), and audio from a provider told
from audio we made: TTS, or his own recordings. Those are facts about each file, not about the field holding it: WaniKani's
two slots held 1,099 TTS files, and 4 vocab had WaniKani's male and female files swapped (fixed, 0ef0216698). Known per
file: whether it's TTS and its voice (proven by name), the voice's gender (WaniKani's `_b`/`_male` and `_g`/`_female` names,
and TTS voices), an image's alt text. Unknown: the gender of Core 2000's, Yomitan's, Forvo's and the anime decks' audio.
The 58 references to `rec<number>.mp3` are recordings made with Anki's recorder, not Magnus's voice (Magnus): 33 are on
lyrics sentences, most likely recordings of the song.

**Where the facts live (agreed with Magnus, 2026-11-10): on the notes' references,** rather than with the files in the
media layer (Claude's first proposal), because of why the sidecars were dropped (Magnus): a note's JSON holding
everything about it keeps diffs readable. 1,009 files are used by more than one note, so a fact is repeated on each, but
each was shared on purpose and its facts are the same everywhere:
- 522 between a sentence and a vocab, nearly all Core 2000's: each word came with an example sentence, and both got the
  same image (about 455), some the same audio (about 70);
- 377 between vocab with different questions: one word as several vocab, such as 故 and ゆえ, 何処 and どこ, 片づけ and
  片付け, and Yomitan audio reused for similar words;
- 58 between a kanji and its vocab: Magnus's images, such as one for 助, 助ける and 助かる;
- 27 Core 2000 screenshots shared by sentences with different texts, 21 between vocab differing only in their
  disambiguation, 3 across all three note types, 1 between two copies of one sentence.

A corpus-validity check can catch the same file with different facts on different notes.

**Where a file came from isn't in its path either:** the media import rules picked a file's folder by the source tag of
the note it came in on, so `commercial-01/vocab/wani/user-image` holds 377 images Magnus found on the web for WaniKani
vocab. Magnus doesn't want whether a file is ours known only from its path: settled by `isOurs`, below.

### The shape (agreed with Magnus, 2026-11-10)

**Media the note's source gave it is the note's source data; media added since is the corpus's own,** as slice 3 split
the texts. Only an import writes source data. JAStudio's TTS writes only the corpus's own.

```json
"sourceData": {
  "answer": "complaint/grumbling/objection | phrase/words/expression",
  "audio": [ { "fileName": "文句_b.mp3", "voiceGender": "male" },
             { "fileName": "文句_g.mp3", "voiceGender": "female" } ]
},
"audio":  [ { "fileName": "hypertts-….mp3", "isOurs": true, "isTextToSpeech": true, "textToSpeechVoice": "Azure ja-JP-NanamiNeural", "voiceGender": "female" } ],
"images": [ { "fileName": "kv_right_img.jpg", "altText": "変化するオフィス出社率…" },
            { "fileName": "OIG3.LbmpkxItYdQ4ri_FToRK", "isOurs": true, "altText": "拡張" } ]
```

- **Where each file came from is where it sits:** in source data, from the note's source; in the corpus's own, added
  since: TTS, or brought in from elsewhere, such as Yomitan audio added to a WaniKani vocab, a Forvo recording, a web image,
  a screenshot Magnus pasted, or WaniKani audio on a vocab derived from a WaniKani one. "The corpus's own" means added
  since the source, not owned by us: whether a file is ours is a fact of its own, `isOurs`. Naming where a brought-in file
  came from (Yomitan, Forvo, a web page) is left out for now: the file names prove most of it, so it can be added later
  from the same data.
- **The lists:** vocab `audio` and `images`, sentences `audio` and `screenshots`, kanji `images`; each in source data and
  in the corpus's own. Kanji have no source media: all their images are pasted or from the web.
- **The facts:** `isOurs` only when proven (below); `isTextToSpeech` only when proven, by the rules above (for a
  sentence, a TTS file name proves it, so its voice may stay unknown); the TTS voice when proven; the voice's gender when
  known (WaniKani's file names, TTS voices); an image's alt text. A fact not known is left out of the JSON rather than
  written as null. Which of `Audio_b` and `Audio_g` held a recording says nothing about its voice, except through
  WaniKani's file names: putting one into `Audio_g` never meant a female voice (Magnus, 2026-11-10). So the slots
  aren't kept; the order is. `isTextToSpeech` replaces the
  `_tts_audio` tag, which goes, from `Tags` too; the vocab's sentence list marks a sentence with TTS audio from its audio.
- **How the migration decides source data:** a file is the source's when it's the kind of file the note's source gives:
  WaniKani's files on a vocab tagged `source::wani`, Core 2000's on Core 2000 notes, Yomitan's on vocab created through
  Yomitan, a deck's audio and frames on its sentences, the `rec` recordings on the lyrics sentences (Magnus). Everything
  else is the corpus's own. The cases no rule fits are listed for Magnus rather than guessed. `isOurs` goes on proven TTS
  and on the AI images below, never from a file's folder.
- **A note's preferred audio** is a recording before TTS, and among recordings the source's first. The Anki-projection
  writes a vocab's first recording into `Audio_b`, its other recordings into `Audio_g` and its TTS audio into `Audio_TTS`,
  so the card templates, which play the recordings, else the TTS, behave as before; a sentence's preferred audio goes into
  `Audio Sentence`. Two changes to what Anki plays follow, both accepted (Magnus, 2026-11-10):
  - 58 vocab have recordings both from their source and added since. On 24 of them Magnus put an added one first (on 34
    the source's), so on those 24 Anki plays another file first. **The direction, later (Magnus):** for vocab, a file of
    ours (`isOurs`) by default before any from a source, which is someone else's; for sentences from anime and the like,
    the real audio whenever possible.
  - 16 files in `Audio_TTS` aren't proven TTS, so they count as recordings: on a vocab with other recordings, they play
    too.
- **JAStudio's TTS** replaces the note's own TTS audio.
- **The editors** show both lists and can remove from either, a correction; adding media by hand is a feature of its own,
  later. It asks whether a file is ours, the answer no unless changed; and it can mark a file already there as ours, for
  any that are but can't be proven, if one is worth the effort (Magnus).
- **Dropped (Magnus, 2026-11-10), nothing of value:** the sizes on 12 images, the separators between files, the 28
  references to a file the note already has, `_tts_audio` on the 12 vocab where it was wrong, and which of a vocab's
  `image` and `userImage` held a web image (neither is shown anywhere; source data or the corpus's own keeps what
  matters). The notes' old form stays in the corpus repository's history.
- **Checking the migration:** `diff_the_changed_notes` can't compare across a change to how notes are stored, so the
  migration reports what it put where, by kind of file and note source, with the cases no rule fits; the study-note fields
  JAStudio would write are compared with today's, which may differ only where intended; and a full rebuild after the
  migration must change nothing.

### The plan (agreed with Magnus, 2026-11-10)

1. **A tool first:** the live JAStudio's MCP server compares every note's Anki study-note with the fields JAStudio would
   write, lists the notes that differ, and writes those on request. Needed because a reload passes only notes whose
   files changed on to Anki, and none at startup, while a change of format is fast-forwarded with Anki closed. Run first
   for a baseline. *Built 2026-11-10: `list_the_study_notes_that_differ` and `write_the_study_notes_that_differ`
   (`jastudio-mcp.md`). The baseline: 16 sentences' questions differ in spaces at an end; no audio differs. It also
   showed 21,236 study-notes carrying tags the corpus had dropped, which led to the corpus's tags and Anki's tags
   becoming separate: see [Tags](#the-corpuss-tags-and-ankis-tags-are-separate-magnus-2026-11-10).*
2. **The domain model, on today's storage:** a full rebuild in the headless JAStudio's worktree first. Then the
   reference types and the lists, filled from today's fields by a temporary mapping in the converters. Everything
   moves to the lists: the Anki-projection, the web cards, using TTS audio and its dialog, the editors, the MCP's editable
   fields, `VocabCloner`, the import (into source data), deleting a note's unused files, `MediaFileIndex`. Markup is
   parsed only where Anki's crosses the boundary: the import reading Anki's fields, the projection writing them.
   Checked: the Anki comparison shows formatting only, a full rebuild changes nothing. A source commit.
   *Built 2026-11-10.*
   - **The types:** `AudioReference` and `ImageReference` (`Note/Media`), in lists of the source data and the corpus's
     own (`AudioReferenceList`, `MediaReferenceList`); `AllAudioOfANote` orders a note's audio as preferred. Anki's
     markup is read and written by `AnkiMediaMarkup` only. The temporary mapping is `TodaysMediaFields`: a vocab's audio
     is all the corpus's own, its `audioTTS` TTS; its `image` the source's, its `userImage` the corpus's own; a
     sentence's audio TTS by the `_tts_audio` tag or a TTS file name, the corpus's own, else the source's; its
     screenshots the source's.
   - **What changed for Magnus:** the editors show the source's media in their Source section and the corpus's own in
     their Corpus section (a kanji's images in its Core section): audio as rows with ▶, the file's name and what's known
     about it, images as thumbnails with a larger preview, the file's name and the alt text on hover, each with a remove
     button, and "TTS..." beside the corpus's own audio (adding by hand is later). The TTS dialog's "Keep" is "Use" now
     (Magnus: "keep" said nothing about what happens to the note). Using TTS audio for a sentence leaves its recording,
     which stays the audio played: *decided (Magnus, 2026-11-10)*, since TTS audio may let a sentence be used without IP
     issues, but the real audio of a scene mustn't be lost; more intelligent handling may come later. A sentence card
     shows a screenshot whose file is missing as a broken image, rather than leaving it out. The MCP's editable fields
     no longer include the media fields.
   - **Checked on the corpus at `bc60d8b913`:** a full rebuild changed nothing. The Anki comparison: 475 study-notes
     differ (470 vocab, 5 sentences), all only in the markup of their audio, such as a leading space, an `&nbsp;`, or
     a vocab's second recording moving from `Audio_b` to `Audio_g`. Saving every note (`save_every_note`) would rewrite
     946 vocab, 45 kanji and 464 sentences, all in formatting only, by a classifying script: `alt` after `src`, `<img>`
     without ` /`, separators dropped, and 244 vocab's recordings split anew between `audioB` and `audioG`, in the same
     order. A note Magnus edits before step 3 gets that formatting. The comparison tool learned to tell such notes
     (`OnlyTheMarkupOfItsAudioDiffers`).
3. **The format and the migration:** the DTOs take the shape above; `_tts_audio`, `Tags.TTSAudio` and the temporary
   mapping go. A one-time Python script migrates the notes, reusing the survey's TTS proof, in the headless worktree,
   and reports to Magnus before anything is committed. Checked: a full rebuild after it changes nothing, every
   reference resolves, cards render as before. A source and corpus commit pair.
   **Worked out 2026-11-10, and built the same day** (the corpus at `bc60d8b913`; the survey's scripts were in a session's scratchpad;
   the migration's are in Git, in commit `53583e033`, and what was built is below the plan):
   - **The format:** `AudioReferenceDto` (`fileName`, `isOurs`, `isTextToSpeech`, `textToSpeechVoice`, `voiceGender` as
     `male`/`female`/`neutral`) and `ImageReferenceDto` (`fileName`, `isOurs`, `altText`), each fact left out of the JSON
     when not known or false (`JsonIgnoreCondition.WhenWritingDefault`), both `[MemoryPackable]` for the snapshots. Lists:
     vocab `audio`, `images`, and `sourceData.audio`, `sourceData.images`; sentence `audio`, `screenshots`, and
     `sourceData.audio`, `sourceData.screenshots`; kanji `images`. The old fields go. `NoteSerializer.JsonOptions` gets
     `UnmappedMemberHandling = Disallow`, so a build of the new format fails loud on an old file instead of reading it as a
     note without media. `VocabCloner` copies the new lists. `TodaysMediaFields`, its `wip:` comments and its specification
     go; a specification of the new format's round trip replaces it. `Tags.TTSAudio` goes: the specifications that use it as
     the example of a jastudio-maintained-tag take another, such as `Tags.Kanji.IsRadical`. The parsing cases'
     corpus (`JAStudio.Core.Specifications/LanguageServices/ParsingCases/Corpus`) is migrated too.
   - **The migration, by the data's file names** (a Python script; C# then rewrites every note in its own format with
     `save_every_note`, and a second `save_every_note` must change nothing, so Python's JSON formatting doesn't matter):
     - **TTS proof:** a vocab's `hypertts-` file is TTS when the survey's recomputed HyperTTS hash matches an Azure or Google
       voice of the presets in `addons21/111623432/meta.json` (read the presets only: the file holds the services' keys),
       which gives the voice; Forvo and unmatched files are recordings. `ATTS <text> (<voice>)` and `jastudio-tts-…` name
       their voice. A sentence's audio is TTS by the `_tts_audio` tag or a TTS file name; try the hash with its question for
       the voice. Proven TTS is `isOurs`. The voice's gender from a table of the voices found (such as Daichi male, Nanami
       female); none for a voice not in it.
     - **Vocab, the source's:** on `source::wani` vocab, WaniKani's `<question>_b.mp3`/`_g.mp3` (6,695 and 6,699); on
       `source::core2000` vocab, the hex-named audio (576) and `image` (447 hex-named and 4 `<hex>_<13 digits>.jpg`); on
       `source::yomitan` vocab, `yomitan_audio_…` and the older `yomichan_audio_…`. Everything else is the corpus's own:
       TTS, Forvo, subs2srs clips (66), `rec` recordings (21), WaniKani-named files on derived or other vocab (such as
       `故_b.mp3` on `source::jastudio` vocab, 137), Yomitan audio on WaniKani vocab (55), and every `userImage`.
     - **Voice gender:** WaniKani's names, `_b`/`_male` male and `_g`/`_female` female, wherever the file is.
     - **Sentences:** the deck's audio and frames are the source's: subs2srs, JLab's numbered files, Core 2000's hex names,
       Immersion Kit's, the `rec` recordings on the 33 lyrics sentences, and the 2 sentences with no source tag. TTS audio is
       the corpus's own, and so are the `paste-…` screenshots (49) and the 2 `rec` files on anime sentences. Listed for
       Magnus rather than guessed: names fitting no rule, such as `asoentuhaonteuh.mp3` on an anime sentence.
     - **Kanji:** all images the corpus's own.
     - **Ours besides TTS:** `file-aNbdQAFEtF3DrSYO3IT37AfN.webp` and `OIG3.LbmpkxItYdQ4ri_FToRK`.
     - **Dropped:** a second reference to a file the note already has (the first stays), the `_tts_audio` tag, separators
       and image sizes. Order: the source's in field order, then the corpus's own in field order (`audioB`, `audioG`,
       `audioTTS`; `image`, `userImage`).
     - **Its report:** counts by note type, source and kind of file, for source data and the corpus's own, TTS proven by
       voice, and the cases no rule fits. A verification script compares every note's old references (git `HEAD`) with its
       new lists: the same files, but the dropped duplicates.
   - **Checks before committing:** the report to Magnus; `save_every_note` twice, the second changing nothing; a full
     rebuild changing nothing; the study-note comparison (expected: about 1,100 vocab whose TTS leaves `Audio_b`, and
     formatting); cards rendered for a few notes. Delete the worktree's `snapshot.bin` files before loading the new format.
   - **Built** (by `migrate_the_media_to_references.py`, checked by `verify_the_media_references.py`, both in commit `53583e033`):
     - **The format** as planned: `AudioReferenceDto`, `ImageReferenceDto`, the lists, `UnmappedMemberHandling.Disallow` on
       `NoteSerializer.JsonOptions`; `TodaysMediaFields`, `Tags.TTSAudio` and `_tts_audio` gone. With `_tts_audio` gone every
       jastudio-maintained-tag is generated: none has an editor of its own. The specifications that used `_tts_audio` as the
       example of a maintained tag use one of the note's type, such as `-::sentence::uses::hidden-matches`.
     - **Departures from the rules above, found in the data:** WaniKani's audio is also `Wani_<id>[_<reading>]_male.mp3` and
       `_female.mp3` (1,151 files on WaniKani vocab, which have no other WaniKani audio), so those are the source's too. Core
       2000's sentence audio is also `<32 hex>-<40 hex>.mp3` (400). On Immersion Kit sentences every file but TTS audio, a
       pasted screenshot or a `rec` recording is the source's, as Immersion Kit's names have many shapes, such as games' voice
       lines (`0x00066667.wav.ogg`). A WaniKani vocab's `<word>_b.mp3`/`_g.mp3` is the source's whatever the word: 10 are of a
       related word, such as `相談_g.mp3` on 相談する and `居る_b.mp3` on 入る.
     - **What went where** (the report): the source's, on vocab 13,464 WaniKani, 576 Core 2000 and 4,096 Yomitan audio files and
       450 Core 2000 images, on sentences 34,506 audio files and 34,410 screenshots; the corpus's own TTS audio, 15,803 vocab
       files and 14,653 sentence files, each with its voice but 41 sentences'. 3 files fit no rule, the corpus's own: two web images
       on Core 2000 sentences and `asoentuhaonteuh.mp3` on an anime sentence. 34 second references dropped. Proven ours besides
       TTS: the 2 AI images, on 3 notes.
     - **Checked:** the migration reads every note's old fields as the corpus stored them, all present; JAStudio's rewrite of every
       note (`save_every_note`) came out byte for byte as the script wrote them, and a second one, and a full rebuild, changed
       nothing; every note references the same files as at `HEAD`, each once, each list in its old order (79,720 notes,
       119,420 references); of 79,719 study-notes, 1,356 vocab and 5 sentences differ: 1,280 vocab and the sentences only in
       the markup of their audio, the other 76 by a dropped second reference, the source's audio now first, or TTS audio moving
       to `Audio_TTS` behind a recording. Kanji none. Cards rendered as before. The parsing cases' corpus was
       migrated by the same script.
4. **Into Magnus's checkout:** with Anki closed, a git fast-forward, and the checkout's `snapshot.bin` files deleted, as the
   snapshots' layout changed (`CorpusNoteDto`); Anki started on the new build; the comparison
   lists the study-notes to update (about 1,100 vocab whose TTS leaves `Audio_b`, and formatting), Magnus looks, and
   they're written.
   **Done 2026-11-10:** the checkout fast-forwarded to the step's corpus commit (`da477e78d50`); Anki loaded every note in
   the new format and changed none; the comparison listed the same 1,356 vocab and 5 sentences as in the headless JAStudio,
   and after they were written, none of the 79,719 study-notes differ.

### Whether a file is ours (Magnus, 2026-11-10)

**`isOurs: true` on a reference says we own the file's copyright, or at least are entirely free to use it however we
like** (Magnus). It's there only when proven, and left out otherwise: a file is someone else's unless we know for sure
it's ours, the principle of [TTS audio](#tts-audio-only-what-we-know-for-sure-is-tts-magnus-2026-11-08). Whether a file
came with the note's source and whether it's ours are separate facts: source data is never ours, and media added since
may or may not be. A TTS reference carries `isOurs` too, so ownership is always read from the one fact, never worked out
from `isTextToSpeech`.

**Why:** the shape first said a file was ours only by being TTS. A screenshot Magnus pasted, or a web image, is someone
else's although he added it, and an image he had an AI generate is ours although it isn't TTS.

**What's proven ours today:** the TTS audio, and 2 AI images Magnus had generated, on 3 notes: 分かれる's from ChatGPT
(`file-aNbdQAFEtF3DrSYO3IT37AfN.webp`, its alt text the prompt) and the one 拡 and 拡張 share, from Bing Image Creator
(`OIG3.LbmpkxItYdQ4ri_FToRK`). Not ours, among others:
- the 47 screenshots pasted onto sentences: screen captures of the JLab videos (35) and of the anime (12), all at
  hand-cropped sizes;
- the web images, an AI image found on the web among them (NightCafe Creator, on one vocab);
- any other AI image of Magnus's that its name doesn't reveal, such as among the `paste-…` files (Magnus: assume not ours).

**The media layer's `free/` holds only files proven ours** (Magnus: "only move from free to commercial. Let's stay
entirely safe"). On 2026-11-10, 4,174 files not proven ours moved to `commercial-01` (`e474bb23`), and 186 went from `free/`
as the same file was already in a commercial folder:
- `free/yomitan/vocab/audio`: 4,028 files Yomitan fetched. Yomitan tries a list of audio sources and takes the first
  with a file for the word, so whose a file is, is unproven (Magnus). Now in `commercial-01/vocab/yomitan/audio`; the 394
  TTS files there stay.
- `free/yomitan/vocab/image`: 100 web images, now in `commercial-01/vocab/yomitan/user-image`.
- `free/AI`: 28 web images and anime frames, not AI, now in `commercial-01/kanji/user-image` and
  `commercial-01/vocab/yomitan/user-image`. The Bing Image Creator image stays.
- `free/TTS/vocab`: 17 HyperTTS files whose voice isn't proven, and `benio-natsume.mp3`, now in
  `commercial-01/vocab/unknown/audio`.

Files of ours in a commercial folder stay there, such as 分かれる's ChatGPT image in `commercial-01/vocab/core2000/images`:
a stricter folder is safe. So the corpus-validity check compares one way only: a file in `free/` that a note doesn't mark
`isOurs` (`corpus-validity.md`).

### Before the survey

The direction was set in `media-storage-and-import.md`: the core corpus stores no media data. What was missing was
removing `audioB`/`audioG`/`audioTTS`/`image`/`userImage` (vocab), `audio`/`screenshot` (sentences) and the
kanji media fields from the corpus data types. *(Corrected 2026-11-08: this said that all media association lives in the
media layer's sidecars, which record `noteIds`. The sidecars were dropped on 2026-05-15, and the media layer works by
file name alone, so where a note's media association would live without its media fields is open again.)*

Magnus doesn't remember the "unresolved design concerns". These are my **guesses** at what they might have
been. They are not reconstructions:

1. **Field roles.** The corpus field says which slot a file fills (`audioB` versus `audioG` versus `audioTTS`,
   `image` versus `userImage`). The sidecars don't record that role. `VocabMediaField` existed only in the
   import rules, retired on 2026-11-08. Dropping the fields loses the role, unless the sidecar or a preference layer
   records it.
2. **The Anki-projection still has to fill Anki's audio fields** so listening cards can auto-play. It needs a
   rule for which attachment goes into which Anki field, and the file has to exist in Anki's media folder.
3. **The audio-update ingestion path changes.** Today new audio arrives as a changed Anki field string, lands in
   the corpus, and is later picked up by the media import scan (`MediaImportAnalyzer`). Without corpus fields,
   the Anki-ingestion has to store the file into the media layer directly (`MediaStorageService`). *Moot since
   2026-11-08:* a save in Anki takes nothing, JAStudio's TTS stores its audio in the media layer itself, and the media
   import is retired.

Tentatively, media is the last vertical-slice, after these points are settled.

### TTS audio: only what we know for sure is TTS (Magnus, 2026-11-08)

**Why it matters: it's legal.** Audio we generated with TTS is about the only audio we know for sure anyone may play and
store, so whether audio is TTS must be certain: audio is marked as TTS only when we're sure, never by guess.

**A HyperTTS file name doesn't prove TTS.** HyperTTS also delivered human recordings from Forvo, and `hypertts-<hash>`
doesn't say which. Few vocab got them, since Forvo was hit and miss and often poor, but some still have them, and not only
outside the TTS field: HyperTTS's presets "Vocab-Forvo-any" and "_Vocab-Forvo-any->Azure-Daichi" wrote Forvo audio into
`Audio_TTS` too. HyperTTS's presets and rules are in Anki's profile, `addons21/111623432/meta.json` (which also holds the
services' keys).

**But the file name proves the voice.** HyperTTS names a file
`hypertts-` + `sha224(str({'source_text': text, 'voice_id': voice_id, 'options': options}))`, where `voice_id` is its
`TtsVoiceId_v3(voice_key=…, service=…)` (`hypertts_addon/hypertts.py`, `get_hash_for_audio_request`). Recomputing that for
each preset's voice and options, with the vocab's question, disambiguation, forms, readings or answer as the text, proves
which voice made the file. Checked 2026-11-08, for the 15,837 `hypertts-` audio references in vocab:

| Field | Azure | Google | Forvo | Not proven |
|---|---|---|---|---|
| `audioTTS` | 14,643 | 62 | 2 | 11 |
| `audioB` | 844 | 33 | 211 | 3 |
| `audioG` | 4 | 1 | 23 | 0 |

The encoding agrees with the proof in every case: TTS is mono at 24 kHz (or 48 kHz, Azure's high-quality format), and Forvo
is 44.1 kHz, often stereo or re-encoded by ffmpeg with ID3 tags. The 14 not proven are all 24 kHz mono. `ATTS <text> (<voice>)`
files, most likely from AwesomeTTS, HyperTTS's predecessor, name their Azure voice. No Google-named files turned up.

**What counts as TTS in the existing data** (Magnus's rules, applied to the evidence):
- **Sentences:** the `_tts_audio` tag, or a TTS file name, `hypertts-` included: Forvo has recordings of words, not sentences.
  All 14,652 sentences with `hypertts-` audio are 24 kHz or 48 kHz mono.
- **Vocab:** a file whose name proves a TTS voice: a recomputed HyperTTS hash for an Azure or Google voice, an `ATTS` name, or
  JAStudio's own `jastudio-tts-<provider>-<voice>-<id>`. Being in the TTS field doesn't prove it (2 Forvo files are there),
  and neither does the `_tts_audio` tag: 4 vocab with the tag have Forvo audio.
- **The 14 not proven count as not TTS** (Magnus), though they're encoded like TTS: only what we're sure about. They can be
  generated again with JAStudio's own TTS.

**A legal follow-up, for slice 9:** the 235 distinct Forvo files are all filed under `free/`, which the media layer says is
freely redistributable: 221 in `free/yomitan/vocab/audio` and 14 in `free/TTS/vocab`. They move to `commercial-01`, as
WaniKani's audio is there (Magnus, 2026-11-08). Not urgent: the commercial repositories are private, and the problem is old.
*Done 2026-11-10: they're in `commercial-01/vocab/forvo/audio`. One of them was in both `free/` folders.*

**The direction (thoughts, not decided):** state whether audio is TTS where the audio is referenced, rather than in a tag:
probably the audio fields become a list of objects with metadata, starting with whether the audio is TTS, replacing the
fixed `audioB`, `audioG` and `audioTTS`. A dedicated TTS field was the alternative. Decided in slice 9; until then
`_tts_audio` stays as it is. *Done 2026-11-10 (slice 9's step 3): a note's audio is a list of references, each saying
whether the file is TTS and, when known, its voice; `_tts_audio` is gone.*

## Import and organization (needs its own design)

Magnus: tagging, organizing and batch import need more thinking and design. These are notes towards that
design, not a proposal. *The design of importing itself, import profiles, is in `import-profiles.md`
(2026-11-08).*

**Decided so far (2026-11-06):**
- **Import goes through Anki notes,** not through JAStudio reading deck files. Anki already reads every .apkg
  format version, brings in the media, and has the batch editing to get notes into shape before they're imported
  (find and replace, change note type with a field mapping, tagging). JAStudio has no batch editing at all yet.
- **Imports happen in a separate Anki profile, the Anki profile for importing.** Importing a big subs2srs deck into the profile that syncs would
  put all its audio and images into that profile's media folder, and I believe Anki's media sync uploads new
  files whether or not a note still uses them. A separate profile works only if the corpus is properly separated
  from the Anki collection. JAStudio loads the corpus from the JSON files and takes only the Anki note ids and
  the studying status from the open profile, so the leak is the student-data saved in the corpus. In the Anki
  profile for importing nothing is studied, so a full rebuild there would rewrite the generated study-state tags as
  if nothing were studied. Taking student-data out of the corpus removes that leak.
- **An import takes all the notes' tags along,** so work done while preparing the notes in Anki isn't lost. After
  import, JAStudio manages the corpus-tags.
- **The decks** are downloaded subs2srs decks in Magnus's Dropbox. `…\Anki\SUBS2SRS\Unprocessed` hasn't been
  touched; `…\Anki\SUBS2SRS\Processed` was polished to the standard of the time. Magnus last imported a deck years
  ago. Their fields tend to be similar to the corpus sentences' fields. The files are online-only, and I believe
  reading even the note types inside an .apkg downloads the whole file, media included, so pick small ones to
  inspect.
- **The import path in the code** was the Anki-ingestion's note-added hook (`ExternalNoteAdded`), which Yomitan's
  notes went through. *Verified 2026-11-08 in Anki 26.9.3:* the .apkg importer doesn't run that hook; it runs in
  Anki's Rust backend, and Anki only announces the finished import (`operation_did_execute`, with the
  `ImportDialog` as source). The Immersion Kit conversion that ran after an import was an empty TODO until import
  profiles replaced it on 2026-11-08 (`import-profiles.md`). They run on both signals, and `ExternalNoteAdded` is
  gone.

**Where new data comes from, and how each source could reach JAStudio directly** (written before import through
Anki was decided; kept for reference):

- **Yomitan** adds notes through AnkiConnect, a local HTTP JSON API. *Moot since 2026-11-08: Yomitan no longer adds
  notes.*
  - JAStudio already runs a Kestrel server (`JAStudio.Web/CardServer.cs`), so it could serve the part of that
    API Yomitan uses, and Yomitan would talk to JAStudio instead of Anki.
  - Unverified: exactly which actions Yomitan calls. They probably include `addNote`, `canAddNotes` and
    `storeMediaFile`, and Yomitan's source would settle it. Also unverified: that Yomitan's AnkiConnect server
    address can be configured.
- **Shared decks (`.apkg`)** are ZIP files with an SQLite database inside. There are three format generations:
  - In the two older ones, `collection.anki21` is plain SQLite and the media map is JSON. Reading that from
    .NET is easy (`System.IO.Compression` plus `Microsoft.Data.Sqlite`).
  - The current one, since Anki 2.1.50, uses `collection.anki21b`: zstd-compressed SQLite, with configuration
    and the media map in Protobuf. That needs a zstd library and the Protobuf schemas. I believe the schemas
    are in Anki's open-source repository, but I haven't checked.
  - Anki's developers say `.apkg` isn't meant to be read by other software, so the format can change between
    Anki versions. For a one-time import, where any breakage is immediately visible, that risk looks
    acceptable.
- **HyperTTS** is an Anki add-on that writes generated audio into an Anki field. Calling the TTS services from
  .NET directly would remove that dependency.
- **The raw source material** (subtitle files plus audio cuts) might be importable without any deck, but this
  is speculative.

**Corpus entries without Anki notes.** Eventually the corpus holds far more sentences than are studied, and only
what is studied has Anki cards (Magnus, 2026-11-06): Anki holds study handles for a subset of the corpus. That
matches `web-rendering-architecture.md`, which plans a corpus browser for 50K+ entries, most of them not in any
Anki collection. Importing in a separate profile is where such entries first appear, so that complexity arrives
with import. Until then every note stays in Anki, and studied means unsuspended.

**Organizing.** Navigating and editing hierarchical tags in JAStudio is central (Magnus, 2026-11-06). They can do
most of what folders, tags and decks do in other programs. The source tree is the `source::` branch of the tags.

**How Magnus chooses what to study** (2026-11-06; "much of this is up for debate and/or refinement"):
- **Big batches:** the notes of the next episode of an anime, found by their source tags and sorted by their
  subs2srs id or media file name, which tends to be the order of the lines in the episode. The subs2srs id is
  the sentence's `externalId`, for example `ny4-nodup_11_0.15.23.540-0.15.25.620`: the deck, episode 11, and the
  line's start and end times.
- **Then, while studying,** more sentences that contain the same vocab as the new ones, to see the vocab in more
  usages and senses.
- **Studying** a note means its cards aren't suspended, so they turn up in the decks Magnus studies.

## Migration approach (tentative)

- **One-time migrations, no permanent dual-format readers, no format version field.** This is justified by
  Magnus being the only consumer of the corpus repository. The `$version` in a note's file is the note's, not the format's.
- Each vertical-slice ships as:
  - a JAStudio commit that changes the domain type, the corpus data type and the editor (by then, the
    Anki-projection only writes the study-note fields, so a slice rarely touches it);
  - a migration run once over the corpus, whose code is deleted in the same or the next commit;
  - a corpus repository commit with the migrated files.

  The JAStudio commit moves the `corpus` submodule pointer to the migrated data, so every JAStudio
  commit pairs with corpus data it can read.
- **The on-disk MemoryPack snapshot** (`JsonFilesystemObjectRepository.SaveSnapshot`) can't be trusted across a
  format change, so each migration deletes it. I haven't checked whether anything already detects a stale
  snapshot.
- **Anki browser searches** no longer search Anki's fields (done 2026-11-06): what still opens Anki's browser
  searches by Anki note id. They don't constrain the field trim or the vertical-slices.

## Order of work (tentative)

> **Where it stands (2026-11-10):** the slices of step 5 are done, but for 4c, source, which Magnus deferred, undecided
> whether to do it at all. Steps 1 and 2 are deferred too. What's left of the model waits for the matching configuration's
> redesign, as a tree like the note search's ([matching-configuration.md](matching-configuration.md), surveyed and
> proposed 2026-11-10): the sentences' configuration naming a vocab `text:disambiguation`, the
> `<wbr>` hints, and the parsing result named as a cache (see [Sentence](#sentence)). *(From 2026-11-09 the work was paused
> until JAStudio had its MCP server ([jastudio-mcp.md](jastudio-mcp.md)), and slices 5, 8, 9 and 10 were done with it.)*

The order follows the overall approach in [Settled so far](#settled-so-far-magnus-2026-11-05): build
JAStudio's own UI until Anki's role is minimal, and only then change the model.

An earlier draft started by moving the whole Anki-projection and Anki-ingestion into `JAStudio.Anki` unchanged.
That step is dropped. Under this order most of that code gets deleted rather than moved:
- `MergeAnkiData` shrinks to picking up audio changes. *(Done 2026-11-07, and gone entirely on 2026-11-08: a
  save in Anki takes nothing.)*
- `PopulateAnkiNoteFields` shrinks to the study-note fields. *(Done 2026-11-08.)*
- `FromAnki` was to survive as the raw note mapping. *Gone 2026-11-08:* an import profile's field mapping maps raw
  notes (`import-profiles.md`), and `FromAnki` went with the take-in of notes added in Anki.

What's left lives in `JAStudio.Anki` from the start.

**Current focus (Magnus, 2026-11-06): step 3, one capability at a time.** Steps 1, 2 and 4 are deferred until
they are in the way. Questions are settled when the work reaches them, not up front.

Progress on step 3:
- **Viewing and navigating notes** (2026-11-06): JAStudio's workspace replaces Anki's previewer for note links,
  with the same right-click menu and editors. See `web-rendering-architecture.md`, "Notes in JAStudio's
  Workspace", and `jastudio-workspace.md` for where the workspace is heading.
- **Lists of notes** (2026-11-06): the note menus' "Open" items list their notes in the workspace's navigation
  pane instead of Anki's browser, and the old text searches into Anki's browser are deleted.
- **Editing notes** (2026-11-06): every note type is edited live in the workspace; the editor dialogs are gone.

**Where that leaves us (2026-11-06):**
- Navigation, lists and editing are done. Organizing and import are the open design areas.
- The workspace's remaining steps (multiple workspaces, reverting a note) are parked, because they free nothing
  from Anki.
- ~~**Proposed, not started:** cut the Anki-ingestion down to audio, images and tags~~ *Done 2026-11-07, cut
  further, to the audio TTS writes (see [Anki's role and its consequences](#ankis-role-and-its-consequences)).*
- The difficulty tags are deleted, from the corpus and from Anki (2026-11-06).
- What comes next isn't chosen yet (Magnus, 2026-11-06).
- *2026-11-07:* tags come next: navigating, editing and tagging, specified in `tags.md`, with a search language
  and a results grid, proposed in `note-search.md`.
- *2026-11-07 and 08:* JAStudio generates its own TTS audio (`text-to-speech.md`), normalized as mp3gain normalized
  HyperTTS's (`mp3-loudness-normalization.md`), so Anki is no longer needed for TTS, and HyperTTS isn't used any more.
- *2026-11-08:* checking the whole corpus is wanted (`corpus-validity.md`, a draft).
- *2026-11-08:* the import flow is done (`import-profiles.md`), and JAStudio's own UI is complete enough for the model
  phase (Magnus): what turns out missing gets added as it's found, without holding the model phase up. Mobile-review
  is deferred (step 2): Magnus doesn't review on mobile now, and adding it later should be simple. The checks before
  the trim are done (see [Before the trim](#before-the-trim-2026-11-08)).

1. **Remove the kanji primary-readings TTS** (deferred). This happens almost entirely on the Anki side:
   - delete the kanji HyperTTS presets;
   - delete the `_primary_readings_tts_audio` field.

   On the JAStudio side the only trace is one line in `JAStudio.Web/Styles/notes/kanji/kanji.mustache`.
2. **Install the mobile-review card templates** in Anki (deferred, 2026-11-08: Magnus doesn't review on mobile now; the existing templates stay for now): the
   committed minimal templates plus the generated-html-field. On desktop the add-on still replaces or covers
   them. This step needs open question 1. See
   [What the card templates actually use](#what-the-card-templates-actually-use).
3. **JAStudio capabilities that replace Anki:** navigation and search, editing, organizing, and the import
   flow (see [Import and organization](#import-and-organization-needs-its-own-design)). Each one frees the Anki
   fields and tags it replaces (see
   [Anki dependencies to replace](#anki-dependencies-to-replace-before-their-fields-can-go)).
   - Building editors properly is part of each vertical-slice in step 5, not this step, so they aren't built
     twice. The existing editors are crude but work.
   - Fields and tags are separate channels. Tag ingestion can stay until JAStudio's organizing exists, without
     holding up the field trim in step 4.
4. **Trim the existing notes into study-notes** in as few schema changes as possible. Trimming in place keeps
   review history and note type ids. *Done 2026-11-08:* the checks before it ([Before the trim](#before-the-trim-2026-11-08)),
   JAStudio writing only the fields the study-notes keep ([The minimal Anki note type](#the-minimal-anki-note-type-tentative)),
   and Magnus removing the other fields in Anki by hand, then testing the result.
5. **Vertical-slices, one concept each,** now free of the Anki format:
   1. Brackets: owned forms and alternative compound parts. This one has caused real bugs. *Done 2026-11-08: see
      [In-string-micro-syntaxes](#in-string-micro-syntaxes) and [Vocab](#vocab). The migration also merged 25 forms
      entered twice within a vocab and dropped the empty question's sentinel, `[EMPTY]`, from the forms of `げ` and `極まる`.*
   2. Question and disambiguation, dropping the sentinel strings. *Done 2026-11-08: see
      [In-string-micro-syntaxes](#in-string-micro-syntaxes). References keep naming a vocab `text:disambiguation` until
      slice 8 (Magnus, 2026-11-08).*
   3. Overridable-text as a type, dropping `activeAnswer`/`activeQuestion`. *Done 2026-11-08, re-modeled with Magnus: no
      overridable-text type, but each note's `sourceData` and the corpus's own fields (see
      [Terms](#terms-used-in-this-document)). `activeAnswer` and `activeQuestion` aren't stored: the notes compute them, and
      the Anki study-note is built from the note (`JPNote.GetData`), not from its DTO. The migration found 433 stored ones
      that differed from the computed only by surrounding whitespace, and none that differed otherwise. `sourceName` stays
      where it is until slice 4.*
   4. Configuration out of tags: requires/forbids flags, boolean flags, register, `_uk`/`_disable_uk`, source.
      - 4a, the vocab's matching configuration and register. *Done 2026-11-08: see [Vocab](#vocab). The register came
        along because it's the same mechanism (`FlagField`), which retired the tag-backed `TagFlagField`. The full rebuild
        changed nothing. The matching configuration's own design is up for a major refactoring later, to a flexible tree
        structure resembling the note search's (Magnus, 2026-11-08), so its type names weren't polished here.*
      - 4b, `_uk` and `_disable_uk`. *Done 2026-11-08, as a pure refactoring: see [Vocab](#vocab). The workspace can set
        both again: the tag pickers refused them as jastudio-defined-tags, and the Metadata tab now has Undecided, Yes and No
        (Magnus: it must stay possible to stop JAStudio insisting that a vocab is usually written in kana).* `_tts_audio`
        moved to slice 6.
      - 4c, source. *Deferred, and undecided whether to do it at all (Magnus, 2026-11-10): "Keeping source very vague is
        actually sort of helpful for me." Everything learned working it out, and the data changes that don't depend on it,
        are in `todo/whether-to-split-source-into-provider-and-work.md`. Of the fixes below, the Violet Evergarden one is
        done (f70ad52b5f), and the JLab booster sentences aren't mistakes: all 447 are in the intermediate deck too, by
        the decks' structure.* What follows is the TODO as it was.
      **TODO, decided to do here (Magnus, 2026-11-08): untangle the provider from the work in the data.** "Source" mixes
      two levels today: the *provider* a note was imported from (WaniKani, jamdict, the JLab deck, Immersion Kit) and the
      *work* its content comes from (Shirokuma Cafe, Girls' Last Tour). For WaniKani vocab and the subs2srs anime decks
      they're the same; for JLab and Immersion Kit sentences they differ, which is why a JLab sentence has a tag naming
      the deck (`source::jlab::booster::1`) and a `sourceName` naming the anime. Decide whether they're one concept or
      two, and how a note's source is stored (a path, or fields), then move `sourceName` once, to where that puts it.
      Also fix the sentences tagged with two different sources, most likely editing mistakes: 291 in both
      `source::jlab::booster::1` and `source::jlab::inter`, 233 in `source::anime::violet::07` and `::08`. (A parent
      tag together with its child, as `source::wani` with `source::wani::current` on 14,567 sentences, is one source.)
      *The survey and the discussion are in `todo/whether-to-split-source-into-provider-and-work.md`.* **How to resume it (Magnus, 2026-11-09):** first find out what the data looks like. Then recommend, from that data:
      list what Claude considers the works and what the providers, say where each is stored now, and where it would be
      stored after the change, with how each specific kind of data the corpus has would end up represented.
   5. Priority out of the corpus, as student-data (see [Tags](#tags)). *Done 2026-11-10: priority is an Anki tag, read
      below `anki::`, and it left the corpus (see [Tags](#tags)).*
   6. Persisted-derived-data and study state out: `sentenceCount`, generated tags, orphaned tags. *Done 2026-11-08: see
      [Persisted-derived-data](#persisted-derived-data). `sentenceCount` and the tags derived from corpus data stay, as
      derived data kept on purpose; the study-state and orphaned tags are gone.* `_tts_audio` moved to slice 9: see
      [TTS audio](#tts-audio-only-what-we-know-for-sure-is-tts-magnus-2026-11-08).
   7. Kanji readings and parts of speech. **Planned with Magnus, 2026-11-08, in two parts:**
      - **7a, kanji readings.** Stored as `"readings": { "on": [{ "kana": "とつ", "isPrimary": true }], "kun": […], "nanori": […] }`,
        replacing `readingOnHtml`, `readingKunHtml` and `readingNanHtml`. The HTML uses only `<primary>`, and separates readings
        with `, `, `,`, `、` or stray spaces. A `.` (`あわ.せる`, KANJIDIC's okurigana mark) and a leading `-` (`-なが.ら`, a
        suffix) are part of a reading. The `...` leftovers are dropped (4 kanji, among them 曽, whose kun reading is only `...`).
        Typos such as `うすづｒ` (臼) and a newline after `がと` (難) are listed for Magnus to fix in the new editor, not guessed
        at. On readings are stored as hiragana (`KanjiReadingList` converts them). About 15 places use the readings: matching and
        `LocalNoteUpdater.TagKanjiMetadata`, `KanjiNoteMnemonicMaker`, the kanji views and web components (`KanjiReadings.razor`,
        `KanjiDependencies.razor`, `KanjiList.razor`), `KanjiStringMenus` and the kanji editor. The editor gets a list of
        readings per kind with a primary toggle, like a form's "owned" check box, instead of HTML text boxes.
        *Built 2026-11-08:* `KanjiNoteReadings` holds a `KanjiReadingList` per `KanjiReadingKind`, each reading a `KanjiReading`;
        the editor is a `KanjiReadingListEditor` per kind. Kun and nanori readings are kept as typed, since a few are rightly
        katakana (頁's kun reading ページ). The migration dropped the `...` leftovers (數, 曽, 卆) and 从's repeated kun reading
        したが; 臼's `うすづｒ` and 難's `がと` are kept for Magnus to fix. Readings separated by `、` or spaces became separate
        readings (25 fields), which changes, for those kanji, what tagging and the vocab's reading highlights find.
      - **7b, parts of speech as a closed set.** Stored as a list instead of one comma separated string. Only valid parts of
        speech can be added in the UI: from the list of valid ones, filterable by typing (Magnus).
        - **The valid list** is what the whole dictionary maps to, plus JAStudio's own `masu-suffix`, plus `mimetic` and
          `in compounds` (real categories the dictionary has no part of speech for; Magnus: "if they are real, add them").
        - **The dictionary:** `jmdict.db` (`%LOCALAPPDATA%\JAStudio`, table `WordSenseRow`, `PartsOfSpeechRaw` split on `|`)
          has 83 parts of speech; `POSSetManager`'s remapping covers 43. The other 40 are archaic and get mapped: every nidan
          subtype to `nidan verb`, every yodan subtype to `yodan verb`, and new values `ku-adjective`, `shiku-adjective`,
          `nari-adjective` (the archaic form of na-adjectives), `ri verb` (the irregular `-ri` verb, あり) and `verb` (the
          dictionary's "verb unspecified"); `unclassified` maps to nothing.
        - **Filling from the dictionary throws** on a part of speech that doesn't map (Magnus: it must not be missed), which
          with the mapping complete can only happen if a new dictionary version adds one.
        - **Existing data (82 distinct values):** synonyms and typos map directly: `する verb` (1,207) and `verbal noun` (85) to
          `suru verb`, `の adjective` (989) and `の-adjective` to `no-adjective`, `い adjective` (172) to `i-adjective`,
          `な-adjective` to `na-adjective`, `proper-noun`, `suru-verb`, `conjuction`, `expressino`, `instransitive`,
          `intransient` and `intransitev` to the word they misspell, `transitive/intransitive` to both, and `unknown`
          (lowercased, it never matched the constant `Unknown`) is checked like the rest. The rest are checked per word against
          the dictionary, as Magnus suggested for the run-together ones such as `godan verbichidan verb`: replaced by what the
          dictionary confirms (出しゃばる: `godan verb`; 要する and its kind: `suru verb` with `special-class`), dropped where it
          can't (行ける, たかが知れてる). That covers `adjective`, `adjectival`, `aru-verb`, `'`, `kana`, `4-dan`, `archaic`
          and the 12 `unmapped-pos-…`. Also agreed with Magnus: `imperative` (2) is dropped, being a verb form rather than a
          part of speech, and `masculine` (飯) becomes the register `roughMasculine`.
        - **Matching changes** where godan, ichidan or na-adjective change, about 20 vocab, so the full rebuild's diff gets
          analyzed. Mostly the vocab page's markers change (の- and い-adjectives start showing).
        - *Built 2026-11-08:* `PartOfSpeech` is the closed set (replacing the `POS` string constants), `DictionaryPartsOfSpeech`
          maps all 83 of the dictionary's parts of speech (replacing `POSSetManager`), and the vocab editor's
          `PartsOfSpeechEditor` adds only from the valid ones. Calls made while building it:
          - The valid set also keeps the six JAStudio constants the dictionary no longer produces: `proper noun` (166 vocab),
            `numeral` (38), `independent noun` (21), `abbreviation` (3), `adverbial noun` (2) and `adverbial` (1). The meta tags
            show them, and Magnus counted the constants as valid. `Unknown` went: it never matched anything.
            *Since 2026-12-11:* `numeral` is also what the dictionary's `numeric` maps to, merged with JAStudio's `numeric`
            (40 vocab); `adverbial` is gone, since さえ, its one vocab, is a particle only in the dictionary; and `prenominal`
            is `noun or verb acting prenominally`, the dictionary's words, apart from `pre-noun-adjectival`
            (by `merge_and_rename_parts_of_speech.py`, in commit `3ec7e55ad`).
          - `archaic` (誘く) becomes the register `archaic`, as `masculine` becomes `roughMasculine`; `kana` (めくる) is dropped.
          - A value checked against the dictionary gets every part of speech of each of the word's senses that has one the
            value stands for, so `adjective` on 悠々 brings `to-adverb` along with `taru-adjective`.
          - **Behaviour kept:** `VocabNoteGeneratedData` filled a vocab's parts of speech from the dictionary, and decided
            `usuallyWrittenInKana`, when the vocab had none, but that never ran, since `""` parsed as `{""}`. With a real
            list it would have started running for the 1,085 vocab without parts of speech, so it was removed.
            Turning it on is a separate decision, for Magnus.
          - The migration: 1,085 vocab end with no parts of speech (1,066 had none; 16 `unknown` and 2 run-togethers the
            dictionary doesn't confirm; 々's `unclassified`). 79 values were checked against the dictionary. 18 vocab change
            godan verb, ichidan verb, na-adjective or intransitive, which matching and the tokenizer's preprocessing read.
          - The full rebuild changed only the 31 sentences with 止める, which had been stored as the run-together `ichidan
            verbgodan verb`: as an ichidan verb it no longer also parses as 止む plus える (and えた, えない, えます, えました),
            matches that were never displayed. Nothing displayed changed. Data problems noticed on the way are in
            `corpus-data-issues.md`.
          - *Filling parts of speech from the dictionary, 2026-11-09 (Magnus):* tried first as part of generating a vocab's
            data, whenever the vocab had readings but no parts of speech. Two full rebuilds filled 268 vocab, 39 of them with
            godan verb, ichidan verb or na-adjective, and decided 71 as usually written in kana, each one the dictionary's
            own call. Parsing changed in 4 sentences, only one of them visibly. Kept, but done only once, when JAStudio
            creates a vocab (`VocabNoteFactory`), rather than an `Unknown` part of speech meaning "none on purpose". Done
            whenever the data is generated, a vocab the dictionary knows could never be left without parts of speech: the
            next generation of its data filled them again. "Repopulate parts of speech" refills them by hand. The two
            rebuilds' changes are kept as a one-time fill of the existing vocab.
   8. References between entities as typed word-references (with or without rename propagation), plus vocab
      pickers to replace the related-vocab JSON text box. *Done 2026-11-09.* **Planned by Claude, 2026-11-09, with Magnus asleep and the calls
      left to Claude, in three parts:**
      - **8a, word-references as a type.** *Built 2026-11-09:* a `WordReference` is a word's text and its disambiguation,
        stored as `{ "text", "disambiguation" }`, like a vocab's question. A vocab's related vocab (ergative twins, synonyms,
        perfect synonyms, antonyms, confused with, see also, derived from) and its compound parts are word-references. Calls made:
        - **Compound parts are word-references too**, though [the rule below](#references-between-entities-word-references)
          kept them text: 102 of them named a vocab by its disambiguation, such as `出す:masu` in `見出す`, so they're
          references to words in the same way. They still don't propagate renames (see 8b).
        - **Resolution is unchanged:** a reference refers to the vocab it names exactly, text and disambiguation; one without
          a disambiguation that names none refers to the vocab with its text as a form, those with it as their question's
          text if any (`VocabCollection.ReferredToBy`). Perfect synonyms still accept only the vocab named exactly.
        - **The four relationships kept mutual (ergative twins, synonyms, antonyms, see also) are one `MutualWordRelationship`**,
          and confused with is a one-way `WordRelationship`; they were four copies of the same code. The other side of a mutual
          relationship is now every vocab the word refers to, the vocab its page shows, and the vocab is added there by its own
          name, disambiguation included. It was the vocab with the word as its question's text, disambiguated or not, and the
          vocab's text without its disambiguation, so a relationship with a disambiguated vocab didn't come out mutual.
        - **A vocab is never related to itself:** adding its own name to any relationship does nothing. Only synonyms and perfect
          synonyms refused it before.
        - **The editors and the MCP server:** the compound parts are still edited as comma separated text, each part by its
          name, such as `出す:masu`. The MCP server edits the relationships as lists of `{ "text", "disambiguation" }`, and
          derived from as the name, empty for none. The menus on selected text name the word by the selected text, and are
          disabled when it can't name one.
        - **The migration** turned every reference string into a word-reference, `text:disambiguation` split at the colon, and
          an empty derived-from into null. It dropped one reference, こする's empty alternative compound part, which had been
          keeping the generated data from giving こする the compound parts こ + する: a vocab whose question ends in する
          got the parts X + する when it had none, godan verbs such as こする included. That rule now leaves godan verbs out.
          Five other godan verbs had already got such parts: see `corpus-data-issues.md`.
        - **Checked:** a full rebuild after the migration changed no note, so parsing is unchanged, and JAStudio writes the
          migrated files exactly as the migration wrote them. A part of `え:imperative` still doesn't count as an imperative
          ending where the tokenizer looks for one (a `review:` comment in `IchidanGodanPotentialOrImperativeHybridSplitter`).
      - **8b, rename propagation (option C).** *Built 2026-11-09:* changing a vocab's question or its disambiguation renames
        every word-reference that named it exactly, in every vocab's related vocab and compound parts
        (`VocabCollection.RenameTheReferences`), so they keep naming it. Calls made:
        - **Compound parts are renamed too:** a compound part is a spelling of the word in the compound, but the old question
          stops being one of the vocab's forms when it's renamed, so a part left as it was would stop referring to the vocab.
        - **Only references that named the vocab exactly are renamed.** One that referred to it through another of its forms
          is a spelling the vocab most likely keeps, as `掛ける` in 引っ掛ける's parts when かける is renamed 懸ける.
        - ~~**References that still name another vocab exactly stay**, when the corpus has a duplicate with the old name.~~
          *Gone 2026-11-10: no two vocab share a question any more (below).*
        - **Not renamed:** a sentence's configuration, which names a vocab `text:disambiguation` in 22 entries (see
          [In-string-micro-syntaxes](#in-string-micro-syntaxes)), ~~and a kanji's primary vocab, which are still text, and which
          no kanji has~~ *(word-references, renamed too, since slice 10)*. Nor are the sentences of the vocab whose compound parts were renamed reparsed, though compound parts
          feed parsing in one place (`IchidanGodanPotentialOrImperativeHybridSplitter`): renaming is rare, and the renamed
          vocab's own sentences are reparsed, as for any change to its question.
      - **No two vocab share a question (Magnus, 2026-11-10):** its text and its disambiguation together, since other notes
        refer to a vocab by them. *Built 2026-11-10:* the corpus had one duplicate, ましょうか, whose copy from jamdict with no
        answer of its own was deleted. Creating a vocab (`VocabNote.CreateWithTheQuestion`, `VocabNote.Clone`) and changing a question (`VocabNoteQuestion`) fail
        on another vocab's question, saying so. Creating a version of a vocab that exists already, such as its ます-form, gives
        back that vocab, unchanged, and the menus open it (`VocabCloner`); so does the context menu's "Create vocab" for a text
        a vocab has as its question. The one copy that keeps everything is "Clone with the disambiguation" (Magnus: "a way to
        create a clone with a different disambiguation name"), on the string menu: a copy whose question differs only in its
        disambiguation, to tell two meanings or uses of a word apart. "Clone to form" keeps whether the vocab is usually
        written in kana, since the clone is the same word.
      - **8c, vocab pickers** in the vocab editor, for the related vocab. *Built 2026-11-09:* the vocab editor has a "Related"
        tab, with each relationship (synonyms, perfect synonyms, antonyms, ergative twins, see also, confused with) as its words'
        chips and a box that adds one (`WordSetEditor`), and derived from as a text field. Calls made:
        - **The box offers the corpus's vocab** by name, each with its answer, found by any part of its name, of one of its forms
          or of one of its readings, so typing めざま finds 目覚まし. Picking one with the arrow keys and Enter adds it at once.
        - **A word no vocab has can be added too,** by typing it and pressing Enter, since a word-reference names a word. Its chip
          is dimmed, with a tooltip saying no vocab has the word, which also shows the mistakes already in the corpus (see
          `corpus-data-issues.md`).
        - **Derived from stays a text field**, the name typed, as the compound parts are: it holds at most one word.
        - **Checked with the screen-tools** on the real corpus: adding 目覚まし to 起こす's synonyms through the picker added 起こす to
          目覚まし's too. Trying it first found that the headless screen activated popups, which closed an `AutoCompleteBox`'s
          suggestions as they opened, the parts of speech' box's too: fixed in the MCP server (`jastudio-mcp.md`).
        - **Not done:** the menus on selected text still add to and remove from the relationships as before; ~~the kanji editor's
          related fields are still text~~ *(chips since slice 10, 2026-11-10)*.
   9. Media, once the points under [Media](#media-open) are settled. *Done 2026-11-10: the corpus keeps its media
      references, as data rather than Anki's markup (Magnus). The survey, the shape agreed with Magnus and the plan's four steps
      are under [Media](#media-open).*
   10. The kanji's lists as the model (Magnus, 2026-11-10: "do the kanji thing you recommended"). *Done 2026-11-10.* `KanjiNote` held
       its radicals, primary vocab, kanji with a similar meaning and kanji it's confused with as comma separated text in memory, though
       the corpus stored lists, and its editor edited them as text.
       - **The types** (`Note/KanjiRelationships`), each kanji named by its character, as decided under
         [References between entities](#references-between-entities-word-references), so a kanji the corpus has no note for can be named:
         - `KanjiRadicals`: a list in order, where a radical may come more than once (二 is made of 一 and 一, as in 6 kanji), and never
           the kanji itself;
         - `MutualKanjiRelationship` for the similar meaning and confused with: adding or removing a kanji changes that kanji's too, as
           the menu's "Similar meaning" did while the editor didn't (Magnus's `todo:` of 2026-11-09, resolved). *Confused with went one
           way at first, as a vocab's does; Magnus chose both ways the same day, since 332 of its 463 values were mutual, set by hand.*
         - `KanjiPrimaryVocab`: word-references in order, as a vocab's related vocab are, renamed with the vocab
           (`JPCollection.RenameTheWordReferences`). Stored as `{ "text", "disambiguation" }`; no kanji has any, so no file changed.
       - **The editor:** the radicals, the similar meaning and confused with are chips with a box offering the corpus's kanji, found by
         character, reading or meaning (`KanjiListEditor`), dimmed when the corpus has no note for the kanji. Only one character can be
         added. Primary vocab are typed as the vocab's names, comma separated, as compound parts are.
       - **Calls made:**
         - The string menu's "Similar meaning" stays, now the same operation as the editor's, though the `todo:` said the menu item
           should "probably go": the vocab's string menus kept theirs, as the quick way to add the text selected.
         - A primary vocab names a vocab, not its reading: the kanji page also marked a vocab primary when a primary vocab was its
           first reading. The page's vocab list orders first the vocab the primary vocab refer to, rather than those whose question,
           question without noise characters or first reading was one's text. With no kanji having primary vocab, only the defaults
           show, which are vocab notes as before.
       - **The data** (by `clean_up_the_kanji_lists.py`, in commit `7f7338a3a`; corpus commit `f063a197500`): 10 confused-with
         values that ran several kanji together are split, such as 佐's `祐怖`, `&nbsp;` is dropped from 3, and the 13 kanji that
         listed themselves among their radicals don't. Then, with Magnus's answers: the 5 words where a kanji should be removed, such
         as 跡's similar meaning `奇跡` (each one of the kanji's vocab), and both relationships made to go both ways in the data
         (by `make_a_kanji_relationship_go_both_ways.py`, in commit `1b1737dbd`): 15 similar meanings got their other side, such as 老 getting 耂, and 115
         confused-with values on 108 kanji. Every confused-with value names a kanji the corpus has a note for.
       - **Checked:** a full rebuild and saving every note changed nothing, before and after the code change; the snapshots read the
         new `primaryVocab` as before, every kanji's being empty.

### Before the trim (2026-11-08)

Before step 4 deletes the Anki fields, the corpus was checked against Anki, so that anything only Anki held could still
be saved (Magnus: anything we need the Anki data to fix has to turn up before the Anki data is deleted). The checks ran
once, from throwaway code that isn't kept, on a copy of the Anki collection.
- **Every Anki note has its corpus note,** the tags are identical, and every media reference in the corpus is in the
  media layer.
- **The fields JAStudio writes match the corpus,** but for formatting (list separators, spacing, JSON layout, line
  breaks) and old forms of the same content, such as the question repeated among the forms, or dictionary-form
  endings expanded where the corpus keeps the placeholder. Two vocab differ for real: `でいられる` has the alternative
  compound parts `[でいる]` and `[られる]` in Anki only, and one vocab's answer is reordered in the corpus.
- **Fields only Anki holds,** and what becomes of them:
  - kanji `__audio` (1,657 kanji): *dropped with the trim* (Magnus). JAStudio doesn't target studying kanji in
    isolation, and the audio can be computed from the kanji's vocab;
  - kanji `_image` (71 kanji, 80 images): *kept,* as the kanji's `Image`, a field JAStudio only carries (Magnus: keep
    for now whatever is easy to keep, to be safe). Unlike the audio, an image can't be made again. Its files count as
    used by the kanji (`KanjiNote.MediaReferences`), so deleting another note never deletes them;
  - kanji `_primary_readings_tts_audio`: dropped, as planned (step 1);
  - sentence `Source` (5,772 sentences): the work or deck a sentence came from, such as JLab's "Shirokuma Cafe", which
    no tag records for JLab's 3,009 sentences. *Kept,* as the sentence's `SourceName`, a field JAStudio only carries
    (Magnus): source tags are for whole imported seasons, and source comments are the note creator's comments, which
    are on their way out. Import profiles can map it, and it was filled from Anki's `Source` field on 2026-11-08.
- **Audio that isn't MP3:** the four known Ogg files, and two Yomitan WAV files on vocab (`corpus-validity.md`).

**Watch-outs for the import flow (step 3):**
- ~~**Yomitan's "already added" check.**~~ *Moot since 2026-11-08:* Yomitan no longer adds notes.
- **HyperTTS automatic rules** are keyed by note type id and deck id. Not verified whether they fire for notes
  that code creates.

## Open questions

**Deferred (Magnus, 2026-11-06).** None of these is to be settled up front. Each one is decided when the work
reaches it, if it still matters by then. Answered so far: question 2 (AnkiDroid), question 3 (Magnus doesn't
edit in Anki; no two-way sync except where it can't be avoided), questions 7 and 8 (2026-11-06), and part of
question 4.

### About the Anki notes and templates

1. **What does the generated-html-field show on mobile?** *(Reworded 2026-11-06: the single generated-html-field
   replaced the question of which fields to keep.)* The answer, and for kanji the readings with the primary ones
   marked, are the obvious start. Candidates beyond that:
   - Vocab: the reading, the user mnemonic, the parts of speech, the image.
   - Kanji: the mnemonic, the radicals, the readings that are neither on nor kun.
   - Sentences: the screenshot.

   Unlike a field, content can be added to the generated HTML later without a schema change. Each change does
   regenerate the field on every study-note, though. See
   [The minimal Anki note type](#the-minimal-anki-note-type-tentative).
2. **Which mobile app does Magnus use: AnkiDroid (Android) or AnkiMobile (iPhone and iPad)?** The new templates
   have to be tested in that app, because its rendering and night mode differ from desktop Anki's.
3. ~~What happens to edits made in Anki to the fields kept for mobile-review?~~ *Answered 2026-11-06:* Magnus
   doesn't edit questions or answers in Anki, on desktop or on AnkiDroid. JAStudio ignores such edits, and its
   next Anki-projection of the note overwrites them, so all editing happens in JAStudio.
4. **What does Magnus use Anki's browser and Anki's tags for today?** The answer decides what JAStudio's
   navigation and search (step 3) must replace first. It also decides which tags the Anki-projection keeps
   writing to Anki. In particular:
   - ~~The JAStudio menu items that open Anki's browser on a search.~~ *Answered 2026-11-06:* the note menus'
     lists moved to the workspace, and the text searches into Anki ("Anki" in the Lookup menus) were unused and
     are deleted.
   - *Partly answered 2026-11-06:* Magnus finds the next episode's notes by their source tags, sorts them by
     their subs2srs id, and unsuspends them. See
     [Import and organization](#import-and-organization-needs-its-own-design).
   - Searches on tags, for example to build filtered decks or to suspend or move cards in bulk. That could be the
     generated tags (`-::kanji::…`, `-::vocab::has-no-studying-sentences` and so on), or the priority and source
     tags.
   - Anything else the browser is opened for.
5. ~~**Should an image added or changed in Anki reach the corpus?**~~ *Settled 2026-11-07 (Magnus): no. Images
   only come with an import, and since 2026-11-08 a save in Anki takes nothing (see
   [Anki's role and its consequences](#ankis-role-and-its-consequences), point 2).*

### Needed for later vertical-slices

6. ~~**Rename propagation for word-references (slice 8).**~~ *Built 2026-11-09, option C: see slice 8.* References store the word (decided 2026-11-06). Say a
   vocab's question is renamed, or gets a disambiguation. Should every reference to it in other notes be
   rewritten (option C)? Without that (option B), references that use the old spelling silently stop resolving.
   Leaning: C.
7. ~~Priority (slice 5): a per-source table or a per-note field?~~ *Answered 2026-11-06:* priority is
   student-data and doesn't belong in the corpus. It most likely stays. The leaning is to read it from the Anki
   notes' tags when JAStudio loads; how it's stored for notes without an Anki note is for later. See
   [Tags](#tags).
8. ~~Difficulty: a label or a typed field?~~ *Answered 2026-11-06:* deleted. Nothing uses it. See [Tags](#tags).
9. **Source (slice 4).** *Deferred with slice 4c (Magnus, 2026-11-10): see
   `todo/whether-to-split-source-into-provider-and-work.md`, "Tags or structured storage", for how principle 3 would read
   if the split happens.* See the TODO under slice 4 in [Order of work](#order-of-work-tentative): the provider and
   the work have to be untangled first. Every note has a `source::…` tag, such as `source::anime::girls-last-tour`, and JAStudio
   reads it (`JPNote.SourceTag`). Since 2026-11-06, organizing builds on hierarchical tags, and the source tree is
   the `source::` branch. Does the code keep reading the source from that tag? Target model principle 3 says the
   code should only interpret typed fields, not tags. Or does the source become a typed field? Separately,
   `media-storage-and-import.md` ("Source-Revealing Tags") defers a decision to move source information out of
   the core corpus entirely.
10. ~~**The media concerns (slice 9).**~~ *Answered 2026-11-10 (Magnus): the corpus keeps its media references, as data,
    which settles all three guesses: see [Media](#media-open).* `media-storage-and-import.md` mentions "unresolved design concerns" about
    removing the media fields from the corpus, and Magnus doesn't remember what they were. My three guesses are
    under [Media](#media-open). Does any of them ring a bell, or was it something else? Mobile-review confirms
    that the second guess matters. The Anki-projection must keep filling Anki's audio fields, and the files must
    be in Anki's media folder so they sync to the phone. This isn't urgent, since media is the last slice.

### Needs its own design, later

11. **Tagging, organizing and batch import.** Partly decided 2026-11-06. See
    [Import and organization](#import-and-organization-needs-its-own-design).
12. **Which of these tags are student-tags:** `active_kanji`, `preparing-cards`, `tmp` and `-::TODO…`? See
    [Student-tags and corpus-tags](#student-tags-and-corpus-tags).
13. **The dictionary's senses.** *TODO (Magnus, 2026-11-09): consider whether it's worth it, carefully, before any
    work.* JAStudio flattens a dictionary entry: a word's parts of speech are the union of all its senses' parts of
    speech, and its answer joins the senses with ` | `. So a vocab can't say that 悠々 is a taru-adjective in one sense
    and something else in another. Real support for senses could fix that, but needs significant design work, and has
    complexities of its own.
    - **Magnus, 2026-11-12:** "In principle we absolutely should, since types of speech etc really apply to the sense,
      not the vocab, but this change would be challenging." It would also let a sentence say which sense of a vocab
      matched there, which is what makes a sentence valuable to the corpus: see
      [todo/annotating-sentences.md](todo/annotating-sentences.md). A few answers have a `|` within one sense, such as
      `{a | b}-something`, so the answer text can't simply be split.
14. **A full rebuild that reaches a stable result in one run.** *Done (2026-11-10): it already does, and a spec now
    checks it.* Running it twice could change more the second time. Filling parts of speech from the dictionary showed
    it, when that was tried as part of generating a vocab's data: the first run filled 268 vocab's parts of speech, and
    only the second run reparsed the sentences with them, since a full rebuild (`LocalNoteUpdater.FullRebuild`) reparses
    the sentences before it updates the notes' generated data.
    - **Nothing in a vocab's generated data is read by parsing now,** so one run is enough. Matching doesn't read the
      readings filled for a kana-only vocab, nor its usually-written-in-kana decision. The compound parts X + する reach
      neither the hybrid splitter (`IchidanGodanPotentialOrImperativeHybridSplitter`, which looks for a last part える or
      え) nor the passive and causative verb endings. And filling parts of speech, the case that showed the problem,
      moved to when JAStudio creates a vocab (`VocabNoteFactory`).
    - **The spec:** `When_running_a_full_rebuild.and_then_another_one.the_second_updates_no_note` runs a full rebuild on
      the specifications' collection, then another, and fails naming every note the second one updated. It was checked
      to fail: with a sentence count changed by every run, it named the vocab.
    - **If it fails,** because generated data that parsing reads was added, the fix is to update the vocab's generated
      data before reparsing as well as after, as `LocalNoteUpdater.ReparseSentencesForVocab` does for one vocab. That
      was built first, then rolled back (Magnus, 2026-11-10): it cost a pass over the vocab, about a second of every
      rebuild, and changed no result. It's one run as long as nothing parsing reads is derived from what parsing
      decides, such as a vocab's sentence count. The alternative, running the rebuild until a run changes nothing,
      needs no such reasoning but doubles the time of every rebuild.

### For me to verify (not questions for Magnus)

- Whether HyperTTS's automatic rules fire for notes created by code.
- Whether removing fields forces a full AnkiWeb sync. With mobile-review in the picture, a full sync also means
  the phone downloads the whole collection again, so batching the field changes matters more.
- How Anki handles a template that references a removed field. This is moot if the new templates are installed
  first.

### Resolved from the code (2026-11-06)

- **Vocab mnemonic fallback:** there is none. The vocab card shows only the user mnemonic, so the two are
  separate fields. See [Vocab](#vocab).
- **Kanji primary meanings:** no code reads `<primary>` in the source answer, so it stays text. See
  [Kanji](#kanji).
- **Where `<wbr>` comes from:** Magnus's own tokenizer split hints, proposed to move into `configuration`. See
  [Sentence](#sentence).
- **Final names for the new types and JSON keys:** chosen in each vertical-slice, not up front.

## Out of scope

- **Renaming "note"** (`JPNote`, `VocabNote`, `KanjiNote`, `SentenceNote`, `NoteCache`, …) now that JAStudio
  owns the data. It's agreed as probably right, but it's a separate effort.
- **Moving source information out of the core corpus.** This is deferred in `media-storage-and-import.md`.
