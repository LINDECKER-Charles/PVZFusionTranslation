using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.TravelRogue
{
    [HarmonyPatch(typeof(TravelRogueCraftingOverlay))]
    public static class TravelRogueCraftingOverlay_Patch
    {
        [HarmonyPatch(nameof(TravelRogueCraftingOverlay.BuildPanel))]
        [HarmonyPatch(nameof(TravelRogueCraftingOverlay.ShowConfirmation))]
        [HarmonyPostfix]
        public static void TranslateOverlay(TravelRogueCraftingOverlay __instance)
        {
            UITextTranslator.TranslateTree(__instance);
        }
    }
}
