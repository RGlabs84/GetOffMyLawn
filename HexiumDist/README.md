<!-- README schema v3 -->
<!-- README schema v3.1 -->
# 🚫 Get Off My Lawn

![ᛉ GET OFF MY LAWN · YOUR WARD KEEPS THEM OUT](https://img.shields.io/badge/GET_OFF_MY_LAWN-YOUR_WARD_KEEPS_THEM_OUT-0891b2?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNSAxM1YxTTUgNkwxIDJNNSA2TDkgMiIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjNzdjMmQ0IiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B)
![VERSION · 0.3.4](https://img.shields.io/badge/VERSION-0.3.4-8b1e1e?style=for-the-badge&labelColor=1b1b1b)
![SERVER ONLY · NOTHING FOR PLAYERS TO INSTALL](https://img.shields.io/badge/SERVER_ONLY-NOTHING_FOR_PLAYERS_TO_INSTALL-1f4e79?style=for-the-badge&labelColor=1b1b1b)

| 🧌 **Kept out** | 🚫 **No spawns** | 🚪 **Doors shut** | 🗣️ **Trespass** |
|:-:|:-:|:-:|:-:|
| creatures bounced out | nothing appears inside | left open, closed | the owner is told |

> *"He built the stone, he lit the runes, and still the greydwarf walked through the gate like it paid rent. Now the stone answers back."*

### Your ward finally keeps the greydwarfs out. Nobody installs a thing.

A vanilla ward stops other players from building inside it. It does nothing about the troll walking through the gate. Get Off My Lawn makes every switched-on player ward a creature barrier, stops anything spawning inside it, closes the doors people leave open and tells you when someone walks in uninvited.

It all runs on the dedicated server, on the world's own data, so Steam, Xbox and PlayStation players in a crossplay world get it with the plain game.

---

![ᛞ NEW IN 0.3.4 · NOTHING SPAWNS INSIDE](https://img.shields.io/badge/NEW_IN_0.3.4-NOTHING_SPAWNS_INSIDE-8b1e1e?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMSAyVjEyTDkgMlYxMkwxIDIiIGZpbGw9Im5vbmUiIHN0cm9rZT0iI2JmODM4MyIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D)

**Nothing spawns inside your ward any more, bounced creatures land on the real ground, and you hear about visitors.**

| You | It |
|---|---|
| **build inside an active ward** | wild creatures that would spawn there are removed the moment they appear (`NoSpawnInsideWards`) |
| **ward a base on a hill or on raised ground** | a bounced creature lands on the ground the players see, terraforming included, not in mid-air or under it |
| **ward a base by the sea or beside a neighbour** | the bounce tries angles around the ward for dry, open ground, so creatures no longer land in the water or in someone's wall |
| **are away while a stranger walks into your ward** | if you are online you get a whisper in chat naming them, and the ward flashes |

🔹 Also: wards whose stone sits just outside the area players are loading now count too, so creatures in that strip are no longer missed.

---

![ᚾ BEFORE YOU INSTALL · READ THIS](https://img.shields.io/badge/BEFORE_YOU_INSTALL-READ_THIS-b8860b?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNSAxVjEzTTIgNUw4IDkiIGZpbGw9Im5vbmUiIHN0cm9rZT0iI2Q3YmM3OCIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D)

| | If… | Then… |
|---|---|---|
| 🏰 | you run a **dedicated server** | install it there only. Players install nothing, on any platform. |
| 🛡️ | you want a ward to count | it must be **switched on**, exactly like vanilla build protection |
| ⚔️ | you want raids to reach your base | turn `IncludeEventCreatures` off; by default an active ward keeps raids out |
| 🗣️ | you get a trespass whisper | it shows under your own name in chat, in the soft whisper colour; vanilla writes whispers in lower case |

---

![ᚦ I · KEPT OUT](https://img.shields.io/badge/I-KEPT_OUT-0891b2?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxVjEzTTMgNEw4IDdMMyAxMCIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjNzdjMmQ0IiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B)

**Every switched-on player ward keeps wild creatures out of its radius.**

| You | It |
|---|---|
| 🧌 **watch a troll walk in** | it is put back just outside the edge (`Mode` Bounce), or removed (Despawn) |
| 🌱 **build where things spawn** | wild creatures that spawn inside the ward are removed at once (`NoSpawnInsideWards`) |
| 🐺 **tame a wolf in a warded pen** | tamed creatures, creatures being tamed, newborns, summons and bosses are never touched |
| 🔁 **see one keep charging** | `DespawnAfterBounces` removes a creature bounced that many times in `BounceWindowSeconds` (off by default) |
| 📏 **want a bigger barrier** | `WardRadius` (32 m, a vanilla ward's own reach) and `RadiusBonus` |

<details>
<summary>📖 <b>Read the saga</b> — how a server moves a creature it cannot see</summary>

**The server has no creatures.** A dedicated server builds nothing near players: a creature there is only a record owned by the player's game that runs its AI. So the server takes the record for a moment (`OwnershipHandBackDelay`), writes the new position past everything the player's game still has in flight, and hands it back. The creature snaps to the new spot and carries on.

**Where it lands.** The straight line out from the ward first, then angles around it, each spot measured on the ground the players actually see: the game's own terrain recipe, hoe and pickaxe work included. Walkers need dry ground clear of buildings, trees and rocks; serpents need water; flyers keep their height above the ground.

**No spawning.** Everything a player's game spawns reaches the server as a new record. A wild creature that arrives inside an active ward is removed before it takes a step.

**What it costs.** A bounced creature is frozen and cannot be hit for the hand-back (0.75 s), and a running troll gets about one stride inside the edge before it is put back. Lower `ScanInterval` for a tighter line.

</details>

---

![ᛜ II · DOORS THAT CLOSE](https://img.shields.io/badge/II-DOORS_THAT_CLOSE-0891b2?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNSAxTDkgN0w1IDEzTDEgN1oiIGZpbGw9Im5vbmUiIHN0cm9rZT0iIzc3YzJkNCIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D)

**A door left open inside an active ward closes itself.**

| You | It |
|---|---|
| 🚪 **leave a gate open** | it closes after `Delay` seconds |
| 🧍 **stand in the doorway** | it waits until nobody is within `PlayerClearance` m |
| 🌉 **lower a drawbridge** | left alone: drawbridges and shutters are on `ExcludedDoorPrefabs` |
| 🗝️ **open a crypt door** | key doors and one-way dungeon doors are never touched |

---

![ᛊ III · A SHIELD YOU CAN SEE](https://img.shields.io/badge/III-A_SHIELD_YOU_CAN_SEE-0891b2?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNyAxTDIgNkw4IDhMMyAxMyIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjNzdjMmQ0IiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B)

**The ward's own vanilla shield shimmers when it does something.**

| You | It |
|---|---|
| 🧌 **watch it repel a creature** | the ward flashes its dome, at most every `MinInterval` s |
| ✨ **want the dome always showing** | `AlwaysVisible` pulses it every `AlwaysVisibleInterval` s |

It is the game's own shield effect, sent from the server, so only players close enough to have the ward loaded see it.

---

![ᚨ IV · THE TRESPASS WHISPER](https://img.shields.io/badge/IV-THE_TRESPASS_WHISPER-0891b2?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTTMgMUw4IDVNMyA1TDggOSIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjNzdjMmQ0IiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B)

**Someone walks into your ward uninvited, and you hear about it.**

| You | It |
|---|---|
| 🗣️ **are online when a stranger walks in** | a whisper in your chat names them and the ward's spot |
| 🤝 **added them to the ward** | permitted players and the builder are never reported |
| ⏱️ **have a regular visitor** | once per visit, and not again for `CooldownSeconds` s |
| 🔦 **want everyone nearby to see it** | `FlashShield` flashes the ward when they cross the line |

---

![ᛃ THE LEDGER · DEFAULT DIALS](https://img.shields.io/badge/THE_LEDGER-DEFAULT_DIALS-3d3d3d?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNCAyTDEgNUw0IDhNNiA2TDkgOUw2IDEyIiBmaWxsPSJub25lIiBzdHJva2U9IiM5NDk0OTQiIHN0cm9rZS13aWR0aD0iMi40IiBzdHJva2UtbGluZWNhcD0icm91bmQiIHN0cm9rZS1saW5lam9pbj0icm91bmQiLz48L3N2Zz4%3D)

**What the main dials are set to out of the box.** All set on the server.

| Dial | Setting | Default | Range |
|---|---|---|---|
| barrier radius, m | `WardRadius` (2) | **32** | 0 to 150 |
| how far outside the edge a creature lands, m | `BounceMargin` (2) | **2** | 0.5 to 20 |
| nothing spawns inside a ward | `NoSpawnInsideWards` (2) | **true** | on / off |
| raids kept out | `IncludeEventCreatures` (2) | **true** | on / off |
| seconds between scans | `ScanInterval` (1) | **0.3** | 0.1 to 5 |
| seconds before an open door closes | `Delay` (3) | **10** | 1 to 600 |
| never shut on someone this close, m | `PlayerClearance` (3) | **3** | 0 to 30 |
| trespass whisper | `Enabled` (5) | **true** | on / off |
| seconds before the same visitor is reported again | `CooldownSeconds` (5) | **300** | 10 to 86,400 |

---

![ᚠ THE TOOLBOX · QUICK START](https://img.shields.io/badge/THE_TOOLBOX-QUICK_START-1b1b1b?style=for-the-badge&labelColor=8b1e1e&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTTMgNUw4IDFNMyA5TDggNSIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjZThjMzVhIiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B)

**First ten minutes:** drop `GetOffMyLawn.dll` into the server's `BepInEx/plugins` → restart → switch on a ward → watch the next greydwarf get put back over the line. The server log prints a summary every 5 minutes when anything happened; `VerboseLogging` logs every bounce, stopped spawn, door and trespass.

---

![ᚷ MULTIPLAYER · WHO NEEDS WHAT](https://img.shields.io/badge/MULTIPLAYER-WHO_NEEDS_WHAT-1f4e79?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMSAxTDkgMTNNOSAxTDEgMTMiIGZpbGw9Im5vbmUiIHN0cm9rZT0iIzgzOWRiNSIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D)

| 🌍 Works with vanilla players | 🏰 Needs it on the server | 🤝 Needs it on both ends |
|---|---|---|
| everything: every player, PC or console, uses the plain game | everything: it is a server-only mod | nothing |

**Player-hosted worlds:** it runs on the host too. The host's own creatures are moved directly; spawns are stopped on a dedicated server, where every spawn arrives from a player's game.

---

![ᛗ COMPATIBILITY · OTHER MODS](https://img.shields.io/badge/COMPATIBILITY-OTHER_MODS-2e5e3a?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMSAxM1YxTDkgN005IDEzVjFMMSA3IiBmaWxsPSJub25lIiBzdHJva2U9IiM4Y2E2OTIiIHN0cm9rZS13aWR0aD0iMi40IiBzdHJva2UtbGluZWNhcD0icm91bmQiIHN0cm9rZS1saW5lam9pbj0icm91bmQiLz48L3N2Zz4%3D)

| Mod | How they get on |
|---|---|
| **Modded wards** | count if they use the vanilla ward component with the player faction; dvergr faction wards stay vanilla |
| **Wonderland**, **TortalPortal Lite** | checked: each touches object ownership only for its own objects |
| **Client mods** | none needed; players with mods are unaffected |

---

![ᛚ SETTINGS · SERVER CONFIG](https://img.shields.io/badge/SETTINGS-SERVER_CONFIG-b8860b?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTDggNSIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjZDdiYzc4IiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B)

`BepInEx/config/wubarrk.getoffmylawn.cfg` **on the server**, picked up within 5 seconds, no restart.

<details>
<summary>🔒 <b>Server</b> — every setting lives on the server</summary>

| Section | Settings |
|---|---|
| 1 - General | `Enabled` · `VerboseLogging` · `ScanInterval` · `OwnershipHandBackDelay` |
| 2 - Creature Blocking | `Enabled` · `Mode` · `NoSpawnInsideWards` · `WardRadius` · `RadiusBonus` · `BounceMargin` · `MaxVerticalDistance` · `IncludeAnimals` · `IncludeBosses` · `IncludeEventCreatures` · `SkipTamingInProgress` · `ExcludedFactions` · `ExcludedPrefabs` · `DespawnAfterBounces` · `BounceWindowSeconds` |
| 3 - Auto Close Doors | `Enabled` · `Delay` · `PlayerClearance` · `OnlyInsideWards` · `ExcludedDoorPrefabs` |
| 4 - Visible Shield | `Enabled` · `AlwaysVisible` · `AlwaysVisibleInterval` · `MinInterval` |
| 5 - Trespass Notice | `Enabled` · `CooldownSeconds` · `FlashShield` |

Every entry carries its own description and range in the file.

</details>

---

![ᛟ CREDITS · THANK YOU](https://img.shields.io/badge/CREDITS-THANK_YOU-1b1b1b?style=for-the-badge&labelColor=c9a227&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMiAxM0w4IDZMNSAyTDIgNkw4IDEzIiBmaWxsPSJub25lIiBzdHJva2U9IiMxYjFiMWIiIHN0cm9rZS13aWR0aD0iMi40IiBzdHJva2UtbGluZWNhcD0icm91bmQiIHN0cm9rZS1saW5lam9pbj0icm91bmQiLz48L3N2Zz4%3D)

**Needs:** BepInExPack for Valheim · **Ground probe:** shared with *TortalPortal Lite* · *Made by Wubarrk.*

<details>
<summary>ᛟ <b>The runes on this page</b> — every banner is sealed with one</summary>

| Rune | Means | Seals |
|---|---|---|
| ![ᛉ Algiz](https://img.shields.io/badge/-ALGIZ-0891b2?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNSAxM1YxTTUgNkwxIDJNNSA2TDkgMiIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjNzdjMmQ0IiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B) | the elk, protection | the name: the ward that keeps them out |
| ![ᛞ Dagaz](https://img.shields.io/badge/-DAGAZ-8b1e1e?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMSAyVjEyTDkgMlYxMkwxIDIiIGZpbGw9Im5vbmUiIHN0cm9rZT0iI2JmODM4MyIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D) | dawn, a new day | what is new |
| ![ᚾ Nauthiz](https://img.shields.io/badge/-NAUTHIZ-b8860b?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNSAxVjEzTTIgNUw4IDkiIGZpbGw9Im5vbmUiIHN0cm9rZT0iI2Q3YmM3OCIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D) | need, what must be | what you need to know first |
| ![ᚦ Thurisaz](https://img.shields.io/badge/-THURISAZ-0891b2?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxVjEzTTMgNEw4IDdMMyAxMCIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjNzdjMmQ0IiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B) | Thor's thorn, thunder | creatures kept out |
| ![ᛜ Ingwaz](https://img.shields.io/badge/-INGWAZ-0891b2?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNSAxTDkgN0w1IDEzTDEgN1oiIGZpbGw9Im5vbmUiIHN0cm9rZT0iIzc3YzJkNCIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D) | the seed, a thing complete | the doors that close themselves |
| ![ᛊ Sowilo](https://img.shields.io/badge/-SOWILO-0891b2?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNyAxTDIgNkw4IDhMMyAxMyIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjNzdjMmQ0IiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B) | the sun, victory | the shield you can see |
| ![ᚨ Ansuz](https://img.shields.io/badge/-ANSUZ-0891b2?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTTMgMUw4IDVNMyA1TDggOSIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjNzdjMmQ0IiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B) | Odin's word, a message | the trespass whisper |
| ![ᛃ Jera](https://img.shields.io/badge/-JERA-3d3d3d?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNNCAyTDEgNUw0IDhNNiA2TDkgOUw2IDEyIiBmaWxsPSJub25lIiBzdHJva2U9IiM5NDk0OTQiIHN0cm9rZS13aWR0aD0iMi40IiBzdHJva2UtbGluZWNhcD0icm91bmQiIHN0cm9rZS1saW5lam9pbj0icm91bmQiLz48L3N2Zz4%3D) | the harvest, the year's reckoning | the ledger of defaults |
| ![ᚠ Fehu](https://img.shields.io/badge/-FEHU-1b1b1b?style=for-the-badge&labelColor=8b1e1e&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTTMgNUw4IDFNMyA5TDggNSIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjZThjMzVhIiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B) | cattle, wealth earned | the toolbox |
| ![ᚷ Gebo](https://img.shields.io/badge/-GEBO-1f4e79?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMSAxTDkgMTNNOSAxTDEgMTMiIGZpbGw9Im5vbmUiIHN0cm9rZT0iIzgzOWRiNSIgc3Ryb2tlLXdpZHRoPSIyLjQiIHN0cm9rZS1saW5lY2FwPSJyb3VuZCIgc3Ryb2tlLWxpbmVqb2luPSJyb3VuZCIvPjwvc3ZnPg%3D%3D) | the gift, give and take | multiplayer |
| ![ᛗ Mannaz](https://img.shields.io/badge/-MANNAZ-2e5e3a?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMSAxM1YxTDkgN005IDEzVjFMMSA3IiBmaWxsPSJub25lIiBzdHJva2U9IiM4Y2E2OTIiIHN0cm9rZS13aWR0aD0iMi40IiBzdHJva2UtbGluZWNhcD0icm91bmQiIHN0cm9rZS1saW5lam9pbj0icm91bmQiLz48L3N2Zz4%3D) | humankind, the folk | other mods |
| ![ᛚ Laguz](https://img.shields.io/badge/-LAGUZ-b8860b?style=for-the-badge&labelColor=1b1b1b&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMyAxM1YxTDggNSIgZmlsbD0ibm9uZSIgc3Ryb2tlPSIjZDdiYzc4IiBzdHJva2Utd2lkdGg9IjIuNCIgc3Ryb2tlLWxpbmVjYXA9InJvdW5kIiBzdHJva2UtbGluZWpvaW49InJvdW5kIi8%2BPC9zdmc%2B) | water, the flow | the settings |
| ![ᛟ Othala](https://img.shields.io/badge/-OTHALA-1b1b1b?style=for-the-badge&labelColor=c9a227&logo=data:image/svg%2Bxml;base64,PHN2ZyB4bWxucz0iaHR0cDovL3d3dy53My5vcmcvMjAwMC9zdmciIHZpZXdCb3g9Ii0xIC0xIDEyIDE2Ij48cGF0aCBkPSJNMiAxM0w4IDZMNSAyTDIgNkw4IDEzIiBmaWxsPSJub25lIiBzdHJva2U9IiMxYjFiMWIiIHN0cm9rZS13aWR0aD0iMi40IiBzdHJva2UtbGluZWNhcD0icm91bmQiIHN0cm9rZS1saW5lam9pbj0icm91bmQiLz48L3N2Zz4%3D) | the homestead, heritage | the credits |

</details>
