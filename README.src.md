<!--
  SOURCE of the store README (README schema v3.1). Edit THIS file, then run:  python3 tools/fold.py
  The fold forges HexiumDist/README.md from it with ../libs-Tools/readme-forge/forge_readme.py. Never edit that output.
  Numbers that live in the code come from readme_gen.py ({{gen ...}}); every setting goes through {{key ...}}.
-->
# 🚫 Get Off My Lawn

{{rune ᛉ | GET OFF MY LAWN | YOUR WARD KEEPS THEM OUT | 0891b2}}
{{badge VERSION | {{version}} | 8b1e1e}}
{{badge SERVER ONLY | NOTHING FOR PLAYERS TO INSTALL | 1f4e79}}

| 🧌 **Kept out** | 🚫 **No spawns** | 🚪 **Doors shut** | 🗣️ **Trespass** |
|:-:|:-:|:-:|:-:|
| creatures bounced out | nothing appears inside | left open, closed | the owner is told |

> *"He built the stone, he lit the runes, and still the greydwarf walked through the gate like it paid rent. Now the stone answers back."*

### Your ward finally keeps the greydwarfs out. Nobody installs a thing.

A vanilla ward stops other players from building inside it. It does nothing about the troll walking through the gate. Get Off My Lawn makes every switched-on player ward a creature barrier, stops anything spawning inside it, closes the doors people leave open and tells you when someone walks in uninvited.

It all runs on the dedicated server, on the world's own data, so Steam, Xbox and PlayStation players in a crossplay world get it with the plain game.

---

{{rune ᛞ | NEW IN {{version}} | NOTHING SPAWNS INSIDE | 8b1e1e}}

**Nothing spawns inside your ward any more, bounced creatures land on the real ground, and you hear about visitors.**

| You | It |
|---|---|
| **build inside an active ward** | wild creatures that would spawn there are removed the moment they appear ({{key NoSpawnInsideWards}}) |
| **ward a base on a hill or on raised ground** | a bounced creature lands on the ground the players see, terraforming included, not in mid-air or under it |
| **ward a base by the sea or beside a neighbour** | the bounce tries angles around the ward for dry, open ground, so creatures no longer land in the water or in someone's wall |
| **are away while a stranger walks into your ward** | if you are online you get a whisper in chat naming them, and the ward flashes |

🔹 Also: wards whose stone sits just outside the area players are loading now count too, so creatures in that strip are no longer missed.

---

{{rune ᚾ | BEFORE YOU INSTALL | READ THIS | b8860b}}

| | If… | Then… |
|---|---|---|
| 🏰 | you run a **dedicated server** | install it there only. Players install nothing, on any platform. |
| 🛡️ | you want a ward to count | it must be **switched on**, exactly like vanilla build protection |
| ⚔️ | you want raids to reach your base | turn {{key IncludeEventCreatures}} off; by default an active ward keeps raids out |
| 🗣️ | you get a trespass whisper | it shows under your own name in chat, in the soft whisper colour; vanilla writes whispers in lower case |

---

{{rune ᚦ | I | KEPT OUT | 0891b2}}

**Every switched-on player ward keeps wild creatures out of its radius.**

