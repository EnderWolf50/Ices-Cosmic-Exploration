using ECommons.DalamudServices;
using ICE.Utilities.Cosmic_Helper;
using Lumina.Excel.Sheets;

namespace ICE.Api13;

/// <summary>
/// Hides cosmic moons the client's game data has not released yet. See docs/TW_API13_CHANGES.md.
/// </summary>
/// <remarks>
/// The Taiwan 7.3 data (game ver 2026.11.05) already carries TerritoryType rows 1310 (Oizys)
/// and 1319 (Auxesia), but as placeholders whose PlaceName is 0; the released moons, Sinus
/// Ardorum (1237) and Phaenna (1291), name PlaceName 5219 and 5301. A moon shows up once a
/// client patch fills in its place name, without rebuilding ICE.
/// </remarks>
public static class ContentGate
{
    public static bool HasDronebitItems(uint creditId, uint boxId)
    {
        try
        {
            var items = Svc.Data.GetExcelSheet<Item>();
            return items.TryGetRow(creditId, out var credit) && credit.Name.ByteLength > 0
                && items.TryGetRow(boxId, out var box) && box.Name.ByteLength > 0;
        }
        catch (Exception ex)
        {
            Svc.Log.Error(ex, "[ICE API13] Could not read Item; hiding Dronebit controls.");
            return false;
        }
    }

    public static CosmicMoonDefinition[] ReleasedMoons(CosmicMoonDefinition[] moons)
    {
        try
        {
            var territories = Svc.Data.GetExcelSheet<TerritoryType>();
            var released = moons
                .Where(m => territories.TryGetRow(m.TerritoryId, out var row) && row.PlaceName.RowId != 0)
                .ToArray();

            var hidden = moons.Except(released).Select(m => $"{m.DisplayName} ({m.TerritoryId})").ToArray();
            if (hidden.Length > 0)
                Svc.Log.Information($"[ICE API13] Hiding moons this client has not released: {string.Join(", ", hidden)}");

            return released;
        }
        catch (Exception ex)
        {
            Svc.Log.Error(ex, "[ICE API13] Could not read TerritoryType; showing every moon.");
            return moons;
        }
    }
}
