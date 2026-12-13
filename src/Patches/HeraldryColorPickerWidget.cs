using BattleTech.UI;
using UnityEngine.Events;

namespace HeraldryPicker.Patches
{
    /// <summary>
    /// Fixes an issue where the color picker would not properly refresh its color options.
    /// </summary>
    [HarmonyPatch(typeof(HeraldryColorPickerWidget), "SetData")]
    public static class HeraldryColorPickerWidget_SetData
    {
        [HarmonyPrefix]
        public static bool Prefix(ref bool __runOriginal, HeraldryColorPickerWidget __instance, string selectedPrimaryColorId, string selectedSecondaryColorId, string selectedAccentColorId, UnityAction OnColorChanged)
        {
            Features.ColorIDHelper.SetData(__instance, selectedPrimaryColorId, selectedSecondaryColorId, selectedAccentColorId, OnColorChanged);
            __runOriginal = false;
            return false;
        }
    }
}
