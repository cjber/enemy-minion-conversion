# Enemy Minions

Enemy Minions turns ordinary Terraria enemies into loyal minions with three Obedience Charm tiers. Ground minions walk, jump and flank, flyers hover and flank, ranged enemies fire charm bolts, and live minions save with the world and restore on reload. Mod sources live in `EnemyMinions/`; pure conversion, tier, behaviour, stats, steering and save record rules in `EnemyMinions/Common/ConversionRules.cs` have no Terraria types so `tests/` can run without tModLoader.

## Commands

- Setup: .NET 8 SDK and tModLoader 1.4.4 (`TML_DIR` overrides the Steam path).
- Gate: `scripts/gate.sh` (whitespace format check, `dotnet run --project tests`, mod build into `.tml-save/`, package to `dist/enemy-minion-conversion.tmod`). Fails when tModLoader is missing.
- Tests only: `dotnet run --project tests`.
- Load smoke: `scripts/smoke.sh` after the gate (headless server on a small world running the `ENEMY_MINIONS_TEST=1` checks in `EnemyMinionsTestSystem`).
- Captures: `scripts/capture.sh` after the gate (tModLoader client on Xvfb with the test-only `tests/capture/EnemyMinionsCapture` helper, writes `docs/screenshots/`).
- Sprites and icon: `python3 scripts/make_sprites.py` and `python3 scripts/build_icon.py`.
- Release: push a signed `vX.Y.Z` tag on `main` matching `EnemyMinions/build.txt`; `release.yml` builds with the pinned tModLoader and attaches `dist/enemy-minion-conversion.tmod` and the CHANGELOG notes to the GitHub release. Publish to the Steam Workshop from tModLoader's Mod Sources menu.

## Conventions

- No em or en dashes in written files.
- Keep Terraria-free rules in `EnemyMinions/Common/ConversionRules.cs` and test them in `tests/Program.cs`.
- User-facing text lives in `EnemyMinions/Localization/en-US_Mods.EnemyMinions.hjson` with keys from `Items:` down at the root (do not nest `Mods.EnemyMinions`).
- The mod build writes to the repo-local `.tml-save/`, never to your own tModLoader data.
- Failure messages are mapped to localisation keys by `ConversionRules.FailureMessageKey`.
- The capture helper is a test-only mod under `tests/capture/` and is never packaged in `dist/`.

## Standards

- `repo-standards`
- `game-mod`
- `terraria-mod`

## Waivers

None.
