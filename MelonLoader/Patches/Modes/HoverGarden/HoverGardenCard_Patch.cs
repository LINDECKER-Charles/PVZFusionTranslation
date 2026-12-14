using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.HoverGarden
{
    [HarmonyPatch(typeof(HoverGardenCard))]
    public static class HoverGardenCard_Patch
    {
        [HarmonyPatch(nameof(HoverGardenCard.Bind))]
        [HarmonyPostfix]
        public static void Bind(HoverGardenCard __instance)
        {
            UITextTranslator.Translate(__instance.title);
        }
    }
}
