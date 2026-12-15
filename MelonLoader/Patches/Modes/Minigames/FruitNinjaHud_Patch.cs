using HarmonyLib;
using Il2CppGodFruitNinja;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.Minigames
{
    // Gods Evolved: Fruit Ninja battle HUD, refreshed every frame.
    [HarmonyPatch(typeof(FruitNinjaHud))]
    public static class FruitNinjaHud_Patch
    {
        [HarmonyPatch(nameof(FruitNinjaHud.Initialize))]
        [HarmonyPatch(nameof(FruitNinjaHud.Refresh))]
        [HarmonyPatch(nameof(FruitNinjaHud.RefreshCombo))]
        [HarmonyPatch(nameof(FruitNinjaHud.OnMiss))]
        [HarmonyPostfix]
        public static void TranslateHud(FruitNinjaHud __instance)
        {
            UITextTranslator.Translate(__instance.text);
            UITextTranslator.Translate(__instance.combo);
            UITextTranslator.Translate(__instance.remaining);
            UITextTranslator.Translate(__instance.tactics);
        }
    }
}
