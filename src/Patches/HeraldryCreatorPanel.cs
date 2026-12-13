using BattleTech.UI;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace HeraldryPicker.Patches
{
    #region UI Setup

    /// <summary>
    /// Adds a heraldry tab to the crest selector and sets up the faction filter dropdown.
    /// </summary>
    [HarmonyPatch(typeof(HeraldryCreatorPanel), "OnAddedToHierarchy")]
    public static class HeraldryCreatorPanel_OnAddedToHierarchy
    {
        [HarmonyPostfix]
        public static void Postfix(HeraldryCreatorPanel __instance)
        {
            Features.HeraldryPicker.AddHeraldryTab(__instance);
            Features.HeraldryPicker.SetupFactionFilter(__instance);
        }
    }

    #endregion

    #region State Management

    /// <summary>
    /// Resets the heraldry picker when the "Cancel" button is clicked.
    /// </summary>
    [HarmonyPatch(typeof(HeraldryCreatorPanel), "OnCancelClicked")]
    public static class HeraldryCreatorPanel_OnCancelClicked
    {
        [HarmonyPostfix]
        public static void Postfix(HeraldryCreatorPanel __instance) => Features.HeraldryPicker.ResetSelection(__instance);
    }

    /// <summary>
    /// Resets the heraldry picker when the "Reset" button is clicked.
    /// </summary>
    [HarmonyPatch(typeof(HeraldryCreatorPanel), "OnResetClicked")]
    public static class HeraldryCreatorPanel_OnResetClicked
    {
        [HarmonyPostfix]
        public static void Postfix(HeraldryCreatorPanel __instance) => Features.HeraldryPicker.ResetSelection(__instance);
    }

    #endregion

    #region Data Persistence Fixes

    /// <summary>
    /// Prevents overwriting a custom crest selection when refreshing the heraldry.
    /// </summary>
    [HarmonyPatch(typeof(HeraldryCreatorPanel), "RefreshHeraldry")]
    public static class HeraldryCreatorPanel_RefreshHeraldry
    {
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il) =>
            Features.HeraldryPicker.PreventCustomCrestOverwrite(instructions, il);
    }

    /// <summary>
    /// Ensures the correct crest ID is saved when applying a crest from a heraldry.
    /// </summary>
    [HarmonyPatch(typeof(HeraldryCreatorPanel), "SaveHeraldry")]
    public static class HeraldryCreatorPanel_SaveHeraldry
    {
        [HarmonyTranspiler]
        public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions, ILGenerator il) =>
            Features.HeraldryPicker.SaveCustomCrest(instructions, il);
    }

    #endregion
}