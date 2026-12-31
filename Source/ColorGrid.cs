using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace ChooseYourColor;

/// <summary>Draws a wrapping grid of clickable color swatches.</summary>
public static class ColorGrid
{
    private const float SwatchSize = 28f;
    private const float Gap = 4f;
    private const float Step = SwatchSize + Gap;
    private const int LeftButton = 0;
    private const int RightButton = 1;

    public static float HeightFor(int count, float width) =>
        Mathf.CeilToInt(count / (float)ColumnsFor(width)) * Step;

    public static void Draw(Rect rect, List<ColorDef> colors, ColorDef selected,
        Action<ColorDef> onLeftClick, Action<ColorDef> onRightClick = null)
    {
        int columns = ColumnsFor(rect.width);
        for (int i = 0; i < colors.Count; i++)
        {
            Rect swatch = new(rect.x + i % columns * Step, rect.y + i / columns * Step, SwatchSize, SwatchSize);
            DrawSwatch(swatch, colors[i], colors[i] == selected);

            if (Clicked(swatch, LeftButton))
            {
                onLeftClick(colors[i]);
            }
            else if (onRightClick != null && Clicked(swatch, RightButton))
            {
                onRightClick(colors[i]);
            }
        }
    }

    private static int ColumnsFor(float width) => Mathf.Max(1, Mathf.FloorToInt((width + Gap) / Step));

    private static void DrawSwatch(Rect rect, ColorDef color, bool selected)
    {
        Widgets.DrawBoxSolid(rect.ContractedBy(2f), color.color);
        Widgets.DrawHighlightIfMouseover(rect);
        if (selected)
        {
            Widgets.DrawBox(rect, 2);
        }
        if (!color.label.NullOrEmpty())
        {
            TooltipHandler.TipRegion(rect, color.LabelCap);
        }
    }

    private static bool Clicked(Rect rect, int button)
    {
        Event current = Event.current;
        if (current.type != EventType.MouseDown || current.button != button || !Mouse.IsOver(rect))
        {
            return false;
        }
        current.Use();
        return true;
    }
}
