"""The cards of JAStudio's own note types, as Anki's reviewer, previewer and card layout show them: JAStudio draws them. Anki's page holds an
iframe of the card's page, which the primary JAStudio's card server serves. While no JAStudio answers, the card says why.
"""
from __future__ import annotations

from html import escape
from typing import TYPE_CHECKING

from aqt import gui_hooks

from jastudio.anki_extentions.card_ex import CardEx
from jastudio.primary_jastudio.primary_jastudio import NoAnswerFromJAStudio
from jastudio.ui import asking_jastudio

if TYPE_CHECKING:
    from anki.cards import Card

_DISPLAY_TYPES_THAT_SHOW_THE_QUESTION = frozenset({"reviewQuestion", "previewQuestion", "clayoutQuestion"})
_DISPLAY_TYPES_THAT_SHOW_THE_ANSWER = frozenset({"reviewAnswer", "previewAnswer", "clayoutAnswer"})


def init() -> None:
    gui_hooks.card_will_show.append(_the_card_as_jastudio_draws_it)


def _the_card_as_jastudio_draws_it(html: str, card: Card, display_type: str) -> str:
    """The HTML of Anki's page for the card. The answer's has JAStudio's page over Anki's own HTML; the question's has only JAStudio's."""
    note_id = CardEx(card).id_of_the_jastudio_note()
    if note_id is None:
        return html
    if display_type in _DISPLAY_TYPES_THAT_SHOW_THE_QUESTION:
        return _the_side(card, note_id, "front", display_type)
    if display_type in _DISPLAY_TYPES_THAT_SHOW_THE_ANSWER:
        return html + _the_side(card, note_id, "back", display_type)
    return html


def _the_side(card: Card, note_id: str, side: str, display_type: str) -> str:
    try:
        jastudio = asking_jastudio.the_primary_jastudio()
    except NoAnswerFromJAStudio as no_answer:
        return f"""<div style="position:fixed;inset:0;padding:2em;background:white;color:black;font-size:large;">{escape(str(no_answer))}</div>"""

    display_context = "review" if display_type.startswith("review") else "preview"
    address = jastudio.the_address_of_a_cards_page(note_id, str(card.template()["name"]), side, display_context)
    return (f"""<link rel="stylesheet" href="{escape(jastudio.the_address_of_the_stylesheet_for_ankis_page())}">"""
            f"""<iframe src="{escape(address)}" style="position:fixed;inset:0;width:100%;height:100%;border:none;" frameborder="0"></iframe>""")
