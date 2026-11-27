using Dalamud.Interface;
using Dalamud.Interface.Utility.Raii;
using ECommons.UIHelpers.AddonMasterImplementations;

namespace ICE.Api13;

// API 13 counterparts of Dalamud and ECommons members that upstream ICE uses from their
// API 15 builds. The API 13 build links ECommons' tw13 branch. See docs/TW_API13_CHANGES.md.
public static class UiCompat
{
    extension(ImRaii.IEndObject endObject)
    {
        /// <summary>API 15 name for <see cref="ImRaii.IEndObject.Success"/>.</summary>
        public bool Alive => endObject.Success;
    }

    extension(FontAwesomeIcon)
    {
        /// <summary>Added to Dalamud's icon set after API 13.</summary>
        public static FontAwesomeIcon AlarmClock => FontAwesomeIcon.Clock;
    }

    extension(AddonMaster.WKSMission mission)
    {
        /// <summary>ECommons tw13 has no class buttons on WKSMission; only a debug tab reads them.</summary>
        public NoButton[] SelectClass => [];
    }

    extension(AddonMaster.ShopExchangeCurrency.ShopItemInfo item)
    {
        /// <summary>ECommons tw13 keeps the index private (it only feeds Select()); only a debug HUD prints it.</summary>
        public uint Index => 0;
    }
}

public readonly struct NoButton
{
    public void Select() { }
}
