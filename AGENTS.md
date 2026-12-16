# Enemy Minions

tModLoader (Terraria 1.4.4) mod that turns ordinary enemies into loyal minions with the Obedience Charm. Mod sources live in `EnemyMinions/`; pure conversion, stats, target selection, flanking and steering rules in `EnemyMinions/Common/ConversionRules.cs` have no Terraria types so `tests/` can run without tModLoader.

## Commands

- Setup: .NET 8 SDK and tModLoader 1.4.4 (`TML_DIR` overrides the Steam path).
- Gate: `scripts/gate.sh` (whitespace format check, `dotnet run --project tests`, mod build into `.tml-save/`, package to `dist/enemy-minion-conversion.tmod`). Fails when tModLoader is missing.
- Tests only: `dotnet run --project tests`.
- Load smoke: `scripts/smoke.sh` after the gate (headless server on a small world running the `ENEMY_MINIONS_TEST=1` checks in `EnemyMinionsTestSystem`).
- Release: push a signed `vX.Y.Z` tag on `main` matching `EnemyMinions/build.txt`; `release.yml` builds with the pinned tModLoader and attaches `dist/enemy-minion-conversion.tmod` and the CHANGELOG notes to the GitHub release. Publish to the Steam Workshop from tModLoader's Mod Sources menu.

## Conventions

- No em or en dashes in written files.
- Keep Terraria-free rules in `EnemyMinions/Common/ConversionRules.cs` and test them in `tests/Program.cs`.
- User-facing text lives in `EnemyMinions/Localization/en-US_Mods.EnemyMinions.hjson` with keys from `Items:` down at the root (do not nest `Mods.EnemyMinions`).
- The mod build writes to the repo-local `.tml-save/`, never to your own tModLoader data.
- Failure messages are mapped to localisation keys by `ConversionRules.FailureMessageKey`.

## Standards

- `repo-standards`
- `game-mod`
- `terraria-mod`

## Waivers

None.
