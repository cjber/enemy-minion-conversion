# Enemy Minions

A [tModLoader](https://tmodloader.net) mod for Terraria that turns ordinary enemies into loyal minions. Charm a zombie, skeleton archer, hornet or demon eye and it follows you, keeps its own sprite and fights other enemies.

[![CI](https://github.com/cjber/enemy-minion-conversion/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/enemy-minion-conversion/actions/workflows/ci.yml)
[![Release](https://github.com/cjber/enemy-minion-conversion/actions/workflows/release.yml/badge.svg)](https://github.com/cjber/enemy-minion-conversion/actions/releases)

![A zombie, skeleton archer and demon eye fighting a hostile zombie beside a player in silver armour](docs/screenshots/charmed-patrol.png)

Three charmed enemies fight a zombie in the forest, with the Obedience Charm selected in the hotbar.

![A skeleton archer and hornet minion firing at a hostile zombie](docs/screenshots/ranged-flyers.png)

A skeleton archer and hornet minion keep their distance and fire charm bolts at a hostile zombie.

![The three charm tiers in the inventory with the Master Obedience Charm tooltip open](docs/screenshots/charm-tiers.png)

The three charm tiers in the inventory, with the Master Obedience Charm tooltip showing its bonuses, range and active minion count.

![The Master Obedience Charm turning three enemies into minions at once](docs/screenshots/master-charm.png)

The Master Obedience Charm charms three enemies at once.

![Enemy Minions settings in Mod Configuration](docs/screenshots/config.png)

The Enemy Minions settings in Mod Configuration.

## Install

Requires tModLoader for Terraria 1.4.4.

From a release: download `enemy-minion-conversion.tmod` from [Releases](https://github.com/cjber/enemy-minion-conversion/releases), copy it into your tModLoader `Mods` folder and enable **Enemy Minions** under Workshop > Manage Mods.

From source (needs the .NET 8 SDK):

1. Clone this repository.
2. If tModLoader is not in the default Steam folder, set `TML_DIR` to your tModLoader install.
3. Run `scripts/gate.sh` to build `dist/enemy-minion-conversion.tmod`.
4. Copy `dist/enemy-minion-conversion.tmod` into your tModLoader `Mods` folder and enable it under Workshop > Manage Mods.

## Quickstart

1. Craft an **Obedience Charm** at a Work Bench from 10 Wood of any type, 5 Gel and 3 Cobweb.
2. Stand within 45 tiles of an ordinary enemy, select the charm and left-click. The nearest enemy becomes a minion and gets a small gold marker above its head.
3. Your minion follows you, picks nearby hostile enemies to fight and takes damage from them. Ground enemies walk and jump; flying enemies hover beside you.
4. Right-click with any charm to dismiss every converted minion you own.
5. Change the minion limit, charm range, scaling, attack range or saving in Settings > Mod Configuration > Enemy Minions.

## Charm tiers

The basic Obedience Charm covers the early game. Upgrade it on an Anvil and then a Mythril or Orichalcum Anvil.

- **Greater Obedience Charm:** crafted from an Obedience Charm, 10 Bone, 5 Silk and 3 Fallen Star at an Anvil. It adds 1 minion slot and 20% to minion damage, health and charm range.
- **Master Obedience Charm:** crafted from a Greater Obedience Charm, 12 Hallowed Bar, 8 Crystal Shard and 5 Soul of Light or Soul of Night at a Mythril or Orichalcum Anvil. It adds 3 minion slots and 50% to minion damage, health and charm range, and one use charms up to 3 enemies at once.

The slot and range bonuses are added to your configured values. Each charm shows its effective range, active minion count and bonus in its tooltip.

## What minions do

Converted enemies keep the captured enemy's sprite and animation, and use scaled versions of its damage, health, defense and body size, so a charmed skeleton archer and a charmed zombie behave and look like themselves.

Melee minions such as zombies walk, jump over obstacles and flank the nearest hostile enemy. Flying enemies such as demon eyes and hornets hover and flank from the air. Ranged enemies keep their distance and fire a golden charm bolt when they have a clear line to a target. This covers vanilla arrows and gun users such as skeleton archers and pirate deadeyes, hornets and moss hornets, fire imps and casters such as goblin sorcerers and necromancers, and bone throwers. Other modded enemies still become melee or flying minions from their movement type.

Minions attack normal enemies and, unless turned off in settings, bosses. Their attack range and whether they can be hurt by enemies and enemy projectiles are configurable. Player weapons, items and projectiles cannot hurt your minions.

Bosses, critters, town NPCs, invulnerable enemies and target dummies cannot be charmed. A charmed enemy is removed without dropping loot or giving kill credit.

## Saving and reloading

Your converted minions save with the world when the world saves, including their captured enemy type, behaviour and scaled stats. Load that world again and they return where they were saved. Turn **Keep minions after saving and reloading** off in settings to make them temporary instead.

## Settings

Settings live in Settings > Mod Configuration > Enemy Minions and are server-side in multiplayer:

- Maximum minions: 1 to 9, default 3 (the maximum is raised by the Greater and Master charms).
- Charm range: 10 to 100 tiles, default 45 (the range is raised by the Greater and Master charms).
- Minion damage: 25% to 200% of the captured enemy's damage, default 60%.
- Minion health: 25% to 200% of the captured enemy's health, default 80%.
- Minion attack range: 5 to 120 tiles, default 40.
- Minions attack bosses: on or off, default on.
- Minions take damage: on or off, default on.
- Keep minions after saving and reloading: on or off, default on.

## Compatibility

Requires tModLoader for Terraria 1.4.4. Works in single player and multiplayer. The server owns the settings, charming and dismissal; the server sends refusal messages to the player who used the charm and shows charm and dismiss effects to everyone nearby. Converted minions copy the captured enemy's sprite, so ordinary modded enemies work too. Other mods that add minions, bosses or projectiles are unaffected.

## Development

```bash
dotnet run --project tests   # pure conversion, tiers, behaviours, stats and steering rules
scripts/gate.sh              # format check, tests, mod build and package; fails without tModLoader
scripts/smoke.sh             # headless server load and feature checks; run after the gate
scripts/capture.sh           # rebuild docs/screenshots on Xvfb with the test-only capture helper
python3 scripts/make_sprites.py
python3 scripts/build_icon.py
```

The mod build needs a local tModLoader 1.4.4 install (`TML_DIR` overrides the Steam path). CI downloads the pinned tModLoader release recorded in `scripts/tml-version.txt`, builds the mod, runs the server checks and uploads `dist/enemy-minion-conversion.tmod`.

See [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md), [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md) and [CHANGELOG](CHANGELOG.md). Licensed under [MIT](LICENSE).
