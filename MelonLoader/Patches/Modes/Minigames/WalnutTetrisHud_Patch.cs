using HarmonyLib;
using Il2CppWalnutTetris;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.Minigames
{
    // Walnut Tetris minigame HUD.
    [HarmonyPatch(typeof(WalnutTetrisHud))]
    public static class WalnutTetrisHud_Patch
    {
        [HarmonyPatch(nameof(WalnutTetrisHud.Initialize))]
        [HarmonyPostfix]
        public static void Initialize(WalnutTetrisHud __instance)
        {
            // The HUD builds its texts under its own root, parented to InGameUI rather than to this component.
            UITextTranslator.TranslateTree(__instance.root);
        }

        [HarmonyPatch(nameof(WalnutTetrisHud.Refresh))]
        [HarmonyPatch(nameof(WalnutTetrisHud.Update))]
        [HarmonyPostfix]
        public static void TranslateStatus(WalnutTetrisHud __instance)
        {
            UITextTranslator.Translate(__instance.status);
            UITextTranslator.Translate(__instance.feedback);
        }
    }
}
