using ICE.Api13;
using System.Runtime.InteropServices;

namespace ICE.Utilities.Cosmic_Helper;

/// <summary>
/// API 13 (game 7.3) layout of the current-mission record; see ICE/Api13/WksCompat.cs.
/// aers/FFXIVClientStructs 9e5899625 (7.4) maps it at 0xC18 with Score +8, Rank +12,
/// CollectedTotal +18, CollectedIndividual +20 and FishingBait +60. The 7.3 record starts at
/// 0xC10 with FishingBait at 0xC4C, the same +60. Upstream's 7.5 layout uses +12/+16/+22/+24.
/// </summary>
[StructLayout(LayoutKind.Explicit, Size = 64)]
public struct MissionStateCorrect
{
    [FieldOffset(0)]
    public ushort MissionUnitRowId;

    [FieldOffset(8)]
    public ushort Score;

    [FieldOffset(12)]
    public MissionRank Rank;

    [FieldOffset(18)]
    public ushort CollectedTotal;

    [FieldOffset(20)]
    public byte CollectedIndividual;

    /// <summary>The 7.3 score is 16-bit; 7.5 widened it to 32-bit.</summary>
    public uint EffectiveScore => Score;
}
