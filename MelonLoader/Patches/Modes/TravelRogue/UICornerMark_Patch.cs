using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.TravelRogue
{
    // Quality and tier badges drawn on Travel Evolution cards, items and option previews.
    [HarmonyPatch(typeof(UICornerMark))]
    public static class UICornerMark_Patch
    {
        [HarmonyPatch(nameof(UICornerMark.Render))]
        [HarmonyPostfix]
        public static void Render(UICornerMark __instance)
        {
            UITextTranslator.Translate(__instance.label);
        }
    }
}
