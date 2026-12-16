# AGENTS.md

tModLoader (Terraria) mod. Mod sources live in `EnemyMinions/`; pure conversion and minion rules
in `EnemyMinions/Common/ConversionRules.cs` have no Terraria types so `tests/` can run without tModLoader.

## Commands

- Setup: .NET 8 SDK; tModLoader installed through Steam for the mod build (`TML_DIR` overrides its path).
- Gate: `scripts/gate.sh` (whitespace format check, `dotnet run --project tests`, mod build and package to `dist/`).
- Tests only: `dotnet run --project tests`.
- Release: none yet; the packaged mod is `dist/enemy-minion-conversion.tmod`.

## Conventions

- Keep Terraria-free rules in `Common/ConversionRules.cs` and test them in `tests/Program.cs`.
- User-facing text lives in `EnemyMinions/Localization/*.hjson`.
- The mod build writes to the repo-local `.tml-save/`, never to your own tModLoader data.

## Standards

- `repo-standards`

## Waivers

- RS-14: no tagged releases yet; the mod ships through the tModLoader Mod Browser.
