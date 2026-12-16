using HarmonyLib;
using PvZ_Fusion_Translator.AssetStore;
using InGameUI = Il2CppNewPVZ.InGameUI;

namespace PvZ_Fusion_Translator.Patches.Modes.NewPVZ
{
    [HarmonyPatch(typeof(InGameUI))]
    public static class InGameUI_Patch
    {
        [HarmonyPatch(nameof(InGameUI.ShowOpeningLevelName))]
        [HarmonyPostfix]
        public static void ShowOpeningLevelName(InGameUI __instance)
        {
            UITextTranslator.Translate(__instance.openingLevelName);
        }

        [HarmonyPatch(nameof(InGameUI.ShowBattleLevelName))]
        [HarmonyPostfix]
        public static void ShowBattleLevelName(InGameUI __instance)
        {
            UITextTranslator.Translate(__instance.battleLevelName);
        }

        [HarmonyPatch(nameof(InGameUI.ShowFusionDetails))]
        [HarmonyPostfix]
        public static void ShowFusionDetails(InGameUI __instance)
        {
            UITextTranslator.Translate(__instance.fusionTooltipName);
            UITextTranslator.Translate(__instance.fusionTooltipMaterials);
        }
    }
}
