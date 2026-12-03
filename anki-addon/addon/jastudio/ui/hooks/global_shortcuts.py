from __future__ import annotations

from typing import TYPE_CHECKING

from aqt import gui_hooks, mw
from PyQt6.QtCore import pyqtBoundSignal
from PyQt6.QtGui import QKeySequence, QShortcut
from PyQt6.QtWidgets import QWidget

from jaspythonutils.sysutils import ex_assert, typed
from jaspythonutils.sysutils.typed import checked_cast
from jastudio.anki_extentions.card_ex import CardEx
from jastudio.ankiutils import app
from jastudio.ui import asking_jastudio
from jastudio.ui.hooks import history_navigator

if TYPE_CHECKING:
    from collections.abc import Callable

    from anki.cards import Card
    from aqt.browser import Browser  # type: ignore[attr-defined]  # pyright: ignore[reportPrivateImportUsage]
    from aqt.browser.previewer import Previewer


toggle_the_workspace_window = asking_jastudio.for_a_key(lambda jastudio: jastudio.toggle_the_workspace_window())
"""Ctrl+Shift+O: shows JAStudio's workspace, or hides it."""

toggle_the_note_search = asking_jastudio.for_a_key(lambda jastudio: jastudio.toggle_the_note_search())
"""Ctrl+S: opens JAStudio's workspace on its search, or closes the search."""


def show_in_the_workspace_the_note_of(the_shown_card: Callable[[], Card | None]) -> Callable[[], None]:
    """Ctrl+O, in a window whose shown card the_shown_card finds when the key is pressed: opens the JAStudio note whose study-note holds the card
    in JAStudio's workspace. A card of another note type opens nothing."""
    def show_it() -> None:
        card = the_shown_card()
        note_id = CardEx(card).id_of_the_jastudio_note() if card else None
        if note_id is not None:
            asking_jastudio.for_a_key(lambda jastudio: jastudio.show_the_note_in_the_workspace(note_id))()

    return show_it


def init() -> None:
    def the_shortcuts_on(the_shown_card: Callable[[], Card | None]) -> dict[str, Callable[[], None]]:
        """Each shortcut by its key, in a window whose shown card the_shown_card finds when a key is pressed."""
        return {
            "Alt+Left": history_navigator.navigator.navigate_back,
            "Alt+Right": history_navigator.navigator.navigate_forward,
            # The JA Studio menu shows these three (jastudio_menu.py) without binding them.
            "Ctrl+s": toggle_the_note_search,
            "Ctrl+Shift+o": toggle_the_workspace_window,
            "Ctrl+o": show_in_the_workspace_the_note_of(the_shown_card),
            "F5": lambda: app.get_ui_utils().refresh()
        }

    # noinspection DuplicatedCode
    def set_shortcut(widget: QWidget, shortcut: str, callback: Callable[[], None]) -> None:
        typed.checked_cast(pyqtBoundSignal, QShortcut(QKeySequence(shortcut), widget).activated).connect(callback)  # pyright: ignore[reportUnknownMemberType]

    def bind(widget: QWidget, shortcuts: dict[str, Callable[[], None]]) -> None:
        for key, callback in shortcuts.items():
            set_shortcut(widget, key, callback)

    def disable_escape(widget: QWidget) -> None:
        set_shortcut(widget, "Escape", lambda: None)

    def bind_in_the_previewer(previewer: Previewer) -> None:
        bind(previewer, the_shortcuts_on(previewer.card))
        disable_escape(previewer)

    def bind_in_the_browser(browser: Browser) -> None:
        bind(browser, the_shortcuts_on(lambda: browser.card))
        disable_escape(browser)

    ex_assert.not_none(history_navigator.navigator, "History navigator needs to be initialized before global shortcuts are bound")

    bind(checked_cast(QWidget, mw), the_shortcuts_on(lambda: mw.reviewer.card))

    gui_hooks.previewer_did_init.append(bind_in_the_previewer)  # pyright: ignore[reportUnknownMemberType]
    gui_hooks.browser_will_show.append(bind_in_the_browser)
