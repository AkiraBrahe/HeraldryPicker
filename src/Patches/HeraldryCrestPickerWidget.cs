using BattleTech.Data;
using BattleTech.UI;
using UnityEngine.Events;

namespace HeraldryPicker.Patches
{
    /// <summary>
    /// Fixes an issue where the crest picker could not be initialized when not visible.
    /// </summary>
    [HarmonyPatch(typeof(HeraldryCrestPickerWidget), "SetData")]
    public static class HeraldryCrestPickerWidget_SetData
    {
        [HarmonyPrefix]
        public static bool Prefix(ref bool __runOriginal, HeraldryCrestPickerWidget __instance, DataManager dataManager, string selectedCrestId, UnityAction crestSelectedCB)
        {
            Features.HeraldryPicker.SetData(__instance, dataManager, selectedCrestId, crestSelectedCB);
            __runOriginal = false;
            return false;
        }
    }
}