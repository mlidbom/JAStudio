"""The keyboard shortcuts that act on the note shown in Anki's reviewer and in its previewer: JAStudio's note view shortcuts, defined once in C#
(NoteViewShortcuts) and shared with JAStudio's workspace. This only binds Anki's keys to them, asking the primary JAStudio for the keys as the
reviewer and the previewer set up theirs, and to run a shortcut as its key is pressed. A shortcut changes a setting or the note, and the card's
page, which is JAStudio's own, reloads itself on either (CardLayout).

Ctrl+O, which opens the shown note in JAStudio's workspace, is among the global shortcuts (global_shortcuts.py), since Anki's browser has it too.
"""
from __future__ import annotations

from typing import TYPE_CHECKING

from aqt import gui_hooks, mw
from jaspythonutils.sysutils import typed
from PyQt6.QtCore import pyqtBoundSignal
from PyQt6.QtGui import QKeySequence, QShortcut

from jastudio.anki_extentions.card_ex import CardEx
from jastudio.ui import asking_jastudio

if TYPE_CHECKING:
    from collections.abc import Callable

    from anki.cards import Card
    from aqt.browser.previewer import Previewer
    from aqt.main import MainWindowState
    from PyQt6.QtWidgets import QWidget


def init() -> None:
    def the_shortcuts_on(the_shown_card: Callable[[], Card | None]) -> dict[str, Callable[[], None]]:
        """Each shortcut by its key, acting on the note of the card the_shown_card finds when the key is pressed: none while JAStudio gives no
        answer."""
        def run(key: str) -> Callable[[], None]:
            def run_it() -> None:
                card = the_shown_card()
                note_id = CardEx(card).id_of_the_jastudio_note() if card else None
                asking_jastudio.for_a_key(lambda jastudio: jastudio.run_the_note_view_shortcut(key, note_id))()

            return run_it

        keys = asking_jastudio.the_answer_or_none(lambda jastudio: jastudio.the_keys_of_the_note_view_shortcuts()) or []
        return {key: run(key) for key in keys}

    # noinspection DuplicatedCode
    def set_shortcut(widget: QWidget, shortcut: str, callback: Callable[[], None]) -> None:
        typed.checked_cast(pyqtBoundSignal, QShortcut(QKeySequence(shortcut), widget).activated).connect(callback)  # pyright: ignore[reportUnknownMemberType]

    def inject_shortcuts_in_previewer(previewer: Previewer) -> None:
        for key, callback in the_shortcuts_on(previewer.card).items():
            set_shortcut(previewer, key, callback)

    # noinspection Annotator
    def inject_shortcuts_in_reviewer(_state: MainWindowState, state_shortcuts: list[tuple[str, Callable[[], None]]]) -> None:  # pyright: ignore
        def remove_shortcut(string: str) -> None:
            for shortcut in state_shortcuts:
                if shortcut[0] == string:
                    state_shortcuts.remove(shortcut)
                    return

        for char in ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9", "a", "o", "e", "u"]:
            remove_shortcut(char)

        for key, callback in the_shortcuts_on(lambda: mw.reviewer.card).items():
            state_shortcuts.append((key, callback))

    gui_hooks.previewer_did_init.append(inject_shortcuts_in_previewer)  # pyright: ignore[reportUnknownMemberType]
    gui_hooks.state_shortcuts_will_change.append(inject_shortcuts_in_reviewer)  # pyright: ignore[reportUnknownMemberType]
