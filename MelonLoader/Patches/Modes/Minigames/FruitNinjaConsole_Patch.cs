using HarmonyLib;
using Il2CppGodFruitNinja;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.Minigames
{
    // Gods Evolved: Fruit Ninja F8 upgrade console, built in code under its own root.
    [HarmonyPatch(typeof(FruitNinjaConsole))]
    public static class FruitNinjaConsole_Patch
    {
        [HarmonyPatch(nameof(FruitNinjaConsole.Build))]
        [HarmonyPatch(nameof(FruitNinjaConsole.RenderRows))]
        [HarmonyPostfix]
        public static void TranslateConsole(FruitNinjaConsole __instance)
        {
            UITextTranslator.TranslateTree(__instance.root);
        }

        // The status line is rewritten every frame; command results and the quality filter are written by button callbacks.
        [HarmonyPatch(nameof(FruitNinjaConsole.Update))]
        [HarmonyPostfix]
        public static void Update(FruitNinjaConsole __instance)
        {
            UITextTranslator.Translate(__instance.status);
            UITextTranslator.Translate(__instance.result);
            UITextTranslator.Translate(__instance.qualityLabel);
        }
    }
}
