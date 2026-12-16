# Enemy Minions

A [tModLoader](https://tmodloader.net) mod for Terraria players who want ordinary enemies, such as zombies and demon eyes, to fight for them as minions.

[![CI](https://github.com/cjber/enemy-minion-conversion/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/enemy-minion-conversion/actions/workflows/ci.yml)

![Two charmed zombies with star markers fighting another zombie next to the player](docs/screenshots/minions-fighting.png)

Two charmed zombies fighting an enemy next to the player, with the Obedience Charm selected in the hotbar.

![Obedience Charm tooltip showing range, active minions 2/3 and the dismiss hint](docs/screenshots/obedience-charm-tooltip.png)

## Features

| | |
| --- | --- |
| Obedience Charm | Use it to charm the nearest ordinary enemy within range. The enemy becomes a loyal minion with scaled versions of its own damage, health, defense and body size, and keeps its own sprite and flight or ground movement. |
| Minion combat | Converted minions follow you, pick nearby hostile enemies and flank them, striking for their inherited damage. They can fight bosses too; bosses and critters cannot be charmed. |
| Dismiss | Right-click with the Obedience Charm to dismiss all of your converted minions. |
| Recipe | Craft the Obedience Charm at a Work Bench from 10 Wood and 5 Gel. |
| Config | Set the maximum minions (1 to 9, default 3) and charm range (10 to 100 tiles, default 45). Server-side in multiplayer. |

## Install

Requires tModLoader for Terraria 1.4.4.

- **From source:** clone this repo, install the .NET 8 SDK, then run `scripts/gate.sh`. It packages `dist/enemy-minion-conversion.tmod`; copy that file into your tModLoader `Mods` folder and enable **Enemy Minions** in Workshop > Manage Mods.

## Quickstart

1. Craft an **Obedience Charm** at a Work Bench from 10 Wood and 5 Gel.
2. Stand within 45 tiles of an ordinary enemy such as a zombie, select the charm and left-click. The nearest enemy is charmed into a minion marked with a star above its head (a small dust burst and chime play on success).
3. Use the charm again to charm more enemies, up to 3 at once by default. Minions follow you and fight any other hostile enemies nearby.
4. Right-click the charm to dismiss every converted minion.
5. Change the maximum minion count or range in Settings > Mod Configuration > Enemy Minions.

## Development

```bash
dotnet run --project tests   # pure conversion, stats, target selection and steering rules, no tModLoader needed
scripts/gate.sh              # format check, tests, and the full mod build when tModLoader is installed
```

The mod build needs a local tModLoader install (`TML_DIR` overrides the Steam path). CI runs the format check and tests, since tModLoader is not available on GitHub runners. The full mod build and an in-game load were verified locally with tModLoader.

See [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md) and [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md). Licensed under [MIT](LICENSE).
