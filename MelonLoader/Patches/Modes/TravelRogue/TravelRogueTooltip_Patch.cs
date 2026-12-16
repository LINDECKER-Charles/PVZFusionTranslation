using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.TravelRogue
{
    [HarmonyPatch(typeof(TravelRogueTooltip))]
    public static class TravelRogueTooltip_Patch
    {
        // Translated before the tooltip measures its text.
        [HarmonyPatch(nameof(TravelRogueTooltip.Show))]
        [HarmonyPrefix]
        public static void Show(ref string titleText, ref string bodyText)
        {
            titleText = UITextTranslator.TranslateString(titleText);
            bodyText = UITextTranslator.TranslateString(bodyText);
        }

        [HarmonyPatch(nameof(TravelRogueTooltip.Show))]
        [HarmonyPatch(nameof(TravelRogueTooltip.ShowEquipment))]
        [HarmonyPostfix]
        public static void TranslateTooltip(TravelRogueTooltip __instance)
        {
            UITextTranslator.TranslateTree(__instance);
        }
    }
}
