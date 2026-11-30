using System;
using System.Collections.Generic;
using System.Text;

namespace ICE.Utilities.Cosmic_Helper;

public static unsafe partial class CosmicHelper
{
    public static string PlaylistOptionString(PlaylistOptions option)
    {
        if (CosmicMoonRegistry.TryGetMoonForMaxRelicOption(option, out var moon))
            return Loc.F("Max {0} Relic [Lv. {1}]", moon.DisplayName, moon.MaxRelicStage);

        return option switch
        {
            PlaylistOptions.None => Loc.T("None"),
            PlaylistOptions.SelectedRelicLv => Loc.T("Selected Relic Level"),
            PlaylistOptions.CreditAmount => Loc.T("Credit Amount"),
            PlaylistOptions.PlanetAmount => Loc.T("Planetary Credit Amount"),
            PlaylistOptions.DronebitAmount => Loc.T("Planetary Dronebit Amount"),
            PlaylistOptions.ClassLevel => Loc.T("Class Level"),
            PlaylistOptions.ClassScore => Loc.T("Class Score"),
            PlaylistOptions.GoldClassMissions => Loc.T("All Missions Golded"),
            PlaylistOptions.ToolMaxExp => Loc.T("Max Tool Exp"),
            PlaylistOptions.MasteryScore => Loc.T("Mastery Score"),
            _ => "???"
        };
    }
}
