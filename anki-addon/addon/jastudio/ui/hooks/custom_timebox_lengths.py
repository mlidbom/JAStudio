from __future__ import annotations

from typing import TYPE_CHECKING

import aqt.utils
from aqt import gui_hooks
from aqt.overview import Overview

from jaspythonutils.sysutils import typed
from jastudio.anki_extentions.card_ex import CardEx
from jastudio.anki_extentions.deck_ex import DeckEx
from jastudio.ankiutils import app
from jastudio.ui import asking_jastudio

if TYPE_CHECKING:
    from anki.cards import CardId
    from aqt.webview import WebContent


def adjust_timebox(_web_content: WebContent, context: object) -> None:
    """As a deck's overview shows, sets Anki's timebox to the length JAStudio gives the cards of the deck's first card's note type and card type."""
    if isinstance(context, Overview):
        deck = DeckEx(app.anki_collection().decks.current())
        deck_card_ids = app.anki_collection().find_cards(f"deck:{deck.name}")
        if deck_card_ids:
            first_card_id: CardId = deck_card_ids[0]

            card = CardEx(app.anki_collection().get_card(first_card_id))
            note_type = card.note_type().name
            card_type = typed.str_(card.type().name)

            timebox = asking_jastudio.the_answer_or_none(lambda jastudio: jastudio.timebox_minutes(note_type, card_type))
            if timebox is not None:
                app.anki_config().set_timebox_seconds(timebox * 60)
                aqt.utils.tooltip(f"Set timebox to {timebox} minutes")

def init() -> None:
    gui_hooks.webview_will_set_content.append(adjust_timebox)  # pyright: ignore[reportUnknownMemberType]
