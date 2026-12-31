using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace ChooseYourColor;

/// <summary>Lets the player pick a pawn's favorite color from the game's colors or the recent palette.</summary>
public sealed class Dialog_ChooseFavoriteColor : Window
{
    private const float TitleHeight = 36f;
    private const float LabelHeight = 24f;
    private const float SectionGap = 12f;
    private const float ButtonHeight = 38f;
    private const float ScrollbarWidth = 16f;

    private readonly Pawn pawn;
    private readonly List<ColorDef> allColors;
    private List<ColorDef> recentColors;
    private ColorDef selected;
    private Vector2 scrollPosition;

    public override Vector2 InitialSize => new(460f, 400f);

    public Dialog_ChooseFavoriteColor(Pawn pawn)
    {
        this.pawn = pawn;
        selected = pawn.story.favoriteColor;
        // Same color types the game picks from when it generates a pawn.
        allColors = DefDatabase<ColorDef>.AllDefsListForReading
            .Where(def => def.colorType is ColorType.Misc or ColorType.Ideo)
            .OrderBy(def => def.colorType)
            .ThenBy(def => def.displayOrder)
            .ToList();
        recentColors = ChooseYourColorMod.RecentColors.Resolve();

        doCloseX = true;
        forcePause = true;
        absorbInputAroundWindow = true;
        closeOnClickedOutside = true;
    }

    public override void DoWindowContents(Rect inRect)
    {
        Text.Font = GameFont.Medium;
        Widgets.Label(inRect.TopPartPixels(TitleHeight), "CYC_Title".Translate(pawn.LabelShortCap));
        Text.Font = GameFont.Small;

        Rect buttons = inRect.BottomPartPixels(ButtonHeight);
        float y = DrawRecentColors(inRect, inRect.y + TitleHeight);
        DrawAllColors(new Rect(inRect.x, y, inRect.width, buttons.y - SectionGap - y));
        DrawButtons(buttons);
    }

    public override void OnAcceptKeyPressed()
    {
        Apply();
        base.OnAcceptKeyPressed();
    }

    private float DrawRecentColors(Rect inRect, float y)
    {
        Rect label = new(inRect.x, y, inRect.width, LabelHeight);
        Widgets.Label(label, "CYC_RecentColors".Translate());
        TooltipHandler.TipRegion(label, "CYC_RecentColorsTip".Translate());

        // At least one row, so the layout does not jump when the palette becomes empty.
        float height = ColorGrid.HeightFor(Mathf.Max(1, recentColors.Count), inRect.width);
        Rect grid = new(inRect.x, label.yMax, inRect.width, height);
        ColorGrid.Draw(grid, recentColors, selected, Select, RemoveRecent);
        return grid.yMax + SectionGap;
    }

    private void DrawAllColors(Rect rect)
    {
        Widgets.Label(rect.TopPartPixels(LabelHeight), "CYC_AllColors".Translate());

        Rect outRect = new(rect.x, rect.y + LabelHeight, rect.width, rect.height - LabelHeight);
        float viewWidth = outRect.width - ScrollbarWidth;
        Rect viewRect = new(0f, 0f, viewWidth, ColorGrid.HeightFor(allColors.Count, viewWidth));
        Widgets.BeginScrollView(outRect, ref scrollPosition, viewRect);
        ColorGrid.Draw(viewRect, allColors, selected, Select);
        Widgets.EndScrollView();
    }

    private void DrawButtons(Rect rect)
    {
        if (Widgets.ButtonText(rect.LeftHalf().ContractedBy(4f, 0f), "CancelButton".Translate()))
        {
            Close();
        }
        if (Widgets.ButtonText(rect.RightHalf().ContractedBy(4f, 0f), "Confirm".Translate()))
        {
            Apply();
            Close();
        }
    }

    private void Select(ColorDef color) => selected = color;

    private void RemoveRecent(ColorDef color)
    {
        ChooseYourColorMod.RecentColors.Remove(color);
        // A new list: the grid is still iterating over the current one.
        recentColors = ChooseYourColorMod.RecentColors.Resolve();
    }

    private void Apply()
    {
        if (selected == null || selected == pawn.story.favoriteColor)
        {
            return;
        }
        pawn.story.favoriteColor = selected;
        ChooseYourColorMod.RecentColors.Add(selected);
    }
}
