#!/usr/bin/env python3
"""Draw the charm tier sprites and the Minion Shot bolt from hand-placed pixel maps.

The basic Obedience Charm sprite is the palette and silhouette base; the three tier sprites
recolour it and add hand-placed wings, loop gems and crown horns at the same pixel scale.
"""
from pathlib import Path
from PIL import Image

ROOT = Path(__file__).resolve().parent.parent
ITEMS = ROOT / "EnemyMinions" / "Content" / "Items"
PROJECTILES = ROOT / "EnemyMinions" / "Content" / "Projectiles"

OUTLINE = (22, 16, 40, 255)
GOLD = (244, 190, 70, 255)
LIGHT_GOLD = (255, 232, 138, 255)
DARK_GOLD = (176, 116, 36, 255)
SPARK = (255, 240, 170, 230)
CYAN = (120, 240, 255, 255)
WHITE = (245, 255, 255, 255)
CYAN_DARK = (72, 184, 228, 255)
SPARK_BLUE = (140, 240, 255, 220)
DARK_OUTLINE = (22, 16, 40, 255)

GREATER_PALETTE = {
    OUTLINE: OUTLINE,
    GOLD: GOLD,
    LIGHT_GOLD: LIGHT_GOLD,
    DARK_GOLD: DARK_GOLD,
    SPARK: SPARK,
    (78, 52, 140, 255): (38, 70, 138, 255),
    (132, 104, 204, 255): (92, 144, 222, 255),
    CYAN: (126, 246, 168, 255),
    WHITE: (245, 255, 245, 255),
    CYAN_DARK: (52, 184, 128, 255),
    (48, 30, 92, 255): (22, 40, 88, 255),
    SPARK_BLUE: (168, 224, 255, 220),
}

MASTER_PALETTE = {
    OUTLINE: OUTLINE,
    GOLD: (255, 204, 84, 255),
    LIGHT_GOLD: (255, 246, 190, 255),
    DARK_GOLD: (168, 96, 30, 255),
    SPARK: (255, 246, 190, 230),
    (78, 52, 140, 255): (128, 34, 58, 255),
    (132, 104, 204, 255): (198, 76, 100, 255),
    CYAN: (255, 226, 130, 255),
    WHITE: (255, 252, 220, 255),
    CYAN_DARK: (206, 142, 46, 255),
    (48, 30, 92, 255): (66, 14, 32, 255),
    SPARK_BLUE: (255, 226, 130, 220),
}

CELESTIAL_PALETTE = {
    OUTLINE: OUTLINE,
    GOLD: (196, 232, 255, 255),
    LIGHT_GOLD: (250, 252, 255, 255),
    DARK_GOLD: (104, 140, 196, 255),
    SPARK: (236, 248, 255, 230),
    (78, 52, 140, 255): (30, 22, 74, 255),
    (132, 104, 204, 255): (70, 58, 150, 255),
    CYAN: (110, 250, 220, 255),
    WHITE: (255, 255, 255, 255),
    CYAN_DARK: (40, 170, 170, 255),
    (48, 30, 92, 255): (14, 10, 40, 255),
    SPARK_BLUE: (170, 210, 255, 220),
}

# One pixel each for the four lunar fragments: solar, vortex, nebula and stardust.
FRAGMENT_COLORS = {
    "S": (255, 148, 48, 255),
    "V": (64, 232, 176, 255),
    "N": (250, 92, 200, 255),
    "T": (96, 176, 255, 255),
}


def letter_colors(palette: dict[tuple[int, int, int, int], tuple[int, int, int, int]]):
    return {
        "A": palette[OUTLINE],
        "B": palette[GOLD],
        "C": palette[LIGHT_GOLD],
        "D": palette[DARK_GOLD],
        "E": palette[SPARK],
        "H": palette[CYAN],
        "I": palette[WHITE],
        "J": palette[CYAN_DARK],
        "L": palette[SPARK_BLUE],
    }


def recolour(base: Image.Image, palette: dict) -> Image.Image:
    out = Image.new("RGBA", base.size, (0, 0, 0, 0))
    pixels = out.load()
    for y in range(base.height):
        for x in range(base.width):
            colour = base.getpixel((x, y))
            if colour[3] == 0:
                continue
            pixels[x, y] = palette.get(colour, colour)
    return out


def place(image: Image.Image, colours: dict, pixels: list[tuple[int, int, str]]):
    src = image.load()
    for x, y, key in pixels:
        if 0 <= x < image.width and 0 <= y < image.height:
            src[x, y] = colours[key]


def mirror(pixels: list[tuple[int, int, str]], width: int = 32):
    return pixels + [(width - 1 - x, y, key) for x, y, key in pixels]


