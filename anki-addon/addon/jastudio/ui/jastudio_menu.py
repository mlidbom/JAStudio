from __future__ import annotations

from jaspythonutils.sysutils.typed import non_optional

from jastudio.ankiutils.app import main_window
from jastudio.ui.hooks.global_shortcuts import show_in_the_workspace_the_note_of, toggle_the_note_search, toggle_the_workspace_window


def init() -> None:
    """Adds the JA Studio menu to Anki's menu bar: how to find JAStudio from Anki. Its shortcuts are only shown here: global_shortcuts.py
    binds them, in Anki's browser and previewer too."""
    menu = non_optional(main_window().form.menubar.addMenu("&JA Studio"))
    menu.addAction("&Workspace\tCtrl+Shift+O", toggle_the_workspace_window)  # pyright: ignore[reportUnknownMemberType]
    menu.addAction("&Search notes\tCtrl+S", toggle_the_note_search)  # pyright: ignore[reportUnknownMemberType]
    menu.addAction("&Open the reviewed note in the workspace\tCtrl+O", show_in_the_workspace_the_note_of(lambda: main_window().reviewer.card))  # pyright: ignore[reportUnknownMemberType]
