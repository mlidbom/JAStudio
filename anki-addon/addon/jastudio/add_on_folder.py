"""The Anki add-on's own folder, the one Anki loads it from, and the add-on's user files in it, such as its card history and its logs."""
from __future__ import annotations

from pathlib import Path

_the_add_on_folder = Path(__file__).absolute().parent.parent


def user_files() -> Path:
    """The add-on's user files folder, made if it isn't there yet: Anki keeps an add-on's user_files folder when it updates the add-on."""
    folder = _the_add_on_folder / "user_files"
    folder.mkdir(exist_ok=True)
    return folder
