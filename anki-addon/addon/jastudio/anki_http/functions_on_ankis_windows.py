"""The functions JAStudio calls in Anki over HTTP that drive Anki's own windows, by the names JAStudio calls them by.

Each returns at once: Anki does the work on its main thread afterwards (AnkisWindows).
"""
from __future__ import annotations

from typing import TYPE_CHECKING

if TYPE_CHECKING:
    from collections.abc import Callable

    from jastudio.anki_http.anki_for_jastudio import AnkisWindows
    from jastudio.anki_http.functions_on_the_collection import JsonValue


class FunctionsOnAnkisWindows:
    def __init__(self, windows: AnkisWindows) -> None:
        self._windows: AnkisWindows = windows
        self.by_name: dict[str, Callable[..., JsonValue]] = {
            "browser_execute_lookup": self.browser_execute_lookup,
            "browser_execute_lookup_and_show_previewer": self.browser_execute_lookup_and_show_previewer,
            "ui_show_tooltip": self.ui_show_tooltip,
            "ui_refresh": self.ui_refresh,
        }
        """Each function by the name JAStudio calls it by."""

    def browser_execute_lookup(self, query: str) -> None:
        """Opens Anki's browser, if it isn't open, and runs the query in it: a search in Anki's search syntax."""
        self._windows.open_the_browser_on(query)

    def browser_execute_lookup_and_show_previewer(self, query: str) -> None:
        """As browser_execute_lookup, and opens Anki's previewer on what the query finds."""
        self._windows.open_the_browser_and_the_previewer_on(query)

    def ui_show_tooltip(self, message: str, period_ms: int) -> None:
        """Shows the message in Anki's tooltip for that many milliseconds."""
        # todo: remove ui_show_tooltip, with C#'s IAnkisWindows.ShowATooltip, once the branch unidic has merged main (jastudio-owner-rep,
        #   2026-12-11). JAStudio on main no longer calls it: its passing messages show in its workspace. The JAStudio Magnus runs from
        #   worktree_1, on unidic, still does, and his Anki loads this add-on from the main checkout.
        self._windows.show_a_tooltip(message, period_ms)

    def ui_refresh(self) -> None:
        """Has Anki's reviewer, previewer and browser draw what they show again."""
        # todo: remove ui_refresh, with C#'s IAnkisWindows.Refresh, once the branch unidic has merged main (jastudio-owner-rep, 2026-12-11).
        #   JAStudio on main no longer calls it. The JAStudio Magnus runs from worktree_1, on unidic, may still, and his Anki loads this
        #   add-on from the main checkout.
        self._windows.refresh()
