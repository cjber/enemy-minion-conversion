# Changelog

All notable changes to this project are documented here. The format follows
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow [Semantic Versioning](https://semver.org/).

## [Unreleased]

### Added

- Greater and Master Obedience Charms with bonus minion slots, stat and range scaling, upgrade recipes and the Master charm's three-target charm.
- Ranged minion behaviour for skeleton and goblin archers, hornets, imps, casters and bone throwers, with a golden charm bolt projectile; flying minions hover and flank.
- Minions save with the world and restore on reload with their captured enemy type and stats, with a config switch to turn saving off.
- Hand-drawn Greater and Master charm sprites, a charm bolt projectile and a plain-background icon built from the Obedience Charm sprite.

### Changed

- The Obedience Charm recipe now needs 10 Wood, 5 Gel and 3 Cobweb.
- Updated README and store description for the new tiers, ranged and flying minions, saving and settings.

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
