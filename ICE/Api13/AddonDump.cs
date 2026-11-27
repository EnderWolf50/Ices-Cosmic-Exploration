using ECommons.DalamudServices;
using FFXIVClientStructs.FFXIV.Component.GUI;
using System.IO;
using System.Text;

namespace ICE.Api13;

/// <summary>
/// Writes an addon's AtkValues to a file so its 7.3 layout can be mapped. See docs/TW_API13_CHANGES.md.
/// Reads only up to the addon's own AtkValuesCount.
/// </summary>
public static unsafe class AddonDump
{
    public static string? DumpAtkValues(string addonName)
    {
        if (!GenericHelpers.TryGetAddonByName<AtkUnitBase>(addonName, out var addon) || addon == null || addon->AtkValues == null)
        {
            Svc.Log.Warning($"[ICE API13] {addonName} is not open; nothing dumped.");
            return null;
        }

        var count = addon->AtkValuesCount;
        var text = new StringBuilder();
        text.AppendLine($"# {addonName} AtkValuesCount={count} game={Svc.ClientState.ClientLanguage} time={DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        text.AppendLine("# index\ttype\tvalue (zero, null and empty values are omitted)");

        for (var i = 0; i < count; i++)
        {
            var value = addon->AtkValues[i];
            var shown = value.Type switch
            {
                FFXIVClientStructs.FFXIV.Component.GUI.ValueType.Int => value.Int == 0 ? null : value.Int.ToString(),
                FFXIVClientStructs.FFXIV.Component.GUI.ValueType.UInt => value.UInt == 0 ? null : value.UInt.ToString(),
                FFXIVClientStructs.FFXIV.Component.GUI.ValueType.Bool => value.Byte == 0 ? null : "true",
                FFXIVClientStructs.FFXIV.Component.GUI.ValueType.Float => value.Float == 0 ? null : value.Float.ToString("R"),
                FFXIVClientStructs.FFXIV.Component.GUI.ValueType.Undefined or FFXIVClientStructs.FFXIV.Component.GUI.ValueType.Null => null,
                _ when value.String.Value != null => value.String.ToString() is { Length: > 0 } s ? s.Replace('\n', ' ') : null,
                _ => null,
            };
            if (shown != null)
                text.AppendLine($"{i}\t{value.Type}\t{shown}");
        }

        var path = Path.Combine(Svc.PluginInterface.ConfigDirectory.FullName, $"api13-{addonName}-{DateTime.Now:yyyyMMdd-HHmmss}.txt");
        File.WriteAllText(path, text.ToString(), new UTF8Encoding(true));
        Svc.Log.Information($"[ICE API13] Dumped {count} AtkValues of {addonName} to {path}");
        return path;
    }
}
