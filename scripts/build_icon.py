#!/usr/bin/env python3
"""Build the mod icons from the Obedience Charm pendant on a plain dark background.

The 40x40 canvas is enlarged exactly 2x for the 80 px icon and 10x for the 400 px store icon.
The 30 px icon holds the sprite at its own size; only its dark outline can touch the edge.
"""
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
SPRITE = ROOT / "EnemyMinions" / "Content" / "Items" / "ObedienceCharm.png"
BACKGROUND = (28, 31, 56, 255)


def pendant() -> Image.Image:
    """The charm sprite without the loose sparkle pixels drawn around it in the item art."""
    sprite = Image.open(SPRITE).convert("RGBA")
    pixels = sprite.load()
    todo = {(x, y) for x in range(sprite.width) for y in range(sprite.height) if pixels[x, y][3] > 0}
    body: set[tuple[int, int]] = set()
    while todo:
        stack = [todo.pop()]
        part = set(stack)
        while stack:
            x, y = stack.pop()
            for dx in (-1, 0, 1):
                for dy in (-1, 0, 1):
                    near = (x + dx, y + dy)
                    if near in todo:
                        todo.remove(near)
                        part.add(near)
                        stack.append(near)
        if len(part) > len(body):
            body = part
    for x in range(sprite.width):
        for y in range(sprite.height):
            if (x, y) not in body:
                pixels[x, y] = (0, 0, 0, 0)
    return sprite


def canvas() -> Image.Image:
    sprite = pendant()
    sprite = sprite.crop(sprite.getbbox())
    icon = Image.new("RGBA", (40, 40), BACKGROUND)
    icon.alpha_composite(sprite, ((40 - sprite.width) // 2, (40 - sprite.height) // 2))
    return icon


def small_icon() -> Image.Image:
    sprite = pendant()
    sprite = sprite.crop(sprite.getbbox())
    icon = Image.new("RGBA", (30, 30), BACKGROUND)
    icon.alpha_composite(sprite, ((30 - sprite.width) // 2, (30 - sprite.height) // 2))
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
