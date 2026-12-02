"""An Anki add-on that lets an aigent drive the Anki of its own (dev_scripts/start-an-anki-of-its-own.ps1) without the keyboard or the mouse, which
are Magnus's: it runs each Python script dropped in the base folder's driver/inbox inside Anki, on its main thread, and writes what the script
printed, or the exception it raised, to driver/outbox, by the script's name. dev_scripts/run-in-the-anki-of-its-own.ps1 drops one and waits for
what it wrote.

A script gets mw, Anki's main window, among its globals. It runs while Anki waits: one that needs Anki to go on first, such as to load a page,
is sent in parts.

Only the Anki of its own loads this add-on: it runs whatever lands in the inbox.
"""
from __future__ import annotations

import contextlib
import io
import traceback
from pathlib import Path

from aqt import mw
from aqt.qt import QTimer

_HOW_OFTEN_THE_INBOX_IS_LOOKED_IN_IN_MILLISECONDS = 200


def _the_driver_folder() -> Path:
    assert mw is not None
    return Path(mw.pm.base) / "driver"


def _run_what_came() -> None:
    inbox = _the_driver_folder() / "inbox"
    outbox = _the_driver_folder() / "outbox"
    for script in sorted(inbox.glob("*.py")):
        printed = io.StringIO()
        try:
            with contextlib.redirect_stdout(printed), contextlib.redirect_stderr(printed):
                exec(compile(script.read_text(encoding="utf-8"), str(script), "exec"), {"__name__": "__driven__", "mw": mw})
        except Exception:  # what a script raises is its answer, written to the outbox, and the driver goes on with the next
            printed.write(traceback.format_exc())
        outbox.mkdir(parents=True, exist_ok=True)
        (outbox / f"{script.stem}.out").write_text(printed.getvalue(), encoding="utf-8")
        script.unlink()


def _start() -> None:
    (_the_driver_folder() / "inbox").mkdir(parents=True, exist_ok=True)
    timer = QTimer(mw)
    timer.timeout.connect(_run_what_came)
    timer.start(_HOW_OFTEN_THE_INBOX_IS_LOOKED_IN_IN_MILLISECONDS)


_start()
