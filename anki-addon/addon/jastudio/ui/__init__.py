from __future__ import annotations


def init() -> None:
    from jastudio.ui import hooks, jastudio_menu, menus, timing_hacks, web
    hooks.init()
    timing_hacks.init()
    jastudio_menu.init()
    web.init()
    menus.init()
