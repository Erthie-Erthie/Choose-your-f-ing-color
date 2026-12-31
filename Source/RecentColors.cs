using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace ChooseYourColor;

/// <summary>
/// Recently used colors, newest first. Stored in the mod settings so every save shares them.
/// Def names are stored because settings are loaded before defs exist.
/// </summary>
public sealed class RecentColors : ModSettings
{
    private const int MaxCount = 20;

    private List<string> defNames = [];

    /// <summary>Known colors only: names from mods that are no longer active are skipped.</summary>
    public List<ColorDef> Resolve() =>
        defNames.Select(DefDatabase<ColorDef>.GetNamedSilentFail).Where(def => def != null).ToList();

    public void Add(ColorDef color)
    {
        defNames.Remove(color.defName);
        defNames.Insert(0, color.defName);
        if (defNames.Count > MaxCount)
        {
            defNames.RemoveRange(MaxCount, defNames.Count - MaxCount);
        }
        Write();
    }

    public void Remove(ColorDef color)
    {
        if (defNames.Remove(color.defName))
        {
            Write();
        }
    }

    public override void ExposeData()
    {
        Scribe_Collections.Look(ref defNames, "recentColors", LookMode.Value);
        defNames ??= [];
    }
}
