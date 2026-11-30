# ICE Taiwan API 13 maintenance

## Lineage

- Upstream: <https://github.com/LeontopodiumNivale14/Ices-Cosmic-Exploration> (remote `upstream`, default branch `Main-Branch`). The fork is remote `origin`.
- Base: `cf564300b693874c04af54ff9852e3564224f670` "Last patch", committed 2026-11-20, no tag. It is ICE 1.0.0.7 on `Dalamud.NET.Sdk/15.0.0` (API 15) and the current tip of `upstream/Main-Branch`. Unlike the other plugin forks, this branch backports the latest upstream revision to API 13 instead of stopping at the last API 13 revision.
- Last API 13 revision: `9c95ac350de6ab483c0d0448acbf6cb01f44c38a` "Last thing for 7.4" (2025-12-17), ICE 0.0.73.39, `net9.0-windows7.0`, `DalamudPackager` 13.1.0. The local `api13` branch points at it. Its child `56bee42` "Got it "up", need to fix some internals" (2025-12-17) moves to `net10.0-windows8.0` and `DalamudPackager` 14.0.0. `git log -G'Dalamud.NET.Sdk|DalamudApiLevel' upstream/Main-Branch` finds `bb65c7f` "Update to 7.4 [Pre-Release]" (2025-12-19) as the first commit after it, moving `Dalamud.NET.Sdk/13.0` to `14.0`. The range from the base to `upstream/Main-Branch` is empty, because the base is the tip.
- Compared against: remote `cycleapple` (<https://github.com/cycleapple/Ices-Cosmic-Exploration>), a Traditional Chinese fork with branches `api13-tw` (tip `45c08c0` when compared on 2026-11-20, `d1729f5` on 2026-11-30), `api13-next-evaluation`, and `api14-tw`. `api13-tw` and `api14-tw` fork from upstream `f3b7a69` (2025-12-15). This branch takes no code from it. In particular, the Taiwan-only NPC ID variants that downstream forks added are not needed (see Runtime verification).

## Changes

Committed on `api13-latest`: `7dcdf25` is the port and `ba1232f` the AutoHook preset change.

- `.gitmodules`, `ECommons`, `ffxiv_pictomancy`: add NightmareXIV/ECommons and sourpuh/ffxiv_pictomancy as submodules, so both build from source for .NET 9. The ECommons 3.2.1.15 NuGet package is net10, and its source needs API 15. ECommons is checked out at `b606bd0` on NightmareXIV's `tw13` branch, its API 13 branch for Taiwan, which also carries the 7.3 addon `AtkValues` indices. Pictomancy is at `c5fb722` (1.0.9), the version upstream ICE references for `PctDxParams` and `PctContext`.
- `Directory.Build.props`, `api13/Api13.BeforeSdk.targets` (new): retarget every project, submodules included, to `net9.0-windows7.0` before the SDK infers the framework. They set C# 14, derive `DalamudLibPath` from `DALAMUD_HOME`, and write submodule lock files to `obj/api13.packages.lock.json` so submodule working trees stay clean. For ICE they define `API13` and suppress `Dalamud001`, because API 13 marks `IUnlockState` experimental. Submodule sources stay untouched. OtterGui, Glamourer.Api, and NotificationMasterAPI keep upstream's pins and build from source for net9.
- `ICE/ICE.csproj`: `Dalamud.NET.Sdk/15.0.0` to `13.0.0`, `net10.0-windows8.0` to `net9.0-windows7.0`, and `DalamudPackager` 15.0.0 to 13.1.0. ECommons 3.2.1.15 and Pictomancy 1.0.9 change from NuGet packages to project references on the submodules. `TerraFX.Interop.Windows` 10.0.26100.6 is net10-only, so ICE references the copy Dalamud ships.
- `ICE/packages.lock.json`: regenerated for `net9.0-windows7.0`, without the ECommons, Pictomancy, TerraFX.Interop.Windows, and KamiToolKit packages.
- `api13/Pictomancy/Api13Compat.cs` (new): KamiToolKit 1.1.2 is net10-only, so its two overlay files are dropped and stubbed. ICE never sets `EnableKtkOutput`. It also maps the `ISigScanner` namespace and reads `RenderTargetManager.DepthStencil` as API 13's `Unk70`, which both builds place at 0x70.
- `api13/NotificationMasterAPI/Api13Compat.cs` (new): adds `HasFunction` for the five-argument call gate that API 13 lacks.
- `ICE/Api13/` (new): `WksCompat.cs` puts `WKSManager.State` at its 7.3 offsets and defines `MissionRank`. `SheetCompat.cs` maps Lumina column names. `UiCompat.cs` maps Dalamud and ECommons UI members. `ContentGate.cs` hides the moons the client's game data has not released. `AddonDump.cs` writes an addon's `AtkValues` to a file. `IpcProbe.cs` adds the IPC probe described under Runtime verification. `GlobalUsings.cs` imports `ICE.Api13`.
- `ICE/Utilities/Cosmic_Helper/WKSMissionState.cs`: `MissionStateCorrect` uses the 7.3 record layout, with Score at +8 (16-bit), Rank at +12, CollectedTotal at +18, and CollectedIndividual at +20. `EffectiveScore` is the 16-bit score. Upstream's 7.5 layout uses +12, +16, +22, and +24 with a 32-bit score.
- `ICE/Scheduler/Tasks/Task_AbandonMission.cs`, `Task_CheckScore.cs`, `Task_Gather.cs`, `Task_TurninMission.cs`: alias `MissionRank` to `ICE.Api13.MissionRank`.
- `ICE/ICE.cs`: adds an `OnTerritoryChange(ushort)` overload, because API 13 raises `TerritoryChanged` with a `ushort`.
- `ICE/Scheduler/Handlers/CosmicHandler.cs`: under `API13`, `IsMissionTimedOut` checks whether text node 23 of `WKSMissionInfomation` is visible. API 13 exposes no `MassivePcContentTodo`, and this is upstream's 7.3 check from ICE 0.0.73.39 (`9c95ac3`).
- `ICE/Ui/Debug_Tabs/Debug_CS/CS_TimerInfo.cs`: the debug timer tab shows that `MassivePcContentTodos` is not mapped in the API 13 build.
- `ICE/Scheduler/Tasks/Task_NavmeshMove.cs`, `ICE/Ui/Debug_Tabs/Debug_Hud/Hud_Aethernet.cs`: skip the `WKSAetheryte` aethernet table, because 7.3 game data has no `WKSAetheryte` sheet.
- `ICE/Utilities/Cosmic_Helper/AgentWKSMissionEx.cs`: skips the `GetMasterMissions` signature scan, which has no match in the Taiwan binary. 7.3 has no master missions, so `GetMasterMissions` returns false.
- `ICE/Utilities/Cosmic_Helper/CosmicMissionLists.cs`, `CustomNotes.cs`, `ICE/Ui/OverlayWindow.cs`: skip mission IDs that 7.3 game data lacks. The hand-written lists and notes name 7.4+ missions, for example 1389 to 1592, and saved config can name them too.
- `ICE/Utilities/Cosmic_Helper/RedAlert_Selection.cs`: skips critical spots 101 and up (Oizys and Auxesia), which 7.3 game data lacks.
- `ICE/Utilities/Cosmic_Helper/CosmicMoonRegistry.cs`: `All` keeps only the moons `ContentGate.ReleasedMoons` reports as released.
- `ICE/Ui/MainUi/SelectableSidebar.cs`: calls `IconButtonWithText` without a size, because ECommons `tw13` has no size parameter.
- `ICE/Ui/DebugWindow.cs`: adds an **API13** group with the **IPC Probe** tab.
- `ICE/Utilities/ShopExchangeItem.cs`: uses the 7.3 `ShopExchangeItem` layout, where every list starts two entries before upstream's 7.5 index (item IDs 1064, category icons 210, owned quantity 698, callback indices 1308, required amounts 2773, required items 3139). `ShopItemInfo.Select` fires only when the callback index points back at the same item ID. The item list returns empty when the window holds fewer values than its rows need.
- `ICE/Scheduler/Tasks/Task_BuyCosmoItems.cs`: stops when a booklet does not cost the planet token or the mount does not cost booklets, since either means a misread row.
- `ICE/Ui/Debug_Tabs/Debug_Hud/Hud_ShopExchange.cs`: adds a button that dumps the open `ShopExchangeItem` window's `AtkValues` through `AddonDump`, to re-map the layout after a client patch. The **Token Exchange** tab of `/ice d` shows it.
- `ICE/IPC/AutoHookIPC.cs`, `ICE/Ui/Debug_Tabs/Debug_Ui/Ui_IPCTesting.cs`: under `API13`, `SwapBaitById` is `Func<uint, bool>`. AutoHook's `api13` branch registers it as `(uint) -> bool` (`AutoHook/IPC/AutoHookIPC.cs:123` there), so upstream's `Task<bool>` subscriber never binds and bait swaps do nothing. The `api13` branch carries the same change as `e50ce3f`.
- `ICE/Utilities/GatheringHelper/FishingPresets.cs`, `ICE/Api13/LegacyFishingPresets.cs` (generated), `api13/legacy_fishing_presets.py` (new): under `API13`, `RegisterPresets` registers ICE 0.78.25's Sinus Ardorum and Phaenna presets (`7a1a875`, 2026-06-21, 145 `AH4_` presets for 97 missions) instead of the moon registrars. AutoHook's `api13` branch imports `AH4_` but not the registrars' `AH6_` and `AHFOLDER_`, and it has no `CreateAndSelectAnonymousFolder`. 0.78.25 is the last upstream revision where both moons' presets are all `AH4_`; the next fishing change, `54044df` (2026-06-22), starts moving them to `AH6_`. It covers every fishing mission 1.0.0.7 covers on the two moons. Against ICE 0.0.73.39's table (`9c95ac3`, 94 presets for 79 missions), 65 of those 79 missions are unchanged, 14 carry upstream's later revision, and 18 are new. The script copies the table, rejects any preset that is not `AH4_`, and checks both counts. Three missions enable settings that AutoHook's `api13` source does not name, so AutoHook falls back to its plain behavior there (inferred, not tested in game): 487 and 1004 pick the hook type by bite time (`UseMultipleHookTypesByTimer` and its `Precision`, `Stellar`, and `Powerful` thresholds), and 1005 sets `_onlyUseWithIntuition`.
- `ICE/Scheduler/Tasks/Task_ExecuteMission.cs`: under `API13`, `ImportPresetsSequentially` imports every preset in a mission's list in order, as 0.0.73.39 did, instead of only the first. 21 missions carry 2 to 10 presets that swap to each other by their `anon_` names, and each list ends with the preset the mission starts on, so AutoHook is left on it.
- `ICE/IPC/ArtisanIPC.cs`, `ICE/Api13/IpcProbe.cs`: under `API13`, `UpdatedArtisan` reports whether Artisan registered `Artisan.ChangeFood` instead of comparing Artisan's DLL version with 4.0.4.45. The Taiwan Artisan keeps upstream's 4.0.4.8 DLL version (only its manifest carries the Taiwan patch), so the check hid the food, potion, and manual settings even after that Artisan backported upstream's consumable IPC (`Artisan` `3337d09`). `IpcProbe.IsRegistered` reads the call gate's registered action without invoking it.
- `ICE/Ui/MainUi/ModeSelect_Modes/Cosmic_Agenda.cs`, `Expedition_Log.cs`: relic progress shows the tool's own stage. `Cosmic_ClassInfo` caps `Stage_Next` at the current moon's `MaxRelicStage`, so a tool at that cap (stage 9 while on Sinus Ardorum) has `Stage_Next == Stage_Current`. Upstream reads that as the last stage and shows a flat 17 (agenda) or `HighestMaxRelicStage` (Expedition Log) plus the full research bars. The agenda's max-relic and selected-level rows now show `Stage_Current`, and **Tool Max Exp** counts the stage plus full bars against the moon's cap plus the bar count. The scheduler already compared `Stage_Current`, so only the display was wrong. Upstream `cf56430` has the same code.
- `ICE/Scheduler/Tasks/Task_Repair.cs`, `ICE/Utilities/PlayerHelper.cs`: self repair sends at most three repair requests per Repair window, then logs a warning and moves on. Upstream's `SelfRepair` and `SelfRepair_All` re-fire the request every 300 ms until no equipped item (or, with **Repair All Gear**, no item in the armory chest either) is at or below the repair percent. Gear that self repair cannot fix, such as gear above the matching crafter's level, keeps that check true, so the task never ends and the Repair window stays open. `CloseRepair` also finishes when no Repair window is loaded, and both durability checks skip empty slots (`ItemId` 0). Under `API13`, `SelfRepair` clicks **Repair All** through `AddonMaster.Repair`, as Artisan's self repair does, and `Char_Info.RepairAllGear` is always false (`ICE/Utilities/Character_Override.cs`), with a note under the setting in `Character_Settings.cs`. 7.3's Repair window repairs only the category its dropdown shows, Equipped by default; upstream's `SelfRepair_All` callback `1` repaired nothing in game on 2026-11-30 (three requests, gear still at or below 20%, `dalamud.log`). Gear in the armory chest is repaired once its job is equipped. The vendor repair reads the per-character `Char_Info.RepairAllGear` instead of the global `C.RepairAllGear`. Upstream `cf56430` has the same code.
- `api13/build_deploy.py` (new): builds, checks the package, compares it with the deployed copy (`--dry-run`), and deploys it (`--deploy`).
- Traditional Chinese (Taiwan) interface, P0 and part of P1: `ICE/Loc.cs` (new, from the home repo's `scripts/zh_tw/template/Loc.cs`) loads the embedded catalog `ICE/Localization/zh-TW.json` (new, written by `lint.py --write-catalog`, embedded in `ICE/ICE.csproj`) and shows Chinese only while Dalamud's language is `tw`. `ICE/ICE.cs` calls `Loc.Init` after `ECommonsMain.Init` and `Loc.Dispose` before `ECommonsMain.Dispose`. Wrapped: command help (`EzCmd.Add` and `/ice help`), the stop notifications, chat warnings and toast (`Task_CheckState.cs`, `Task_CheckMissions.cs`, `Task_ExecuteMission.cs`, `Task_Repair.cs`, `IPC/NotificationMaster.cs`), window titles and notify popups, the sidebar (`SelectableSidebar.cs`), the mode help in `MainWindow.cs`, and the settings pages `Settings_Misc/*`, `StopWhen.cs` and `TravelSettings.cs`. The settings registry keeps English `Label`, `Keywords` and `Category` values, since search and category grouping key on them; `SettingsUi.Toggle` and `DrawCategoryHeader` translate the label, tooltip and category where they draw. Mode and feature names (Standard, Relic Grind, Leveling Grind, Gold Completion Grind, Agenda Mode, Cosmic Agenda, Expedition Log, Crazy Taxi) stay English. Hardcoded: the manifest `Punchline` and `Description` in `ICE/ICE.json`. `docs/zh-TW-inventory.tsv` (new) lists every string; the other P1 rows (mission table, agenda, expedition log, overlay, mission details, shops, gather and character settings) are `translate` without `zh` yet.
- `AGENTS.md`, `docs/TW_API13_CHANGES.md`: this record.

Evidence for the 7.3 values:

- Game data: Taiwan client game version 2026.11.05. `TerritoryType` 1310 (Oizys) and 1319 (Auxesia) exist with `PlaceName` 0. 1237 and 1291 name 5219 and 5301. `WKSMissionUnit` has rows 0 to 1072, and upstream's Auxesia block starts at 1370. `WKSAetheryte` is absent.
- `WKSManager`: the API 13 FFXIVClientStructs layout (`CurrentMissionUnitRowId` 0xC10, `FishingBait` 0xC4C, `_scores` 0xD68) equals aers/FFXIVClientStructs `3f7b3d71c` (2025-09). The 7.4 revision `9e5899625` maps the mission record at 0xC18 with Score +8, Rank +12, CollectedTotal +18, CollectedIndividual +20, and FishingBait +60. 7.3 has the same +60, so the record is taken as the 7.4 one at 0xC10.
- Lumina columns: byte offsets read from both Lumina.Excel builds, the `.exh` column tables of the Taiwan data, and upstream's own 7.3 code in ICE 0.0.73.39 (`9c95ac3`). `ICE/Api13/SheetCompat.cs` quotes them per field.
- Signatures in `AgentWKSMissionEx`, scanned in the Taiwan `ffxiv_dx11.exe`: `GetCriticalMissions` 1 hit, `JobIndexToClassJobId` 1 hit, `GetMasterMissions` 0 hits, and the `WKSAetheryte` static address 1 hit. Only the aethernet path that API 13 disables reads that address.
- `ShopExchangeItem`: a Taiwan client dump of the Phaenna booklet exchange, with two rows (mount 47336 for 60 booklets, booklet 47343 for 100 tokens 47594). The row count stays at index 3. Owned quantity 698 follows the same two-entry shift, but the dump showed only zeros there.

## Build and package

Build command, run from the repository root:

```bash
dotnet restore ICE/ICE.csproj --locked-mode "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
dotnet build ICE/ICE.csproj -c Release --no-restore "-p:DalamudLibPath=$DALAMUD_HOME/" --nologo
```

Last verified build: 2026-11-27, commit `7dcdf25fe`:

- `DalamudApiLevel`: 13.
- `AssemblyVersion`: 1.0.0.7.
- Package: `ICE/bin/Release/ICE/latest.zip`.
- `latest.zip` SHA-256: `5d1e02d51bee6cd1a49e77f7a98b801123c977ebd2e1451f31f7e8ab6ee9edca`.

`python api13/build_deploy.py` builds the same project and checks the package. `--dry-run` also compares it with the deployed copy, and `--deploy` copies it. The deploy destination is `deployRoot` in the home repo's `.local/dalamud.json`, one folder above this repo. `ICE.dll` always shows as differing after a rebuild, because `ICE.csproj` writes the build time into `InformationalVersion`.

`DALAMUD_HOME` points at the API 13 Dalamud (`Dalamud.dll` 13.0.0.16 was used). The .NET 10 SDK compiles the C# 14 sources, and every project still targets .NET 9.

## Runtime verification

Confirmed in game on the Taiwan client:

- 2026-11-27: ICE finds the cosmic hub NPCs by upstream's IDs for the relic turn-in.
- 2026-11-27: the IPC probe baseline was 60 Ok, 1 Mismatch, and 25 NotRegistered. cycleapple's Artisan 4.0.4.26 was installed then, not ours, and the other providers' builds were not recorded, so rerun the probe with this registry's builds before comparing against it.
- ICE loads and runs missions. Before `ba1232f`, three groups of IPC calls to Artisan and AutoHook failed silently (date and installed builds not recorded). The bait swap and the preset format are fixed under Changes, and Artisan's `api13` registers `ChangeSolver` since its `58bd261`. The home repo's `docs/ice-ipc-compat-api13.md` tracks the in-game checks.

The IPC probe is at `/ice d`, **API13**, **IPC Probe** (`ICE/Api13/IpcProbe.cs`). It lists every `[EzIPC]` subscriber of the Artisan, AutoHook, vnavmesh, Lifestream, visland, PandorasBox, and NotificationMaster wrappers, and compares its delegate type with the delegate the provider registered on that call gate. It reads only Dalamud's call gate channel and invokes nothing. It also writes the results to `api13-ipc-probe-<time>.txt` in ICE's config directory.

Pending, each needing an in-game check:

1. Score, rank, and collected counts from the 7.3 mission record. Turn-in decisions depend on them.
2. The `GetCriticalMissions` and `JobIndexToClassJobId` functions behind the unique signature hits.
3. `CosmicHandler` reads the WKSMission tab from `AtkValues[27]`.
4. The mission timeout from `WKSMissionInfomation` text node 23, upstream's 7.3 check.
5. Dependent plugins (vnavmesh, Lifestream, Artisan, AutoHook) at their API 13 versions.
6. The Traditional Chinese interface: with Dalamud's language `tw`, the sidebar, settings pages, mode help, `/ice help` and the stop notifications show Chinese; after switching Dalamud to English they show English again (window titles set once at load follow after a reload).

## Rebase policy

Not recorded. Every API 13 change sits in the `#if API13` guards, `ICE/Api13/`, `api13/`, and the files listed under Changes.
