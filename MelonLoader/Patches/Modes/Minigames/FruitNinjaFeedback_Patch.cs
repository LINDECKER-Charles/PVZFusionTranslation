using HarmonyLib;
using Il2CppGodFruitNinja;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.Minigames
{
    // Gods Evolved: Fruit Ninja slice popups ("痛快！一刀 {0} 瓜", hits, kills, damage).
    [HarmonyPatch(typeof(FruitNinjaFeedback))]
    public static class FruitNinjaFeedback_Patch
    {
        // CompleteSlice activates a pooled popup before writing it, so OnEnable sees the previous text;
        // which popup it took is not kept, so every active one goes through the cache.
        [HarmonyPatch(nameof(FruitNinjaFeedback.CompleteSlice))]
        [HarmonyPostfix]
        public static void CompleteSlice(FruitNinjaFeedback __instance)
        {
            var popups = __instance.popups;
            if (popups == null) return;

            foreach (FruitNinjaFeedback.Popup popup in popups)
            {
                if (popup != null && popup.Active) UITextTranslator.TranslateSegments(popup.Text);
            }
        }
    }
}