GREATER_WING = [
    (3, 12, "A"), (2, 13, "A"), (3, 13, "C"), (4, 13, "B"),
    (1, 14, "A"), (2, 14, "C"), (3, 14, "B"), (4, 14, "B"),
    (1, 15, "A"), (2, 15, "B"), (3, 15, "B"),
    (2, 16, "A"), (3, 16, "D"),
    (3, 17, "A"), (4, 17, "A"),
]

GREATER_GEM = [
    (15, 2, "H"), (16, 2, "I"),
    (15, 3, "H"), (16, 3, "H"),
    (15, 4, "J"), (16, 4, "J"),
]

MASTER_WING = [
    (3, 11, "A"),
    (2, 12, "A"), (3, 12, "C"),
    (1, 13, "A"), (2, 13, "C"), (3, 13, "C"), (4, 13, "B"),
    (0, 14, "A"), (1, 14, "C"), (2, 14, "B"), (3, 14, "B"), (4, 14, "D"),
    (0, 15, "A"), (1, 15, "C"), (2, 15, "B"), (3, 15, "B"), (4, 15, "D"),
    (0, 16, "A"), (1, 16, "B"), (2, 16, "B"), (3, 16, "D"),
    (1, 17, "A"), (2, 17, "B"), (3, 17, "D"),
    (2, 18, "A"), (3, 18, "A"),
]

MASTER_HORNS = [
    (12, 0, "A"), (11, 1, "A"), (12, 1, "C"), (13, 1, "A"),
    (10, 2, "A"), (11, 2, "C"), (12, 2, "C"), (13, 2, "B"),
    (10, 3, "A"), (11, 3, "B"), (12, 3, "B"), (13, 3, "B"),
    (10, 4, "A"), (11, 4, "D"), (12, 4, "D"),
    (11, 5, "A"), (12, 5, "D"),
]

MASTER_GEM = [
    (15, 2, "H"), (16, 2, "I"),
    (15, 3, "H"), (16, 3, "H"),
    (15, 4, "J"), (16, 4, "J"),
]

CELESTIAL_WING = MASTER_WING + [
    (1, 12, "A"), (2, 11, "A"), (1, 11, "E"),
    (0, 17, "A"), (1, 18, "A"), (0, 18, "E"),
]

CELESTIAL_GEM = MASTER_GEM + [
    (14, 3, "S"), (17, 3, "V"), (15, 5, "N"), (16, 5, "T"),
]


def build_tier(base: Image.Image, palette: dict, wing, horns=None, gem=None) -> Image.Image:
    sprite = recolour(base, palette)
    colours = letter_colors(palette) | FRAGMENT_COLORS
    place(sprite, colours, mirror(wing))
    if horns:
        place(sprite, colours, mirror(horns))
    if gem:
        place(sprite, colours, gem)
    return sprite


SHOT_ROWS = [
    "..........",
    "....AA....",
    "...ACCA...",
    "..ACBHCA..",
    ".ACBHHBCA.",
    "..ACBHCA..",
    "...ACCA...",
    "....AA....",
    "..........",
    "..........",
]

SHOT_COLORS = {
    "A": DARK_OUTLINE,
    "B": GOLD,
    "C": LIGHT_GOLD,
    "H": CYAN,
}


def build_shot() -> Image.Image:
    image = Image.new("RGBA", (len(SHOT_ROWS[0]), len(SHOT_ROWS)), (0, 0, 0, 0))
    pixels = image.load()
    for y, row in enumerate(SHOT_ROWS):
        for x, key in enumerate(row):
            if key != ".":
                pixels[x, y] = SHOT_COLORS[key]
    return image


def main() -> None:
    base = Image.open(ITEMS / "ObedienceCharm.png").convert("RGBA")
    greater = build_tier(base, GREATER_PALETTE, GREATER_WING, gem=GREATER_GEM)
    master = build_tier(base, MASTER_PALETTE, MASTER_WING, horns=MASTER_HORNS, gem=MASTER_GEM)
    celestial = build_tier(base, CELESTIAL_PALETTE, CELESTIAL_WING, horns=MASTER_HORNS, gem=CELESTIAL_GEM)
    greater.save(ITEMS / "GreaterObedienceCharm.png")
    master.save(ITEMS / "MasterObedienceCharm.png")
    celestial.save(ITEMS / "CelestialObedienceCharm.png")
    shot = build_shot()
    PROJECTILES.mkdir(parents=True, exist_ok=True)
    shot.save(PROJECTILES / "MinionShot.png")


if __name__ == "__main__":
    main()
