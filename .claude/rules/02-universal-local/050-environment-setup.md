# Environment setup

**The Python venv directory must be named exactly `venv/` (never `.venv/`).** All scripts, CI workflows, and
tool configurations expect this path. If you find a `.venv/`, it was created by a misconfigured prior setup —
remove it and use `venv/`.

**Linux / CI:** run `./setup-dev.sh` to set the environment up. The .NET specifications that run the add-on's Python use
the checkout's `venv`, or the one `JASTUDIO_VENV_PATH` names.
