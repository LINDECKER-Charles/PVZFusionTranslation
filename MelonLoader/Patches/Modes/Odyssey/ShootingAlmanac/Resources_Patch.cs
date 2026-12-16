using HarmonyLib;
using UnityEngine;

namespace PvZ_Fusion_Translator.Patches.Modes.Odyssey.ShootingAlmanac
{
    [HarmonyPatch(typeof(Resources))]
    public static class Resources_Patch
    {
        // Set while the mod loads the untranslated index itself (dump, template), so it is not swapped for the translation.
        public static bool isLoadingRawIndex = false;

        [HarmonyPatch(nameof(Resources.Load), new System.Type[] { typeof(string), typeof(Il2CppSystem.Type) })]
        [HarmonyPrefix]
        public static bool Load(ref string path, ref UnityEngine.Object __result)
        {
            if (isLoadingRawIndex || path != "UI/Data/ShootingAlmanacIndex" || !Core.godsEvolvedDumped) return true;

            FileLoader.LoadShootingAlmanacStrings();
            __result = new TextAsset(TextAsset.CreateOptions.CreateNativeObject, ShootingAlmanacCatalog_Patch.shootingAlmanacContent);
            return false;
        }
    }
}
