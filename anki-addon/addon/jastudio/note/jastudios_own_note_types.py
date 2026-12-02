"""JAStudio's own note types in Anki, as JAStudio names them (NoteTypes, CardTypes and AnkiFieldNames.JasNoteId, in C#): the add-on recognizes
the study-notes of JAStudio's notes by them. A .NET specification compares them with JAStudio's (When_the_Anki_add_on_asks_the_primary_JAStudio).
"""
from __future__ import annotations

from typing import Final


class NoteTypes:
    Kanji: Final = "_Kanji"
    Vocab: Final = "_Vocab"
    Sentence: Final = "_japanese_sentence"
    All: Final = frozenset({Kanji, Vocab, Sentence})


class CardTypes:
    """The names of the card templates of JAStudio's own note types."""
    Reading: Final = "Reading"
    Listening: Final = "Listening"


THE_FIELD_THAT_HOLDS_THE_JASTUDIO_NOTES_ID: Final = "jas_note_id"
"""The field of a study-note that holds the id of the JAStudio note it is the study-note of."""
