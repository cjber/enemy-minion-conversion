# Enemy Minions

Let ordinary Terraria enemies fight for you. The Obedience Charm turns the nearest enemy in range into a loyal minion that follows you, keeps its own look and attacks other enemies.

![A zombie, skeleton archer and demon eye fighting a hostile zombie beside a player](https://raw.githubusercontent.com/cjber/enemy-minion-conversion/main/docs/screenshots/charmed-patrol.png)

Charm zombies, skeleton archers and demon eyes, then watch them fight together.

## How it works

Craft an Obedience Charm at a Work Bench from 10 Wood of any type, 5 Gel and 3 Cobweb, select it and left-click near an ordinary enemy. The enemy becomes a minion with scaled versions of its damage, health, defense and body size. It keeps the enemy's sprite and animation while it follows you, picks nearby hostile enemies and attacks them.

Right-click with any charm to dismiss every converted minion you own.

## Charm tiers

- Greater Obedience Charm: crafted at an Anvil from an Obedience Charm, 10 Bone, 5 Silk and 3 Fallen Star. Adds 1 minion slot and 20% to minion damage, health and charm range.
- Master Obedience Charm: crafted at a Mythril or Orichalcum Anvil from a Greater Obedience Charm, 12 Hallowed Bar, 8 Crystal Shard and 5 Soul of Light or Soul of Night. Adds 3 minion slots and 50% to minion damage, health and charm range, and charms up to 3 enemies at once.

![The Master Obedience Charm and its tooltip in the inventory](https://raw.githubusercontent.com/cjber/enemy-minion-conversion/main/docs/screenshots/charm-tiers.png)

Each tier adds more minion slots, stats and range, and every tooltip shows the current values.

## Minion behaviour

Zombies and other walkers move on the ground and jump obstacles. Flying enemies such as demon eyes and hornets hover in the air. Ranged enemies such as skeleton archers, hornets, fire imps, casters and bone throwers keep their distance and fire golden charm bolts when they have a clear line to a target.

Minions can hurt normal enemies and bosses, and enemies and their projectiles can hurt your minions, so the scaled health and defense matter. Player items cannot hurt your minions.

Bosses, critters, town NPCs, invulnerable enemies and target dummies cannot be charmed. Charming an enemy removes it without loot or kill credit.

## Saving and settings

Your minions save with the world and return where they were saved when you load that save again. Turn this off in settings if you want temporary minions.

Settings > Mod Configuration > Enemy Minions lets you change the maximum minions, charm range, minion damage and health percentages, minion attack range, whether minions attack bosses, whether they take damage from enemies, and whether they are saved with the world.

Works in single player and multiplayer on tModLoader for Terraria 1.4.4. In multiplayer the server owns the settings, charming and dismissal, and every nearby player sees the charm and dismiss effects.
