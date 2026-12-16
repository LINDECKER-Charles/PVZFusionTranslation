using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.TravelRogue
{
    [HarmonyPatch(typeof(TravelRogueSellZone))]
    public static class TravelRogueSellZone_Patch
    {
        [HarmonyPatch(nameof(TravelRogueSellZone.Show))]
        [HarmonyPostfix]
        public static void Show(TravelRogueSellZone __instance)
        {
            UITextTranslator.Translate(__instance.label);
        }
    }
}
