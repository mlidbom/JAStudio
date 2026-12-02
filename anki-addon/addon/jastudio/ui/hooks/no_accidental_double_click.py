from __future__ import annotations

from typing import TYPE_CHECKING, Literal

from aqt import mw
from aqt.reviewer import Reviewer
from aqt.utils import tooltip
from jaspythonutils.sysutils.timeutil import StopWatch
from jaspythonutils.sysutils.typed import non_optional

from jastudio.ui import asking_jastudio

# noinspection PyProtectedMember
_real_show_answer = Reviewer._showAnswer  # pyright: ignore[reportPrivateUsage]
# noinspection PyProtectedMember
_real_answer_card = Reviewer._answerCard  # pyright: ignore[reportPrivateUsage]

if TYPE_CHECKING:
    from collections.abc import Callable

    from jastudio.primary_jastudio.primary_jastudio import ReviewerSettings

_stopwatch = StopWatch()

def _show_answer(reviewer: Reviewer) -> None:
    seconds_before_the_answer_may_be_shown = _the_double_click_guard_while_auto_advance_is_on(lambda settings: settings.seconds_before_the_answer_may_be_shown)
    if seconds_before_the_answer_may_be_shown is not None:
        global _stopwatch
        if non_optional(reviewer.card).time_taken() < seconds_before_the_answer_may_be_shown * 1000:
            tooltip("Blocked accidental doubleclick")
            return
        _stopwatch = StopWatch()
    _real_show_answer(reviewer)

def _answer_card(reviewer: Reviewer, ease: Literal[1, 2, 3, 4]) -> None:
    seconds_before_the_card_may_be_answered = _the_double_click_guard_while_auto_advance_is_on(lambda settings: settings.seconds_before_the_card_may_be_answered)
    if seconds_before_the_card_may_be_answered is not None and _stopwatch.elapsed_seconds() < seconds_before_the_card_may_be_answered:
        tooltip("Blocked accidental doubleclick")
        return

    _real_answer_card(reviewer, ease)

def _the_double_click_guard_while_auto_advance_is_on(setting: Callable[[ReviewerSettings], float | None]) -> float | None:
    """The guard against accidental double clicks that the setting gives, or None while there is none: auto-advance is off, the setting is off,
    or JAStudio gives no answer."""
    if not mw.reviewer.auto_advance_enabled:
        return None
    settings = asking_jastudio.the_answer_or_none(lambda jastudio: jastudio.the_reviewers_settings())
    return setting(settings) if settings is not None else None


def init() -> None:
    Reviewer._showAnswer = _show_answer # type: ignore  # pyright: ignore[reportAttributeAccessIssue, reportPrivateUsage]
    Reviewer._answerCard = _answer_card # type: ignore  # pyright: ignore[reportAttributeAccessIssue, reportPrivateUsage]
