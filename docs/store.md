# Enemy Minions

Let Terraria's enemies fight for you. Around 240 vanilla enemies, from forest zombies to Lunar Event soldiers, can be charmed into loyal minions that follow you, keep their own look and fight in a way that suits them.

![A player in Hallowed armour with a charmed goblin archer and hornet, charming a Lihzahrd beside two Derplings](https://raw.githubusercontent.com/cjber/enemy-minion-conversion/main/docs/screenshots/lead-hallow-dusk.png)

Charm an enemy and it fights for you.

![A zombie, a goblin archer and a demon eye minion beside a player, facing a hostile zombie](https://raw.githubusercontent.com/cjber/enemy-minion-conversion/main/docs/screenshots/charmed-patrol.png)

A zombie, a goblin archer and a demon eye charmed with an Obedience Charm fight a hostile zombie beside the player.

![A skeleton archer and a hornet minion firing at a hostile zombie](https://raw.githubusercontent.com/cjber/enemy-minion-conversion/main/docs/screenshots/ranged-flyers.png)

A charmed skeleton archer and hornet keep their distance and fire charm bolts at a hostile zombie.

## How it works

Craft an Obedience Charm at a Work Bench from 10 Wood of any type, 5 Gel and 3 Cobweb, select it and left-click near a pre-Hardmode enemy. The enemy becomes a minion with scaled versions of its damage, health, defense and body size. It keeps the enemy's sprite and animation while it follows you, picks nearby hostile enemies and attacks them.

Right-click with any charm to dismiss every converted minion you own. A charm that is too weak for the nearest enemy names the charm it needs.

![A hostile mummy with the chat message naming the charm needed](https://raw.githubusercontent.com/cjber/enemy-minion-conversion/main/docs/screenshots/too-strong.png)

Using a charm on an enemy it cannot reach says which charm that enemy needs.

## Charm tiers

Stronger enemies need stronger charms. Each charm works on its own stage of the game and every stage before it, and tells you which charm an enemy needs when it is too weak.

- Obedience Charm: pre-Hardmode enemies.
- Greater Obedience Charm: crafted at an Anvil from an Obedience Charm, 10 Bone, 5 Silk and 3 Fallen Star. Works on Hardmode enemies. Adds 1 minion slot and 20% to minion damage, health and charm range.
- Master Obedience Charm: crafted at a Mythril or Orichalcum Anvil from a Greater Obedience Charm, 12 Hallowed Bar, 8 Crystal Shard and 5 Soul of Light or Soul of Night. Works on post-Plantera enemies. Adds 3 minion slots and 50% to minion damage, health and charm range, and charms up to 3 enemies at once.
- Celestial Obedience Charm: crafted at an Ancient Manipulator from a Master Obedience Charm and 4 each of Solar, Vortex, Nebula and Stardust Fragment, so you can make it while the pillars are up. Works on Lunar Event enemies. Adds 5 minion slots, 80% to minion damage and health and 75% to charm range, and charms up to 4 enemies at once.

![The inventory with the Master Obedience Charm tooltip open](https://raw.githubusercontent.com/cjber/enemy-minion-conversion/main/docs/screenshots/charm-tiers.png)

The Master Obedience Charm tooltip shows what it works on, its range, the minion slots in use and its bonuses.

![A Blue Armored Bones, a Lihzahrd and a Dungeon Spirit minion standing with the player](https://raw.githubusercontent.com/cjber/enemy-minion-conversion/main/docs/screenshots/master-charm.png)

One Master Obedience Charm charms three post-Plantera enemies at once: a Blue Armored Bones, a Lihzahrd and a Dungeon Spirit.

![A Selenian, a Storm Diver and a Brain Suckler minion beside the player, facing a hostile zombie](https://raw.githubusercontent.com/cjber/enemy-minion-conversion/main/docs/screenshots/celestial-squad.png)

The Celestial Obedience Charm reaches Lunar Event enemies: a Selenian, a Storm Diver and a Brain Suckler fight a hostile zombie for the player.

## Minion behaviour

Every enemy on the roster has a role:

- Brawlers such as zombies and mummies walk, jump obstacles and flank their target.
- Hoppers such as slimes and mimics bounce after their target.
- Flyers such as demon eyes, bats and wraiths hover beside you and swoop at enemies.
- Shooters such as archers, pirates, casters and corruptors keep their distance and fire shots that match the enemy: arcing arrows, fast bullets, homing magic, piercing bones, poison stingers, fire, frost, cursed flames and ichor.
- Guards such as goblin warriors, armored skeletons and Selenians stay at your side, take more hits and knock back enemies that come close.

Damage and health scale from the captured enemy and are capped by its stage. Large enemies such as mimics and tortoises take 2 minion slots. Enemies and their projectiles can hurt your minions, so their health and defense matter. Player items cannot hurt your minions.

Bosses, worms and other multi-part enemies, event mini-bosses, critters, town NPCs and target dummies cannot be charmed. Charming an enemy removes it without loot or kill credit.

## Saving and settings

Your minions save with the world and return where they were saved when you load that save again. Turn this off in settings if you want temporary minions.

Settings > Mod Configuration > Enemy Minions lets you change the maximum minions, charm range, minion damage and health percentages, minion attack range, whether minions attack bosses, whether they take damage from enemies, whether they are saved with the world, whether stronger enemies need better charms, whether large enemies take more slots, and which charm works on enemies from other mods.

Works in single player and multiplayer on tModLoader for Terraria 1.4.4. In multiplayer the server owns the settings, charming and dismissal, and every nearby player sees the charm and dismiss effects.
