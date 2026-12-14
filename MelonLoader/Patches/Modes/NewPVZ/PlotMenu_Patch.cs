using HarmonyLib;
using Il2CppNewPVZ;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.NewPVZ
{
    // Story lines of the parallel-space adventure, revealed character by character.
    [HarmonyPatch(typeof(PlotMenu))]
    public static class PlotMenu_Patch
    {
        // Translate the loaded lines themselves so the typewriter effect counts the translated characters.
        [HarmonyPatch(nameof(PlotMenu.SetLevel))]
        [HarmonyPostfix]
        public static void SetLevel(PlotMenu __instance)
        {
            var lines = __instance.currentTexts;
            if (lines == null) return;

            for (int i = 0; i < lines.Count; i++)
            {
                lines[i] = UITextTranslator.TranslateString(lines[i]);
            }
        }

        [HarmonyPatch(nameof(PlotMenu.Show))]
        [HarmonyPatch(nameof(PlotMenu.ShowNext))]
        [HarmonyPatch(nameof(PlotMenu.CompleteText))]
        [HarmonyPostfix]
        public static void TranslateTip(PlotMenu __instance)
        {
            UITextTranslator.ApplyFont(__instance.textMesh);
            UITextTranslator.Translate(__instance.continueTip);
        }
    }
}
