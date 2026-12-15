using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.Minigames
{
    // Magic brush (神笔马良) drawing menu.
    [HarmonyPatch(typeof(MaLiangMenu))]
    public static class MaLiangMenu_Patch
    {
        [HarmonyPatch(nameof(MaLiangMenu.Start))]
        [HarmonyPatch(nameof(MaLiangMenu.ToggleGrid))]
        [HarmonyPatch(nameof(MaLiangMenu.SetDrawingOnly))]
        [HarmonyPostfix]
        public static void TranslateMenu(MaLiangMenu __instance)
        {
            UITextTranslator.TranslateTree(__instance);
        }

        // The brush label is rewritten every frame.
        [HarmonyPatch(nameof(MaLiangMenu.Update))]
        [HarmonyPostfix]
        public static void Update(MaLiangMenu __instance)
        {
            UITextTranslator.Translate(__instance.brushLabel);
            UITextTranslator.Translate(__instance.gridLabel);
            UITextTranslator.Translate(__instance.drawingHint);
        }
    }
}
