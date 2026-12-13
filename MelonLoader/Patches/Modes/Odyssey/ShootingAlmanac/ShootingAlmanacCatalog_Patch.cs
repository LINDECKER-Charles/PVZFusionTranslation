using HarmonyLib;
using Il2CppGameLevel.RogueShooting;

namespace PvZ_Fusion_Translator.Patches.Modes.Odyssey.ShootingAlmanac
{
    [HarmonyPatch(typeof(ShootingAlmanacCatalog))]
    public static class ShootingAlmanacCatalog_Patch
    {
        public static string shootingAlmanacContent = "";
    }
}
