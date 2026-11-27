using ECommons.DalamudServices;
using Lumina.Excel;
using Lumina.Excel.Sheets;

namespace ICE.Api13;

// API 13 (game 7.3) names for the Lumina sheet columns that upstream ICE reads by their
// API 15 (game 7.5) names. See docs/TW_API13_CHANGES.md.
//
// Evidence for each mapping:
//   * byte offsets read by both Lumina.Excel builds (API 13 = 7.3 data, API 15 = 7.5 data),
//     and the 7.3 column table in the Taiwan client's .exh files;
//   * the column use in upstream ICE 0.0.73.39 (9c95ac3, written for 7.3), quoted below.
// EXDSchema keeps an unnamed column's UnknownN name across versions, so a name present in
// both builds denotes the same column.
public static class SheetCompat
{
    extension(WKSMissionReward reward)
    {
        // 7.5 inserts BaseDronebits at 0x0E and ItemCount at 0x16, shifting the later columns.
        /// <summary>u16 0x0A. 9c95ac3: "uint Cosmo = ...Unknown0".</summary>
        public ushort CosmoCredits => reward.Unknown0;

        /// <summary>u16 0x0C. 9c95ac3: "uint Lunar = ...Unknown1".</summary>
        public ushort PlanetCredits => reward.Unknown1;

        /// <summary>Dronebits arrived with the 7.4 cosmodrome; 7.3 has no such column.</summary>
        public ushort BaseDronebits => 0;

        /// <summary>u16 0x04/0x06/0x08, the same offsets as 7.5.</summary>
        public ushort[] ExpModifier => [reward.Unknown16, reward.Unknown17, reward.Unknown18];

        /// <summary>u16 0x0E/0x10/0x12. 9c95ac3: "xp1Amount = ...Unknown2" (2, 3, 4).</summary>
        public ushort[] ResearchReward => [reward.Unknown2, reward.Unknown3, reward.Unknown4];

        /// <summary>u8 0x1A/0x1B/0x1C. 9c95ac3: "xp1Kind = ...Unknown12" (12, 13, 14).</summary>
        public byte[] TypeIndex => [reward.Unknown12, reward.Unknown13, reward.Unknown14];

        /// <summary>u8 0x17/0x18/0x19, between Unknown19 and TypeIndex as in 7.5.</summary>
        public RowRef<WKSCosmoToolClass>[] Tool =>
        [
            new(Svc.Data.Excel, reward.Unknown9),
            new(Svc.Data.Excel, reward.Unknown10),
            new(Svc.Data.Excel, reward.Unknown11),
        ];

        /// <summary>u32 0x00. 9c95ac3: "rewardItemId = ...Unknown15; // Column 15 | Item".</summary>
        public RowRef<Item> Item => new(Svc.Data.Excel, reward.Unknown15);

        /// <summary>u16 0x14. 9c95ac3: "rewardItemAmount = ...Unknown8".</summary>
        public ushort ItemCount => reward.Unknown8;
    }

    extension(WKSMissionToDo toDo)
    {
        /// <summary>u16 0x1E. 9c95ac3: "MarkerSheet.GetRow(wksToDo.Unknown13)".</summary>
        public RowRef<WKSMissionMapMarker> MapMarker => new(Svc.Data.Excel, toDo.Unknown13);

        /// <summary>
        /// u32 0x00. 7.5 renamed its only unnamed u32 besides Unknown1/Unknown2 to TemporaryAction;
        /// ICE reads only its RowId.
        /// </summary>
        public RowIdOnly TemporaryAction => new(toDo.Unknown0);
    }

    extension(WKSMissionMapMarker marker)
    {
        // Same layout as 7.5. 9c95ac3: "_x = marker.Unknown1 - 1024", "_y = ...Unknown2", "radius = ...Unknown3".
        public uint Icon => marker.Unknown0;
        public ushort X => marker.Unknown1;
        public ushort Y => marker.Unknown2;
        public ushort Radius => marker.Unknown3;
    }

    extension(WKSMissionLotterySpecialCond cond)
    {
        // Same layout as 7.5. 9c95ac3: "startTime = timeSheet.Unknown1", "endTime = timeSheet.Unknown2".
        public RowRef<Weather> WeatherRequired => new(Svc.Data.Excel, cond.Unknown0);
        public byte StartTimeHour => cond.Unknown1;
        public byte EndTimeHour => cond.Unknown2;
    }

    extension(WKSTerritoryInfo info)
    {
        /// <summary>u32 0x1C, the same offset as 7.5.</summary>
        public RowRef<TerritoryType> TerritoryType => new(Svc.Data.Excel, info.Unknown0);
    }

    extension(WKSScoreList scoreList)
    {
        /// <summary>7.5 added this u32 for master missions; 7.3 has neither.</summary>
        public uint Unknown5 => 0;
    }

    extension(ItemAction itemAction)
    {
        /// <summary>u16 0x00, renamed from Type.</summary>
        public RowRef<Lumina.Excel.Sheets.Action> Action => new(Svc.Data.Excel, itemAction.Type);
    }
}

/// <summary>Stands in for an untyped RowRef where ICE reads only RowId.</summary>
public readonly record struct RowIdOnly(uint RowId);
