using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Managers
{
    [HarmonyPatch(typeof(CustomPlantManager))]
    public static class CustomPlantManager_Patch
    {
        // "当前能力值：{0}/100", rewritten every frame.
        [HarmonyPatch(nameof(CustomPlantManager.Update))]
        [HarmonyPostfix]
        public static void Update(CustomPlantManager __instance)
        {
            UITextTranslator.Translate(__instance.abilityText);
        }
    }
}
