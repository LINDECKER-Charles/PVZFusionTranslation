using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.TravelRogue
{
    // Travel Evolution F8 test console, built in code under its own root. Every tab is drawn by Render.
    [HarmonyPatch(typeof(TravelRogueDebugConsole))]
    public static class TravelRogueDebugConsole_Patch
    {
        [HarmonyPatch(nameof(TravelRogueDebugConsole.Build))]
        [HarmonyPatch(nameof(TravelRogueDebugConsole.Render))]
        [HarmonyPostfix]
        public static void TranslateConsole(TravelRogueDebugConsole __instance)
        {
            UITextTranslator.TranslateTree(__instance.root);
        }

        // Update refreshes the status line; command feedback is written by Execute, called from buttons and the input field.
        [HarmonyPatch(nameof(TravelRogueDebugConsole.Update))]
        [HarmonyPostfix]
        public static void Update(TravelRogueDebugConsole __instance)
        {
            UITextTranslator.Translate(__instance.status);
            UITextTranslator.Translate(__instance.feedback);
        }
    }
}
