# ICE Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/LeontopodiumNivale14/Ices-Cosmic-Exploration> (remote `upstream`, default branch `Main-Branch`).
- Base: `9c95ac350de6ab483c0d0448acbf6cb01f44c38a` "Last thing for 7.4", committed 2025-12-17, no tag. It is ICE 0.0.73.39 on `Dalamud.NET.Sdk/13.0`, `net9.0-windows7.0`, and `DalamudPackager` 13.1.0.
- Evidence that the base is the last API 13 revision: its child `56bee42` "Got it "up", need to fix some internals" (2025-12-17) moves `ICE/ICE.csproj` to `net10.0-windows8.0` and `DalamudPackager` 14.0.0, and `bb65c7f` "Update to 7.4 [Pre-Release]" moves `Dalamud.NET.Sdk/13.0` to `14.0` (`git log -G'Dalamud.NET.Sdk|DalamudApiLevel|DalamudPackager|TargetFramework' 9c95ac3..upstream/Main-Branch -- '*.csproj'`).
- Other branch: `api13-latest` backports upstream's ICE 1.0.0.7 to API 13 and has its own record. The registry published it as 1.0.0.701 until 2026-11-30. Its built-in fishing presets are 136 `AH6_`, 19 `AHFOLDER_` and 2 `AH4_` strings, and AutoHook's `api13` branch imports only the last kind, so its fishing missions selected no AutoHook preset. This base's 94 built-in presets are all `AH4_`.
- Compared against: remote `cycleapple` (<https://github.com/cycleapple/Ices-Cosmic-Exploration>), a Traditional Chinese fork. This branch takes no code from it.

## Changes

- `ICE/IPC/AutoHookIPC.cs`: `SwapBaitById` subscribes as `Func<uint, bool>`. AutoHook's `api13` branch registers `bool SwapBaitById(uint)` (`AutoHook/IPC/AutoHookIPC.cs` there), so upstream's `Func<uint, Task<bool>>` never bound and bait swaps did nothing.
- `ICE/Ui/DebugWindowTabs/Ui_IPCTesting.cs`: the debug bait-swap buttons call the synchronous `SwapBaitById`.
- `AGENTS.md`, `docs/TW_API13_CHANGES.md`: this record.

## Build and package

From the home repo: `python scripts/build_plugins.py Ices-Cosmic-Exploration`, which builds `ICE/ICE.csproj` in Release against `DALAMUD_HOME`. Submodules: `ECommons` at `c01b038`, `ffxiv_pictomancy` at `788bc33`, both upstream's pins.

Last verified 2026-11-30: `DalamudApiLevel` 13, DLL `AssemblyVersion` 0.0.73.39, published `AssemblyVersion` 0.0.73.3901 (twPatch 1). The release notes carry the package's SHA-256.

The published version is lower than the 1.0.0.701 the registry listed before, so Dalamud offers no update to an install of 1.0.0.701. Uninstall ICE, restart the game, then install 0.0.73.3901.

## Runtime verification

None confirmed in game yet.

Pending, each needing an in-game check:

1. A Sinus Ardorum fishing mission, such as [473] Rare Aquatic Specimens, imports its `anon_` preset into AutoHook, enables AutoHook, and hooks fish.
2. A mission that needs a bait swap swaps through `SwapBaitById`.
3. ICE 0.0.73.39 reads the 0.0.73 `Mission Config.yaml` that the 1.0 build left in place.

## Rebase policy

Stay on `9c95ac3`: every later upstream revision is API 14 or newer. Take a later fix by cherry-picking it onto this branch only when it uses no API 14 member and its presets stay in an importable format, and record it under Changes.
