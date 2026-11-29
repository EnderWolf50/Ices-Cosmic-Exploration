# ICE Taiwan API 13 branch

`api13` keeps LeontopodiumNivale14/Ices-Cosmic-Exploration at its last Dalamud API 13 revision for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- This branch is what the registry publishes. `api13-latest` holds the ICE 1.0.0.7 backport, which is not published: its built-in fishing presets use AutoHook's `AH6_` and `AHFOLDER_` formats, which AutoHook's `api13` branch cannot import.
- Built-in fishing presets must stay in a format AutoHook's `api13` branch imports (`AH_`, `AH3_`, `AH4_`, `AHSF1_`). AutoHook throws on any other prefix and ICE's `SafeWrapper.AnyException` hides the exception, so a wrong format shows up only as fishing that never hooks.
