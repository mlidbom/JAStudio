"""One-time migration of the corpus's vocab (2026-12-11): the parts of speech that were two words for one concept, or whose names
didn't show what they are, as PartOfSpeech.cs has them since:

- "numeric" becomes "numeral": the dictionary's "numeric" and JAStudio's older "numeral" were the same kind of word.
- "adverbial" is dropped: only さえ had it, which the dictionary has as a particle only, and which has "particle" too.
- "prenominal" becomes "noun or verb acting prenominally", the dictionary's own words for it, so that it no longer reads as
  "pre-noun-adjectival", the word class 連体詞.

Only each vocab file's "PartsOfSpeech" list is rewritten, in JAStudio's format: the names in ordinal order, each once.

Usage: python -X utf8 merge_and_rename_parts_of_speech.py <corpus checkout, or any folder holding vocab files>
Afterwards, a full rebuild in the headless JAStudio on that corpus checkout shows what else the change does.
"""

from __future__ import annotations

import json
import re
import sys
from pathlib import Path

RENAMED = {"numeric": "numeral", "prenominal": "noun or verb acting prenominally"}
DROPPED = {"adverbial"}

PARTS_OF_SPEECH = re.compile(r'(?P<indent>[ ]*)"PartsOfSpeech": (?P<list>\[[^\]]*\])')


def migrated(names: list[str]) -> list[str]:
    return sorted({RENAMED.get(name, name) for name in names if name not in DROPPED})


def as_jastudio_writes_it(names: list[str], indent: str) -> str:
    if not names: return "[]"
    items = ",\n".join(f"{indent}  {json.dumps(name, ensure_ascii=False)}" for name in names)
    return f"[\n{items}\n{indent}]"


def main() -> None:
    folder = Path(sys.argv[1])
    changed = 0
    for path in sorted(folder.rglob("*.json")):
        text = path.read_text(encoding="utf-8")
        match = PARTS_OF_SPEECH.search(text)
        if match is None: continue
        names: list[str] = json.loads(match["list"])
        new_names = migrated(names)
        if new_names == names: continue
        new_list = as_jastudio_writes_it(new_names, match["indent"])
        path.write_bytes((text[:match.start("list")] + new_list + text[match.end("list"):]).encode("utf-8"))
        changed += 1
        print(f"{path.relative_to(folder)}: {', '.join(names)} -> {', '.join(new_names)}")

    print(f"\n{changed} vocab changed")


main()
