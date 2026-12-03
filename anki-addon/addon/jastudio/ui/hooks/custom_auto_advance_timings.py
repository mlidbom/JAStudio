from __future__ import annotations

from typing import TYPE_CHECKING

from aqt import gui_hooks, mw
from aqt.reviewer import Reviewer

from jaspythonutils.sysutils.typed import non_optional
from jastudio.anki_extentions.card_ex import CardEx
from jastudio.ankiutils import app, ui_utils
from jastudio.note.jastudios_own_note_types import CardTypes
from jastudio.ui import asking_jastudio

if TYPE_CHECKING:
    from anki.cards import Card

_real_auto_advance_to_answer_if_enabled = Reviewer._auto_advance_to_answer_if_enabled  # noqa  # pyright: ignore[reportPrivateUsage]

def is_handled_card(card: CardEx) -> bool:
    """A reading card of a JAStudio note's study-note: JAStudio says how long its question shows."""
    return card.type().name == CardTypes.Reading and card.id_of_the_jastudio_note() is not None

def seconds_to_show_question(card: CardEx) -> float | None:
    """How long JAStudio shows the question of the card, or None when JAStudio gives no answer."""
    note_id = non_optional(card.id_of_the_jastudio_note())
    seconds_the_deck_gives = card.get_deck().get_config().get_seconds_to_show_question()
    again_answers_in_a_row_today = card.sequential_again_answers_today()
    return asking_jastudio.the_answer_or_none(lambda jastudio: jastudio.seconds_to_show_the_question(note_id, seconds_the_deck_gives, again_answers_in_a_row_today))

def _auto_advance_to_answer_if_enabled(reviewer: Reviewer) -> None:
    if not app.is_initialized():
        return

    card = CardEx(non_optional(mw.reviewer.card))
    seconds = seconds_to_show_question(card) if is_handled_card(card) else None
    if seconds is None:
        _real_auto_advance_to_answer_if_enabled(reviewer)
        return

    mw.reviewer._clear_auto_advance_timers()  # noqa  # pyright: ignore[reportPrivateUsage]
    allowed_milliseconds = int(seconds * 1000)

    mw.reviewer._show_answer_timer = mw.reviewer.mw.progress.timer(  # pyright: ignore[reportUnknownMemberType, reportPrivateUsage]
        allowed_milliseconds,
        mw.reviewer._on_show_answer_timeout,  # noqa  # pyright: ignore[reportPrivateUsage]
        repeat=False,
        parent=mw.reviewer.mw,
    )

def _auto_start_auto_advance(html: str, anki_card: Card, _display_type: str) -> str:
    if (app.is_initialized()
            and ui_utils.is_displaytype_displaying_review_question(_display_type)
            and is_handled_card(CardEx(anki_card))
            and not mw.reviewer.auto_advance_enabled):
        mw.reviewer.toggle_auto_advance()

    return html

def init() -> None:
    Reviewer._auto_advance_to_answer_if_enabled = _auto_advance_to_answer_if_enabled # type: ignore  # pyright: ignore[reportAttributeAccessIssue, reportPrivateUsage]
    gui_hooks.card_will_show.append(_auto_start_auto_advance)
