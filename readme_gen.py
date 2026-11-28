"""Generated blocks for README.src.md (called by libs-Tools/readme-forge/forge_readme.py).

The Ledger is read from GomlConfig.cs (every config.Bind call), so the store page always shows the defaults and ranges
the DLL ships with.
"""
import os
import re

HERE = os.path.dirname(os.path.abspath(__file__))

RUNE_SEALS = {
    "ᛉ": "the name: the ward that keeps them out",
    "ᛞ": "what is new",
    "ᚾ": "what you need to know first",
    "ᚦ": "creatures kept out",
    "ᛜ": "the doors that close themselves",
    "ᛊ": "the shield you can see",
    "ᚨ": "the trespass whisper",
    "ᛃ": "the ledger of defaults",
    "ᚠ": "the toolbox",
    "ᚷ": "multiplayer",
    "ᛗ": "other mods",
    "ᛚ": "the settings",
    "ᛟ": "the credits",
}

LEDGER = [
    ("2 - Creature Blocking", "WardRadius", "barrier radius, m"),
    ("2 - Creature Blocking", "BounceMargin", "how far outside the edge a creature lands, m"),
    ("2 - Creature Blocking", "NoSpawnInsideWards", "nothing spawns inside a ward"),
    ("2 - Creature Blocking", "IncludeEventCreatures", "raids kept out"),
    ("1 - General", "ScanInterval", "seconds between scans"),
    ("3 - Auto Close Doors", "Delay", "seconds before an open door closes"),
    ("3 - Auto Close Doors", "PlayerClearance", "never shut on someone this close, m"),
    ("5 - Trespass Notice", "Enabled", "trespass whisper"),
    ("5 - Trespass Notice", "CooldownSeconds", "seconds before the same visitor is reported again"),
]


def _binds():
    with open(os.path.join(HERE, "GomlConfig.cs"), encoding="utf-8-sig") as fh:
        src = fh.read()
    sections = dict(re.findall(r'const string (\w+) = "([^"]+)";', src))
    out = {}
    for m in re.finditer(r'config\.Bind\((\w+), "(\w+)", ([^,]+),(.*?)\);\n', src, re.S):
        sec = sections.get(m.group(1), m.group(1))
        rng = re.search(r'AcceptableValueRange<\w+>\(([-0-9.e]+)f?, ([-0-9.e]+)f?\)', m.group(4))
        out[(sec, m.group(2))] = (m.group(3).strip(), rng.group(1) if rng else "", rng.group(2) if rng else "")
    return out


def _num(v):
    v = v.rstrip("f")
    try:
        f = float(v)
    except ValueError:
        return v
    return f"{int(f):,}" if f == int(f) else f"{f:g}"


def ledger(forge=None):
    binds = _binds()
    rows = ["| Dial | Setting | Default | Range |", "|---|---|---|---|"]
    for sec, key, label in LEDGER:
        if (sec, key) not in binds:
            raise SystemExit(f"readme_gen: {sec} / {key} is not bound in GomlConfig.cs")
        default, lo, hi = binds[(sec, key)]
        shown = default if default in ("true", "false") else _num(default)
        rng = f"{_num(lo)} to {_num(hi)}" if lo else "on / off"
        rows.append(f"| {label} | `{key}` ({sec.split(' - ')[0]}) | **{shown}** | {rng} |")
    return "\n".join(rows)
