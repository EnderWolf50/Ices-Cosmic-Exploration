using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ICE.Utilities.Cosmic_Helper;

public static partial class CosmicHelper
{
    public class CustomNotes
    {
        public string NoteInfo { get; set; } = "";
        public float SPM { get; set; } = 0;
    };

    // public static Dictionary<uint, CustomNotes> CustomMissionNotes = CreateMissionNotes();

    public static void CreateMissionNotes()
    {
        var notesDictonary = new Dictionary<uint, CustomNotes>();

        // Dual Class Missions
        AddMissions(notesDictonary, 256f, 
            Loc.T("I would HIGHLY recommend doing these as you first start out.\n") +
            Loc.T("Knocks out 2 classes at once, allowing you to double dip and get done quicker.\n") +
            Loc.T("Make sure the turnin is on silver, gold isn't worth the extra time") +
            Loc.T("Also, best for A Rank level on Sinus"),
            496, 497, 498, 502, 503, 504);

        AddMissions(notesDictonary, 228f, "" +
            Loc.T("Best fishing mission.... period. Which sucks.\n") +
            Loc.T("Turnin on silver for best results. Don't do the other dual class, it's not worth\n") +
            Loc.T("Recommend Raphael Solver"),
            509);

        // Basic Sinus A Ranks
        AddMissions(notesDictonary, 241f, 
            Loc.T("Best Score Per Minute outside of weather missions"),
            295, 115, 70, 205, 25, 340, 160, 250);

        // Sinus Weather Missions
        AddMissions(notesDictonary, 490f,
            Loc.T("Best Score Per Minute on Sinus. Ideally you would want to focus these as much as possible.\n") +
            Loc.T("Aim to complete these on silver, that's the best SPM you'll get with the lv. 100 gear"),
            31, 32, 76, 77, 121, 122, 166, 167, 211, 212, 256, 257, 301, 302, 346, 347);

        // Sinus A Rank Missions
        AddMissions(notesDictonary, 207f,
            Loc.T("If you're not doing the dual craft missions (you should be, this is worse), then this is the 2nd best \n") +
            Loc.T("Aim for silver or gold on this, they average about the same"),
            387, 432);

        // Sinus Critical Missions
        AddMissions(notesDictonary, 406f,
            Loc.T("Always aim to do criticals when you can for score"),
            536, 537, 538, 539, 540, 541, 542, 543, 544);

        // Basic Phaenna
        AddMissions(notesDictonary, 336f, 
            Loc.T("Best Score Per Minute out of weather missions.\n") +
            Loc.T("Raphael Solver is a hard requirement to reach this"),
            569, 611, 653, 695, 737, 779, 821, 863);

        // Phaenna Sequence
        AddMissions(notesDictonary, 362f,
            Loc.T("This set of sequence missions is the best if you're chaining missions \n") +
            Loc.T("This averages out to being better than a normal mission."),
            580, 622, 664, 706, 748, 790, 832, 874);

        // Phaenna Weather
        AddMissions(notesDictonary, 281f,
            Loc.T("Best Weather missions that are here, not really worth doing over the basic missions IMHO. But The info is here for you"),
            573, 615, 657, 699, 741, 783, 825, 867);

        AddMissions(notesDictonary, 379f,
            Loc.T("Criticals are always worth doing for score"),
            1007, 1008, 1009, 1010, 1011, 1012, 1013, 1014, 1015, 1016, 1017, 1018, 
            1019, 1020, 1021, 1022, 1023, 1024, 1025, 1026, 1027, 1028, 1029, 1030);

        AddMissions(notesDictonary, 211f,
            Loc.T("Best general gathering ones to do on Phaenna, not better than dual class.\n") +
            Loc.T("But if you're sticking around for weather missions, might as well do this."),
            909, 951);

        AddMissions(notesDictonary, 437f,
            Loc.T("Really good weather missions for scoring, if these are up, you typically want to aim to do them."),
            917, 959);

        AddMissions(notesDictonary, 392f,
            Loc.T("Second best weather missions for scoring, still good to focus over the basic A Ranks"),
            896, 938);

        // Auxesia (1370+): add AddMissions(...) blocks when you have SPM numbers from in-zone runs.
        // Unlock / quick-level IDs are built automatically — see CosmicMissionLists.cs.
        // If the sheet misses rows, use ManualUnlockAdditions / ManualQuickLevelAdditions there.

        AddMissions(notesDictonary, 342.85f,
            Loc.T("Food: All I Pebre HQ\n") +
            Loc.T("Pots: Cunning Craftsman's Tisane\n") +
            Loc.T("Solver: Macro / Raphael\n") +
            Loc.T("3rd best overall, but still great for dronebit farming/easily farmable."),
            1389, 1417, 1445, 1473, 1501, 1529, 1557, 1585);

        AddMissions(notesDictonary, 383.46f,
            Loc.T("Solver: Macro / Raphael\n") +
            Loc.T("2nd best / contention for best overall. Only reason why it's not the best is because it's not up all the time\n") +
            Loc.T("Still great SPM and great for dronebits"),
            1390, 1418, 1446, 1474, 1502, 1530, 1558, 1586);

        AddMissions(notesDictonary, 1700f,
            Loc.T("THE BEST one to do period. Like absolutely insane how much they buffed this (it was originally at 1k originally\n") +
            Loc.T("Now it's just really dumb MAKE SURE TO SET TO QUICK TURNIN for class score.\n") +
            Loc.T("MASTERY\n") +
            Loc.T("Set goal to 6,250 in the turnin section for ~19,800 mastery points every 1 minute"),
            1621, 1649);

        AddMissions(notesDictonary, 1200,
            Loc.T("Class score: Set to Quick Turnin\n") +
            Loc.T("Mastery\n") +
            Loc.T("Set the score turnin at 50k, or set to quick turnin. You'll probably hit it for both reguardless.\n") +
            Loc.T("You'll get ~19-20k mastery points per turnin every 3ish minutes"),
            1677);

        AddMissions(notesDictonary, 384f,
            Loc.T("Food: All I Pebre HQ\n") +
            Loc.T("Pots: Cunning Craftsman's Tisane\n") +
            Loc.T("Solver: Macro / Raphael\n") +
            Loc.T("Probably the best for always being up all the time once you unlock it.\n") +
            Loc.T("Set the Stellar Hand usages for x2\n") +
            Loc.T("MASTERY\n") +
            Loc.T("Set to turnin after x6 crafts, will net you ~30k mastery points every 6 minutes"),
            1396, 1424, 1452, 1480, 1508, 1536, 1564, 1592);

        foreach (var mission in notesDictonary)
        {
#if API13
            // The notes also cover 7.4+ missions (e.g. 1389-1592) that 7.3 game data lacks.
            if (!SheetMissionDict.TryGetValue(mission.Key, out var sheetMission))
                continue;
            sheetMission.BestSPM = mission.Value;
#else
            SheetMissionDict[mission.Key].BestSPM = mission.Value;
#endif
        }
    }

    private static void AddMissions(Dictionary<uint, CustomNotes> dict, float spm, string note, params uint[] missionIds)
    {
        foreach (var id in missionIds)
        {
            dict[id] = new CustomNotes { SPM = spm, NoteInfo = note };
        }
    }

    /// <summary>Filled by CosmicMissionLists.BuildFromSheet() during startup — not a hand-edited list anymore.</summary>
    public static IEnumerable<uint> QuickLevelList => CosmicMissionLists.QuickLevelList;

    /// <summary>Filled by CosmicMissionLists.BuildFromSheet() during startup — not a hand-edited list anymore.</summary>
    public static IEnumerable<uint> Unlock_MissionList => CosmicMissionLists.UnlockMissionList;

    public class LevelInfo
    {
        public uint Level { get; set; } = 10;
        public List<uint> MissionId { get; set; } = new();
    }
}
