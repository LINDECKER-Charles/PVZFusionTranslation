using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.TravelRogue
{
    [HarmonyPatch(typeof(TravelRogueManager))]
    public static class TravelRogueManager_Patch
    {
        // In-battle "sync all plants" button and its sun cost.
        [HarmonyPatch(nameof(TravelRogueManager.RefreshPlantSynchronizationButton))]
        [HarmonyPostfix]
        public static void RefreshPlantSynchronizationButton(TravelRogueManager __instance)
        {
            UITextTranslator.TranslateTree(__instance.plantSyncButton);
            UITextTranslator.Translate(__instance.plantSyncCostLabel);
        }
    }
}
