using HarmonyLib;
using Il2CppNewPVZ;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.NewPVZ
{
    // Level select: level names and locked labels.
    [HarmonyPatch(typeof(AdventureMenu))]
    public static class AdventureMenu_Patch
    {
        [HarmonyPatch(nameof(AdventureMenu.RefreshEntrances))]
        [HarmonyPostfix]
        public static void RefreshEntrances(AdventureMenu __instance)
        {
            UITextTranslator.TranslateTree(__instance);
        }
    }
}
