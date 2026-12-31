using Verse;

namespace ChooseYourColor;

public sealed class ChooseYourColorMod : Mod
{
    public static RecentColors RecentColors { get; private set; }

    public ChooseYourColorMod(ModContentPack content) : base(content)
    {
        RecentColors = GetSettings<RecentColors>();
    }
}
