# Changelog

All notable changes to this project are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow [Semantic Versioning](https://semver.org/).

## [Unreleased]

## [1.4.0] - 2026-12-30

### Added

- Machine translations for French, German, Italian, Polish, Brazilian Portuguese, Russian, Simplified Chinese and Spanish.

## [1.3.2] - 2026-12-23

### Fixed

- A minion's name and health now show when you hover anywhere on it, not only at its feet.
- A large enemy refused for lack of room now says how many minion slots it needs and how many are free.
- Leaving a multiplayer server no longer loses your minions: they return when you rejoin.

## [1.3.1] - 2026-12-21

### Fixed

- In multiplayer, only real hits earn ranged minions experience. Their kills still count for the player who converted them.

## [1.3.0] - 2026-12-18

### Added

- Veterancy: minions earn experience from the damage they deal and rise through Veteran, Elite and Champion, each with more damage and health. The rank shows as a shield badge above the minion and in its hover name, and it is saved with the world.
- Rally Standard: plants a banner at the cursor that your minions hold and defend instead of following you. Right-click recalls them.

### Fixed

- Converted minions now stand on the ground instead of sinking into it.
- Converted minions now face the way they walk and attack.

### Changed

- The icon is a single gold pendant.

## [1.2.0] - 2026-12-17

### Added

- A roster of around 240 vanilla enemies, from pre-Hardmode to the Lunar Events. Stronger enemies need a stronger charm, and a charm that is too weak names the one you need.
- Celestial Obedience Charm, crafted from pillar fragments at the Ancient Manipulator: works on Lunar Event enemies, adds 5 minion slots, charms up to 4 enemies at once.
- Five minion roles: brawlers, hoppers, flyers, shooters and guards.
- Shots that match the enemy, with debuffs for poison, fire, frost, cursed flame and ichor.
- Large enemies take 2 minion slots; minion damage and health are capped by the enemy's stage.
- Settings for charm gating, large enemy slots and which charm works on modded enemies.
- Greater and Master Obedience Charms with bonus minion slots, stat and range scaling, upgrade recipes and the Master charm's three-target charm.
- Minions save with the world and restore on reload with their captured enemy type and stats, with a config switch to turn saving off.
- New Greater, Master and Celestial charm sprites, a charm bolt projectile and a plain-background icon.

### Changed

- The Obedience Charm recipe now needs 10 Wood, 5 Gel and 3 Cobweb.
- Worms, event mini-bosses and unlisted enemies can no longer be charmed.

## [1.1.0] - 2026-12-17

### Added

- Config options for minion damage and health percentages, minion attack range, whether minions attack bosses, and whether minions take damage from enemies.
- Converted minions now take damage from enemies and enemy projectiles, so their scaled health and defense matter. Player items still cannot hurt them.
- Obedience Charm recipe accepts any wood type.
- Client feedback when the server refuses a charm request, and charm and dismiss effects are shown to every player in multiplayer.

### Changed

- Charmed minions use the pure target selection rules for nearby enemies, so attack range and boss targeting respect the config.
- Trying to charm a critter, town NPC or friendly target now says that the enemy cannot be charmed instead of saying no enemy is in range.

## [1.0.0] - 2026-12-16

### Added

- Obedience Charm item: charms the nearest ordinary enemy in range into a loyal minion with scaled enemy stats and the captured enemy's appearance.
- Converted minions follow the player, fly or walk to suit the captured enemy, and attack nearby hostile enemies, including bosses.
- Right-click dismisses all of your converted minions.
- Config for the maximum minion count (1 to 9, default 3) and charm range (10 to 100 tiles, default 45).
- Work Bench recipe: 10 Wood and 5 Gel.
