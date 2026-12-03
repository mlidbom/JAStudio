from __future__ import annotations

from typing import TYPE_CHECKING

if TYPE_CHECKING:
    from anki.cards import CardId


def open_card_by_id(card_id: CardId) -> str:
    return f"cid:{card_id}"
