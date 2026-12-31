using System.Collections.Generic;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace ChooseYourColor;

/// <summary>Adds a button next to the favorite color shown on the pawn's character card.</summary>
[StaticConstructorOnStartup]
public static class FavoriteColorButton
{
    private const float ButtonWidth = 22f;

    static FavoriteColorButton()
    {
        new Harmony("Erthie.ChooseYourFingColor").Patch(
            AccessTools.Method(typeof(CharacterCardUtility), "DoTopStack"),
            transpiler: new HarmonyMethod(typeof(FavoriteColorButton), nameof(InsertButton)));
    }

    /// <summary>
    /// Calls <see cref="AddButton"/> right after the game adds the favorite color to the card,
    /// inside the same condition, so the button only exists when the color is visible.
    /// </summary>
    private static IEnumerable<CodeInstruction> InsertButton(IEnumerable<CodeInstruction> instructions)
    {
        var favoriteColor = AccessTools.Field(typeof(Pawn_StoryTracker), nameof(Pawn_StoryTracker.favoriteColor));
        var addElement = AccessTools.Method(typeof(List<GenUI.AnonymousStackElement>), "Add");
        bool colorFound = false;
        bool inserted = false;

        foreach (CodeInstruction instruction in instructions)
        {
            yield return instruction;

            colorFound |= instruction.LoadsField(favoriteColor);
            if (colorFound && !inserted && instruction.Calls(addElement))
            {
                yield return CodeInstruction.LoadField(typeof(CharacterCardUtility), "tmpStackElements");
                yield return new CodeInstruction(OpCodes.Ldarg_0);
                yield return CodeInstruction.Call(typeof(FavoriteColorButton), nameof(AddButton));
                inserted = true;
            }
        }

        if (!inserted)
        {
            Log.Error("[Choose your f***ing color] Favorite color not found on the character card: the button is unavailable.");
        }
    }

    private static void AddButton(List<GenUI.AnonymousStackElement> elements, Pawn pawn)
    {
        if (!pawn.IsFreeNonSlaveColonist)
        {
            return;
        }
        elements.Add(new GenUI.AnonymousStackElement
        {
            width = ButtonWidth,
            drawer = rect =>
            {
                if (Widgets.ButtonImage(rect, TexButton.Rename, tooltip: "CYC_ChangeColor".Translate()))
                {
                    Find.WindowStack.Add(new Dialog_ChooseFavoriteColor(pawn));
                }
            }
        });
    }
}
