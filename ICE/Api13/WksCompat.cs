using FFXIVClientStructs.FFXIV.Client.Game.WKS;
using ICE.Utilities.Cosmic_Helper;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ICE.Api13;

// API 13 (game 7.3) compatibility for the cosmic exploration manager. See docs/TW_API13_CHANGES.md.
//
// The API 13 FFXIVClientStructs maps WKSManager flat (CurrentMissionUnitRowId 0xC10,
// FishingBait 0xC4C, _scores 0xD68), matching aers/FFXIVClientStructs 3f7b3d71c (2025-09,
// game 7.3). Upstream ICE reads the API 15 (game 7.5) shape through WKSManager.State and
// WKSMissionModule.MissionRank, neither of which exists here.

/// <summary>Values from aers/FFXIVClientStructs WKSManager.MissionRank (9e5899625, f4bde983e).</summary>
public enum MissionRank
{
    None = 0,
    Bronze = 1,
    Silver = 2,
    Gold = 3,
    Failed = 5,
}

/// <summary>
/// The members of the API 15 <c>WKSManager.WKSState</c> that ICE reads, placed at their
/// 7.3 offsets inside <see cref="WKSManager"/>.
/// </summary>
[StructLayout(LayoutKind.Explicit)]
public struct WksState73
{
    [FieldOffset(0x52)] public ushort DevGrade;
    [FieldOffset(0xC10)] public MissionStateCorrect CurrentMission;
    [FieldOffset(0xC4C)] public uint FishingBait;
    [FieldOffset(0xD68)] private int _score0;

    /// <summary>Cosmic class scores, the same 11 entries as <see cref="WKSManager.Scores"/>.</summary>
    [UnscopedRef]
    public Span<int> Scores => MemoryMarshal.CreateSpan(ref _score0, 11);
}

public static class WksCompat
{
    extension(ref WKSManager manager)
    {
        /// <summary>Stands in for the API 15 <c>WKSManager.State</c>.</summary>
        public ref WksState73 State => ref Unsafe.As<WKSManager, WksState73>(ref manager);
    }
}
