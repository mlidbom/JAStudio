"""How Anki's hooks, its keys and the JA Studio menu ask Anki's primary JAStudio, through the add-on's client (jastudio.primary_jastudio), and
what each does when JAStudio gives no answer: see dev_docs/moving-jastudio-out-of-anki.md.
"""
from __future__ import annotations

from typing import TYPE_CHECKING

from aqt.utils import tooltip

from jastudio import mylog
from jastudio.primary_jastudio.primary_jastudio import NoAnswerFromJAStudio, NoJAStudioRuns
from jastudio.primary_jastudio.primary_jastudio_access_file import PrimaryJAStudioAccessFile, the_primary_jastudios_access_file_of_this_user

if TYPE_CHECKING:
    from collections.abc import Callable

    from jastudio.primary_jastudio.primary_jastudio import PrimaryJAStudio

_the_access_file = PrimaryJAStudioAccessFile(the_primary_jastudios_access_file_of_this_user())


def the_primary_jastudio() -> PrimaryJAStudio:
    """The primary JAStudio as it is now, or NoJAStudioRuns raised while none runs. Finding one anew can raise what else stops it answering."""
    jastudio = _the_access_file.the_primary_jastudio_or_none()
    if jastudio is None:
        raise NoJAStudioRuns
    return jastudio


def for_a_key(request: Callable[[PrimaryJAStudio], None]) -> Callable[[], None]:
    """What a key, or an item of the JA Studio menu, does to make the request of the primary JAStudio. When JAStudio gives no answer, a tooltip
    says why: a person has just asked for something."""
    def make_the_request() -> None:
        try:
            request(the_primary_jastudio())
        except NoAnswerFromJAStudio as no_answer:
            tooltip(str(no_answer))

    return make_the_request


def the_answer_or_none[TAnswer](question: Callable[[PrimaryJAStudio], TAnswer]) -> TAnswer | None:
    """The primary JAStudio's answer to the question, or None when it gives none, which leaves Anki's own behavior: for the hooks of Anki's
    scheduling and its reviewer, which run as Anki shows each card, where a tooltip each time would be in the way. While no JAStudio runs, the
    card says so (jastudio.ui.web.cards_as_jastudio_draws_them)."""
    try:
        return question(the_primary_jastudio())
    except NoJAStudioRuns:
        return None
    except NoAnswerFromJAStudio as no_answer:
        mylog.warning(f"Anki's own behavior holds, as JAStudio gave no answer: {no_answer}")
        return None
