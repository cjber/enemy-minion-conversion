# Changelog

All notable changes to this project are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow [Semantic Versioning](https://semver.org/).

## [Unreleased]

### Added

- A roster of around 240 vanilla enemies, from pre-Hardmode to the Lunar Events. Stronger enemies need a stronger charm, and a charm that is too weak names the one you need.
- Celestial Obedience Charm, crafted from pillar fragments at the Ancient Manipulator, which works on Lunar Event enemies, adds 5 minion slots and charms up to 4 enemies at once.
- Five minion roles: brawlers, hoppers, flyers, shooters and guards. Guards stay beside you, take more hits and knock enemies back.
- Shots that match the enemy: arcing arrows, fast bullets, homing magic, piercing bones, and poison, fire, frost, cursed flame and ichor shots that apply their debuff.
- Large enemies such as mimics and tortoises take 2 minion slots, and minion damage and health are capped by the enemy's stage.
- Settings for charm gating, large enemy slots and which charm works on enemies from other mods.
- Greater and Master Obedience Charms with bonus minion slots, stat and range scaling, upgrade recipes and the Master charm's three-target charm.
- Minions save with the world and restore on reload with their captured enemy type and stats, with a config switch to turn saving off.
- Hand-drawn Greater, Master and Celestial charm sprites, a charm bolt projectile and a plain-background icon built from the Obedience Charm sprite.

### Changed

- The Obedience Charm recipe now needs 10 Wood, 5 Gel and 3 Cobweb.
- Worms and other multi-part enemies, event mini-bosses and vanilla enemies not on the roster can no longer be charmed.
- Updated README and store description for the roster, the four tiers, minion roles, saving and settings.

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
