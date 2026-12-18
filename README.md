# Enemy Minions

A [tModLoader](https://tmodloader.net) mod for Terraria that turns enemies into loyal minions. Around 240 vanilla enemies can be charmed, from forest zombies to Lunar Event soldiers. Each one follows you, keeps its own sprite and fights in a way that suits it: walkers brawl, slimes hop, bats and eyes fly, archers and casters shoot, and armored enemies guard you.

[![CI](https://github.com/cjber/enemy-minion-conversion/actions/workflows/ci.yml/badge.svg)](https://github.com/cjber/enemy-minion-conversion/actions/workflows/ci.yml)
[![Release](https://github.com/cjber/enemy-minion-conversion/actions/workflows/release.yml/badge.svg)](https://github.com/cjber/enemy-minion-conversion/actions/releases)

![A player in Hallowed armour with a charmed goblin archer and hornet, charming a Lihzahrd beside two Derplings](docs/screenshots/lead-hallow-dusk.png)

Charm an enemy and it fights for you.

![A zombie, a goblin archer and a demon eye minion beside a player, facing a hostile zombie](docs/screenshots/charmed-patrol.png)

A zombie, a goblin archer and a demon eye charmed with an Obedience Charm fight a hostile zombie beside the player.

![A skeleton archer and a hornet minion firing at a hostile zombie](docs/screenshots/ranged-flyers.png)

A charmed skeleton archer and hornet keep their distance and fire charm bolts at a hostile zombie.

![A Blue Armored Bones, a Lihzahrd and a Dungeon Spirit minion standing with the player](docs/screenshots/master-charm.png)

One Master Obedience Charm charms three post-Plantera enemies at once: a Blue Armored Bones, a Lihzahrd and a Dungeon Spirit.

![A Selenian, a Storm Diver and a Brain Suckler minion beside the player, facing a hostile zombie](docs/screenshots/celestial-squad.png)

The Celestial Obedience Charm reaches Lunar Event enemies: a Selenian, a Storm Diver and a Brain Suckler fight a hostile zombie for the player.

![The inventory with the Master Obedience Charm tooltip open](docs/screenshots/charm-tiers.png)

The Master Obedience Charm tooltip shows what it works on, its range, the minion slots in use and its bonuses.

![A hostile mummy with the chat message naming the charm needed](docs/screenshots/too-strong.png)

Using a charm on an enemy it cannot reach says which charm that enemy needs.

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
2. Stand within 45 tiles of a pre-Hardmode enemy, select the charm and left-click. The nearest enemy the charm can reach becomes a minion and gets a small gold marker above its head.
3. Your minion follows you, picks nearby hostile enemies to fight and takes damage from them.
4. Right-click with any charm to dismiss every converted minion you own.
5. Upgrade the charm as you progress to reach stronger enemies (see below).

## Charm tiers

Stronger enemies need stronger charms. Each charm works on its own stage of the game and every stage before it.

| Charm | Crafted from | Station | Works on | Bonus |
| --- | --- | --- | --- | --- |
| Obedience Charm | 10 Wood of any type, 5 Gel, 3 Cobweb | Work Bench | Pre-Hardmode enemies | None |
| Greater Obedience Charm | Obedience Charm, 10 Bone, 5 Silk, 3 Fallen Star | Anvil | Hardmode enemies | +1 slot, +20% stats and range |
| Master Obedience Charm | Greater Obedience Charm, 12 Hallowed Bar, 8 Crystal Shard, 5 Soul of Light or Soul of Night | Mythril or Orichalcum Anvil | Post-Plantera enemies | +3 slots, +50% stats and range, charms 3 enemies at once |
| Celestial Obedience Charm | Master Obedience Charm, 4 each of Solar, Vortex, Nebula and Stardust Fragment | Ancient Manipulator | Lunar Event enemies | +5 slots, +80% stats, +75% range, charms 4 enemies at once |

The Lunatic Cultist drops the Ancient Manipulator, so you can craft the Celestial charm while the pillars are still up. The slot and range bonuses are added to your configured values. Each charm's tooltip shows what it works on, its range, the minion slots in use and its bonus. Using a charm that is too weak for the nearest enemy tells you which charm it needs.

## The roster

Around 240 vanilla enemies are on the roster:

- **Pre-Hardmode (88):** zombies and skeletons of every variant, goblins, slimes, demon eyes, bats, hornets, harpies, fire imps, dark casters, demons and more.
- **Hardmode (78):** mummies, wraiths, pixies, unicorns, armored skeletons, mimics, tortoises, pirates, corruptors, ichor stickers, ice elementals, desert djinns and more.
- **Post-Plantera (55):** the dungeon's armored bones, casters, snipers and commandos, Lihzahrds, Pumpkin and Frost Moon enemies, and Martian Madness soldiers.
- **Lunar Events (17):** the soldiers of the four pillars, such as Selenians, Storm Divers, Predictors and Stargazers.

Bosses, worms and other multi-part enemies, event mini-bosses, critters, town NPCs, invulnerable enemies and target dummies cannot be charmed. Enemies from other mods can be charmed with the Greater charm or better by default; this is a setting.

## What minions do

Converted enemies keep the captured enemy's sprite and animation, and use scaled versions of its damage, health, defense and body size. Damage and health are capped by the enemy's stage, so an early enemy charmed with a strong charm stays an early enemy. Each enemy has one of five roles:

- **Brawlers** such as zombies, skeletons and mummies walk, jump over obstacles and flank the nearest hostile enemy.
- **Hoppers** such as slimes and mimics bounce after their target and land on it.
- **Flyers** such as demon eyes, bats and wraiths hover beside you and swoop at enemies.
- **Shooters** keep their distance and fire when they have a clear line to a target. Their shots match the enemy: arrows arc, bullets fly fast and straight, magic bolts home in, bones pierce, stingers poison, fire sets enemies alight, frost causes Frostburn, cursed flames cause Cursed Inferno and ichor lowers defense.
- **Guards** such as goblin warriors, armored skeletons and Selenians stay at your side, take more hits and knock back enemies that come close to you.

Mimics, tortoises, pirate captains, yetis and other large enemies take 2 minion slots instead of 1.

Minions attack normal enemies and, unless turned off in settings, bosses. Their attack range and whether they can be hurt by enemies and enemy projectiles are configurable. Player weapons, items and projectiles cannot hurt your minions. A charmed enemy is removed without dropping loot or giving kill credit.

## Saving and reloading

Your converted minions save with the world when the world saves, including their captured enemy type, behaviour and scaled stats. Load that world again and they return where they were saved. Turn **Keep minions after saving and reloading** off in settings to make them temporary instead.

## Settings

Settings live in Settings > Mod Configuration > Enemy Minions and are server-side in multiplayer:

- Maximum minions: 1 to 9, default 3 (each upgraded charm adds slots).
- Charm range: 10 to 100 tiles, default 45 (each upgraded charm adds range).
- Minion damage: 25% to 200% of the captured enemy's damage, default 60%.
- Minion health: 25% to 200% of the captured enemy's health, default 80%.
- Minion attack range: 5 to 120 tiles, default 40.
- Minions attack bosses: on or off, default on.
- Minions take damage: on or off, default on.
- Stronger enemies need better charms: on or off, default on. Turn it off to let any charm work on every enemy on the roster.
- Large enemies take more slots: on or off, default on.
- Enemies from other mods: Never, or the weakest charm that works on them (Obedience, Greater, Master or Celestial), default Greater.
- Keep minions after saving and reloading: on or off, default on.

## Compatibility

Requires tModLoader for Terraria 1.4.4. Works in single player and multiplayer. The server owns the settings, charming and dismissal; the server sends refusal messages to the player who used the charm and shows charm and dismiss effects to everyone nearby. Converted minions copy the captured enemy's sprite, so ordinary modded enemies work too; they become brawlers or flyers from their movement type. Other mods that add minions, bosses or projectiles are unaffected.

## Development

```bash
dotnet run --project tests   # pure conversion, tiers, roster gating, roles, shots, stats and steering rules
scripts/gate.sh              # format check, tests, mod build and package; fails without tModLoader
scripts/smoke.sh             # headless server load and feature checks; run after the gate
scripts/capture.sh           # rebuild docs/screenshots on Xvfb with the test-only capture helper
python3 scripts/make_sprites.py
python3 scripts/build_icon.py
```

The mod build needs a local tModLoader 1.4.4 install (`TML_DIR` overrides the Steam path). CI downloads the pinned tModLoader release recorded in `scripts/tml-version.txt`, builds the mod, runs the server checks and uploads `dist/enemy-minion-conversion.tmod`.

See [CONTRIBUTING](https://github.com/cjber/.github/blob/main/CONTRIBUTING.md), [SECURITY](https://github.com/cjber/.github/blob/main/SECURITY.md) and [CHANGELOG](CHANGELOG.md). Licensed under [MIT](LICENSE).
