using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.TravelRogue
{
    [HarmonyPatch(typeof(TravelRogueEquipmentPopup))]
    public static class TravelRogueEquipmentPopup_Patch
    {
        // Show and ShowCard fill the texts, then Open sizes the popup: translate in between.
        [HarmonyPatch(nameof(TravelRogueEquipmentPopup.Open))]
        [HarmonyPrefix]
        public static void TranslateContent(TravelRogueEquipmentPopup __instance)
        {
            UITextTranslator.TranslateTree(__instance);
        }

        // Open writes the closing hint itself.
        [HarmonyPatch(nameof(TravelRogueEquipmentPopup.Open))]
        [HarmonyPostfix]
        public static void TranslateHint(TravelRogueEquipmentPopup __instance)
        {
            UITextTranslator.Translate(__instance.hint);
        }
    }
}
