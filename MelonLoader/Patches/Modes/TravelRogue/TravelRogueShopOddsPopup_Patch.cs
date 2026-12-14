using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.TravelRogue
{
    [HarmonyPatch(typeof(TravelRogueShopOddsPopup))]
    public static class TravelRogueShopOddsPopup_Patch
    {
        [HarmonyPatch(nameof(TravelRogueShopOddsPopup.SetLevel))]
        [HarmonyPostfix]
        public static void SetLevel(TravelRogueShopOddsPopup __instance)
        {
            UITextTranslator.TranslateTree(__instance);
        }
    }
}
