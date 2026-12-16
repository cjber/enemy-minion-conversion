# Enemy Minions

Let ordinary enemies fight for you. The Obedience Charm turns the nearest enemy in range, such as a zombie or demon eye, into a loyal minion that follows you and attacks other enemies.

![Two charmed zombies fighting another zombie next to the player](https://raw.githubusercontent.com/cjber/enemy-minion-conversion/main/docs/screenshots/minions-fighting.png)

Two charmed zombies fighting an enemy next to the player, with the Obedience Charm selected in the hotbar.

![Obedience Charm tooltip showing range, active minions 2/3 and the dismiss hint](https://raw.githubusercontent.com/cjber/enemy-minion-conversion/main/docs/screenshots/obedience-charm-tooltip.png)

The Obedience Charm tooltip shows the current range, active minion count and dismiss hint.

## How it works

- **Charm an enemy:** use the Obedience Charm while an ordinary enemy is within 45 tiles (configurable). The nearest valid enemy becomes a minion, with its own look and scaled versions of its damage, health, defense and body size. A success plays a chime and dust burst, and the minion gets a star marker above its head.
- **Fight together:** minions follow you, pick nearby hostile enemies and flank them. Flying enemies such as demon eyes float after you; ground enemies such as zombies walk and jump. Minions can also fight bosses, and their scaled health and defense matter because enemies and enemy projectiles can hurt them.
- **Stay fair:** bosses, critters, town NPCs, invulnerable enemies and target dummies cannot be charmed. A captured enemy is removed without loot drops or kill credit.
- **Dismiss:** right-click with the charm to dismiss all of your converted minions at once.
- **Recipe:** craft the Obedience Charm at a Work Bench from 10 Wood (any wood type) and 5 Gel.

## Config

Settings > Mod Configuration > Enemy Minions (server-side in multiplayer):

| Option | Default | Range |
| --- | --- | --- |
| Maximum minions | 3 | 1 to 9 |
| Charm range (tiles) | 45 | 10 to 100 |
| Minion damage (%) | 60 | 25 to 200 |
| Minion health (%) | 80 | 25 to 200 |
| Minion attack range (tiles) | 40 | 5 to 120 |
| Minions attack bosses | on | on or off |
| Minions take damage | on | on or off |

## Compatibility

Requires tModLoader for Terraria 1.4.4. Works in single player and multiplayer; the server handles charming and dismissal and shows effects to every player. Works with vanilla enemies and ordinary modded enemies, since the minion draws and scales from the captured enemy type. Other mods that add minions, bosses or projectiles are unaffected.

Source, issues and changelog: https://github.com/cjber/enemy-minion-conversion
