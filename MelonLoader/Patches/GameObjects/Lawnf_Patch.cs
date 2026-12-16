using HarmonyLib;
using Il2Cpp;

namespace PvZ_Fusion_Translator.Patches.GameObjects
{
    [HarmonyPatch(typeof(AlmanacCardUI))]
    public static class Lawnf_Patch
    {
        public static bool IsCardPopup = false;

        [HarmonyPatch(nameof(AlmanacCardUI.OnPointerDown))]
        [HarmonyPrefix]
        public static void Pre_OnPointerDown()
        {
            IsCardPopup = true;
        }
    }
}
