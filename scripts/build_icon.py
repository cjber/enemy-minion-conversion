#!/usr/bin/env python3
"""Build the mod icons from the Obedience Charm sprite on a plain dark background.

The 40x40 canvas holds the 32x32 sprite with a four pixel margin so the 80 px icon is an
exact 2x enlargement and the 400 px store icon is an exact 10x enlargement.
"""
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
SPRITE = ROOT / "EnemyMinions" / "Content" / "Items" / "ObedienceCharm.png"
BACKGROUND = (28, 31, 56, 255)


def canvas() -> Image.Image:
    sprite = Image.open(SPRITE).convert("RGBA")
    icon = Image.new("RGBA", (40, 40), BACKGROUND)
    icon.alpha_composite(sprite, ((40 - sprite.width) // 2, (40 - sprite.height) // 2))
    return icon


def small_icon() -> Image.Image:
    sprite = Image.open(SPRITE).convert("RGBA").resize((28, 28), Image.NEAREST)
    icon = Image.new("RGBA", (30, 30), BACKGROUND)
    icon.alpha_composite(sprite, (1, 1))
    return icon


def main() -> None:
    icon = canvas()
    icon.resize((80, 80), Image.NEAREST).save(ROOT / "EnemyMinions" / "icon.png")
    small_icon().save(ROOT / "EnemyMinions" / "icon_small.png")
    media = ROOT / "media"
    media.mkdir(parents=True, exist_ok=True)
    icon.resize((400, 400), Image.NEAREST).save(media / "icon-400.png")


if __name__ == "__main__":
    main()
