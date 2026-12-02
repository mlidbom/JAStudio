from __future__ import annotations

import os
from typing import TYPE_CHECKING

from aqt import gui_hooks
from jaspythonutils.sysutils.typed import checked_cast, non_optional

from jastudio import mylog
from jastudio.testutils import ex_pytest

is_testing = ex_pytest.is_testing

if TYPE_CHECKING:
    from anki.collection import Collection
    from anki.dbproxy import DBProxy
    from anki.scheduler.v3 import Scheduler  # pyright: ignore[reportMissingTypeStubs]
    from aqt import AnkiQt  # type: ignore[attr-defined]  # pyright: ignore[reportPrivateImportUsage]

    from jastudio.anki_extentions.config_manager_ex import ConfigManagerEx
    from jastudio.ankiutils.ui_utils_interface import IUIUtils

addon_name: str = "should_be_replaced_by_init"

_a_profile_has_opened = False

def is_initialized() -> bool:
    """Whether an Anki profile has opened since Anki started."""
    return _a_profile_has_opened

def anki_config() -> ConfigManagerEx:
    from jastudio.anki_extentions.config_manager_ex import ConfigManagerEx
    return ConfigManagerEx(anki_collection().conf)

def anki_collection() -> Collection:
    from aqt import mw
    if mw.col is None: raise AssertionError("Anki collection not available")
    return mw.col

def anki_db() -> DBProxy: return non_optional(anki_collection().db)

def anki_scheduler() -> Scheduler:
    from anki.scheduler.v3 import Scheduler  # pyright: ignore[reportMissingTypeStubs]
    return checked_cast(Scheduler, anki_collection().sched)

def main_window() -> AnkiQt:
    from aqt import mw
    return non_optional(mw)

def get_ui_utils() -> IUIUtils:
    from jastudio.ankiutils.ui_utils import UIUtils
    return UIUtils(main_window())

def _profile_opened() -> None:
    global _a_profile_has_opened
    _a_profile_has_opened = True
    mylog.info("profile_opened")

gui_hooks.profile_did_open.append(_profile_opened)

user_files_dir = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..\\user_files")
