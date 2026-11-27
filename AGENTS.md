# ICE Taiwan API 13 branch

`api13-latest` keeps LeontopodiumNivale14/Ices-Cosmic-Exploration at its latest revision, backported to Dalamud API 13 for the Taiwan client (game 7.3), plus the changes in `docs/TW_API13_CHANGES.md`. Read that record before changing this branch.

## Invariants

- Carry only what Dalamud API 13 and game 7.3 require. Take no code from downstream forks such as `cycleapple`.
- Guard every 7.3 behavior change in ICE sources with `#if API13`. `grep -rn "if API13" ICE` lists them.
- Leave submodule sources untouched. Their API 13 fixes live in `api13/`, and `api13/Api13.BeforeSdk.targets` retargets them.
- Record the evidence for every 7.3 offset, sheet column, signature, and `AtkValues` index in `docs/TW_API13_CHANGES.md`.
- Open IPC work is in the home repo's `docs/ice-ipc-compat-api13.md`.
