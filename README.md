# Enemy Minions

A [tModLoader](https://tmodloader.net) mod for Terraria that lets ordinary enemies such as zombies and demon eyes fight for you as minions.

[![CI](https://github.com/cjber/enemy-minion-conversion/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/enemy-minion-conversion/actions/workflows/ci.yml)
[![Release](https://github.com/cjber/enemy-minion-conversion/actions/workflows/release.yml/badge.svg)](https://github.com/cjber/enemy-minion-conversion/actions/releases)

![Two charmed zombies with star markers fighting another zombie next to the player](docs/screenshots/minions-fighting.png)

Two charmed zombies fighting an enemy next to the player, with the Obedience Charm selected in the hotbar.

![Obedience Charm tooltip showing range, active minions 2/3 and the dismiss hint](docs/screenshots/obedience-charm-tooltip.png)

The Obedience Charm tooltip shows the current range, active minion count and dismiss hint.

## Features

| | |
| --- | --- |
| Obedience Charm | Use it to charm the nearest ordinary enemy within range. The enemy becomes a loyal minion with scaled versions of its own damage, health, defense and body size, and keeps its own sprite and flight or ground movement. |
| Minion combat | Converted minions follow you, pick nearby hostile enemies and flank them, striking for their inherited damage. They can fight bosses too; bosses, critters, town NPCs, invulnerable enemies and target dummies cannot be charmed. Minions take damage from enemies and enemy projectiles, so their scaled health and defense matter. |
| Dismiss | Right-click with the Obedience Charm to dismiss all of your converted minions. |
| Recipe | Craft the Obedience Charm at a Work Bench from 10 Wood (any wood type) and 5 Gel. |
| Config | Set the maximum minions (1 to 9, default 3), charm range (10 to 100 tiles, default 45), minion damage and health percentages (25 to 200, defaults 60 and 80), minion attack range (5 to 120 tiles, default 40), and whether minions attack bosses or take damage from enemies. Server-side in multiplayer. |
| Multiplayer | The server charms and dismisses minions for every player, sends failure messages back to the player who used the charm, and shows charm and dismiss effects to everyone nearby. |

## Install

Requires tModLoader for Terraria 1.4.4.

- **From source:** clone this repo, install the .NET 8 SDK and a tModLoader 1.4.4 install (`TML_DIR` overrides the Steam path), then run `scripts/gate.sh`. It packages `dist/enemy-minion-conversion.tmod`; copy that file into your tModLoader `Mods` folder and enable **Enemy Minions** in Workshop > Manage Mods.

## Quickstart

1. Craft an **Obedience Charm** at a Work Bench from 10 Wood and 5 Gel.
2. Stand within 45 tiles of an ordinary enemy such as a zombie, select the charm and left-click. The nearest enemy is charmed into a minion marked with a star above its head (a small dust burst and chime play on success).
3. Use the charm again to charm more enemies, up to 3 at once by default. Minions follow you, fight nearby hostile enemies and take damage from enemies that hit them.
4. Right-click the charm to dismiss every converted minion.
5. Change minion limits, range, scaling, attack range or behaviour in Settings > Mod Configuration > Enemy Minions.

## Compatibility

Requires tModLoader for Terraria 1.4.4. Works in single player and multiplayer; the server owns the config, charming and dismissal, and every player sees the charm effects. Minions copy the captured enemy's sprite, so ordinary modded enemies work too. Bosses, critters, town NPCs, invulnerable enemies and target dummies cannot be charmed. A charmed enemy is removed without loot drops or kill credit.

## Development

```bash
dotnet run --project tests   # pure conversion, stats, target selection, flanking and steering rules, no tModLoader needed
scripts/gate.sh              # format check, tests, and the full mod build; fails without tModLoader
scripts/smoke.sh             # headless server load test; run after the gate
```

The mod build needs a local tModLoader 1.4.4 install (`TML_DIR` overrides the Steam path). CI downloads the pinned tModLoader release recorded in `scripts/tml-version.txt`, builds the mod, runs the server smoke test and uploads `dist/enemy-minion-conversion.tmod`.

See [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md), [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md) and [CHANGELOG](CHANGELOG.md). Licensed under [MIT](LICENSE).