| You | It |
|---|---|
| 🧌 **watch a troll walk in** | it is put back just outside the edge ({{key Mode}} Bounce), or removed (Despawn) |
| 🌱 **build where things spawn** | wild creatures that spawn inside the ward are removed at once ({{key NoSpawnInsideWards}}) |
| 🐺 **tame a wolf in a warded pen** | tamed creatures, creatures being tamed, newborns, summons and bosses are never touched |
| 🔁 **see one keep charging** | {{key DespawnAfterBounces}} removes a creature bounced that many times in {{key BounceWindowSeconds}} (off by default) |
| 📏 **want a bigger barrier** | {{key WardRadius}} (32 m, a vanilla ward's own reach) and {{key RadiusBonus}} |

<details>
<summary>📖 <b>Read the saga</b> — how a server moves a creature it cannot see</summary>

**The server has no creatures.** A dedicated server builds nothing near players: a creature there is only a record owned by the player's game that runs its AI. So the server takes the record for a moment ({{key OwnershipHandBackDelay}}), writes the new position past everything the player's game still has in flight, and hands it back. The creature snaps to the new spot and carries on.

**Where it lands.** The straight line out from the ward first, then angles around it, each spot measured on the ground the players actually see: the game's own terrain recipe, hoe and pickaxe work included. Walkers need dry ground clear of buildings, trees and rocks; serpents need water; flyers keep their height above the ground.

**No spawning.** Everything a player's game spawns reaches the server as a new record. A wild creature that arrives inside an active ward is removed before it takes a step.

**What it costs.** A bounced creature is frozen and cannot be hit for the hand-back (0.75 s), and a running troll gets about one stride inside the edge before it is put back. Lower {{key ScanInterval}} for a tighter line.

</details>

---

{{rune ᛜ | II | DOORS THAT CLOSE | 0891b2}}

**A door left open inside an active ward closes itself.**

| You | It |
|---|---|
| 🚪 **leave a gate open** | it closes after {{key Delay}} seconds |
| 🧍 **stand in the doorway** | it waits until nobody is within {{key PlayerClearance}} m |
| 🌉 **lower a drawbridge** | left alone: drawbridges and shutters are on {{key ExcludedDoorPrefabs}} |
| 🗝️ **open a crypt door** | key doors and one-way dungeon doors are never touched |

---

{{rune ᛊ | III | A SHIELD YOU CAN SEE | 0891b2}}

**The ward's own vanilla shield shimmers when it does something.**

| You | It |
|---|---|
| 🧌 **watch it repel a creature** | the ward flashes its dome, at most every {{key MinInterval}} s |
| ✨ **want the dome always showing** | {{key AlwaysVisible}} pulses it every {{key AlwaysVisibleInterval}} s |

It is the game's own shield effect, sent from the server, so only players close enough to have the ward loaded see it.

---

{{rune ᚨ | IV | THE TRESPASS WHISPER | 0891b2}}

**Someone walks into your ward uninvited, and you hear about it.**

| You | It |
|---|---|
| 🗣️ **are online when a stranger walks in** | a whisper in your chat names them and the ward's spot |
| 🤝 **added them to the ward** | permitted players and the builder are never reported |
| ⏱️ **have a regular visitor** | once per visit, and not again for {{key CooldownSeconds}} s |
| 🔦 **want everyone nearby to see it** | {{key FlashShield}} flashes the ward when they cross the line |

---

{{rune ᛃ | THE LEDGER | DEFAULT DIALS | 3d3d3d}}

**What the main dials are set to out of the box.** All set on the server.

{{gen ledger}}

---

{{rune ᚠ | THE TOOLBOX | QUICK START | 1b1b1b | 8b1e1e | e8c35a}}

**First ten minutes:** drop `GetOffMyLawn.dll` into the server's `BepInEx/plugins` → restart → switch on a ward → watch the next greydwarf get put back over the line. The server log prints a summary every 5 minutes when anything happened; {{key VerboseLogging}} logs every bounce, stopped spawn, door and trespass.

---

{{rune ᚷ | MULTIPLAYER | WHO NEEDS WHAT | 1f4e79}}

| 🌍 Works with vanilla players | 🏰 Needs it on the server | 🤝 Needs it on both ends |
|---|---|---|
| everything: every player, PC or console, uses the plain game | everything: it is a server-only mod | nothing |

**Player-hosted worlds:** it runs on the host too. The host's own creatures are moved directly; spawns are stopped on a dedicated server, where every spawn arrives from a player's game.

---

{{rune ᛗ | COMPATIBILITY | OTHER MODS | 2e5e3a}}

| Mod | How they get on |
|---|---|
| **Modded wards** | count if they use the vanilla ward component with the player faction; dvergr faction wards stay vanilla |
| **Wonderland**, **TortalPortal Lite** | checked: each touches object ownership only for its own objects |
| **Client mods** | none needed; players with mods are unaffected |

---

{{rune ᛚ | SETTINGS | SERVER CONFIG | b8860b}}

`BepInEx/config/wubarrk.getoffmylawn.cfg` **on the server**, picked up within 5 seconds, no restart.

<details>
<summary>🔒 <b>Server</b> — every setting lives on the server</summary>

| Section | Settings |
|---|---|
| 1 - General | {{key Enabled}} · {{key VerboseLogging}} · {{key ScanInterval}} · {{key OwnershipHandBackDelay}} |
| 2 - Creature Blocking | {{key Enabled}} · {{key Mode}} · {{key NoSpawnInsideWards}} · {{key WardRadius}} · {{key RadiusBonus}} · {{key BounceMargin}} · {{key MaxVerticalDistance}} · {{key IncludeAnimals}} · {{key IncludeBosses}} · {{key IncludeEventCreatures}} · {{key SkipTamingInProgress}} · {{key ExcludedFactions}} · {{key ExcludedPrefabs}} · {{key DespawnAfterBounces}} · {{key BounceWindowSeconds}} |
| 3 - Auto Close Doors | {{key Enabled}} · {{key Delay}} · {{key PlayerClearance}} · {{key OnlyInsideWards}} · {{key ExcludedDoorPrefabs}} |
| 4 - Visible Shield | {{key Enabled}} · {{key AlwaysVisible}} · {{key AlwaysVisibleInterval}} · {{key MinInterval}} |
| 5 - Trespass Notice | {{key Enabled}} · {{key CooldownSeconds}} · {{key FlashShield}} |

Every entry carries its own description and range in the file.

</details>

---

{{rune ᛟ | CREDITS | THANK YOU | 1b1b1b | c9a227 | 1b1b1b}}

**Needs:** BepInExPack for Valheim · **Ground probe:** shared with *TortalPortal Lite* · *Made by Wubarrk.*

<details>
<summary>ᛟ <b>The runes on this page</b> — every banner is sealed with one</summary>

{{runes}}

</details>
