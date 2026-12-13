using BattleTech.Rendering.MechCustomization;
using BattleTech.UI;
using HeraldryPicker.Features;

namespace HeraldryPicker.Patches
{
    /// <summary>
    /// Shows the color name on both the header and each swatch of the color selectors.
    /// </summary>
    [HarmonyPatch(typeof(HorizontalScrollSelectorColor), "SetColor")]
    public static class HorizontalScrollSelectorColor_SetColor
    {
        [HarmonyPostfix]
        public static void Postfix(HorizontalScrollSelectorColor __instance, int index, ColorSwatch option)
        {
            ColorIDHelper.SetColorHeaderName(__instance, index, option);
            if (Main.Settings.ShowColorNameOnEachSwatch)
                ColorIDHelper.SetColorSwatchName(__instance, index, option);
        }
    }
}