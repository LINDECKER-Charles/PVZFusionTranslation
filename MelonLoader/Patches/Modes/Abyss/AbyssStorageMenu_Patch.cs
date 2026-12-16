using HarmonyLib;
using Il2CppGameLevel.Abyss;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.Abyss
{
    [HarmonyPatch(typeof(AbyssStorageMenu))]
    public static class AbyssStorageMenu_Patch
    {
        // Ticket counts and the storage size hint ("完成第{0}关即可扩大仓库容量") are written once, in Start.
        [HarmonyPatch(nameof(AbyssStorageMenu.Start))]
        [HarmonyPostfix]
        public static void Start(AbyssStorageMenu __instance)
        {
            UITextTranslator.TranslateTree(__instance);
        }

        // Health, speed and damage reinforcement: level, bonus and next cost lines, each translated on its own.
        [HarmonyPatch(nameof(AbyssStorageMenu.UpdateReinforceText))]
        [HarmonyPostfix]
        public static void UpdateReinforceText(AbyssStorageMenu __instance)
        {
            UITextTranslator.TranslateSegments(__instance.healthInfo);
            UITextTranslator.TranslateSegments(__instance.speedInfo);
            UITextTranslator.TranslateSegments(__instance.damageInfo);
        }
    }
}
