using HarmonyLib;
using Il2CppNewPVZ;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.NewPVZ
{
    [HarmonyPatch(typeof(AlmanacMenu))]
    public static class AlmanacMenu_Patch
    {
        [HarmonyPatch(nameof(AlmanacMenu.RefreshCatalog))]
        [HarmonyPatch(nameof(AlmanacMenu.ShowPlantDetails))]
        [HarmonyPatch(nameof(AlmanacMenu.ShowZombieDetails))]
        [HarmonyPostfix]
        public static void TranslateMenu(AlmanacMenu __instance)
        {
            UITextTranslator.TranslateTree(__instance);
        }
    }
}
