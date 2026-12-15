using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;
using UnityEngine;

namespace PvZ_Fusion_Translator.Patches.Modes.Super_Editor
{
    [HarmonyPatch(typeof(CustomMenu_page2))]
    public static class CustomMenu_page2_Patch
    {
        private const string HouseRuleRowName = "僵尸进家失败";

        // The "zombie reaches the house" rule (4.2) is a row cloned from another toggle's row: its title and state are written after the clone is active.
        [HarmonyPatch(nameof(CustomMenu_page2.EnsureHouseRuleToggle))]
        [HarmonyPostfix]
        public static void EnsureHouseRuleToggle(CustomMenu_page2 __instance)
        {
            var toggle = __instance.zombieHouseFailure;
            if (!toggle) return;

            Transform row = toggle.transform;
            while (row && row.name != HouseRuleRowName) row = row.parent;
            UITextTranslator.TranslateTree(row ? row : toggle.transform.parent);
        }
    }
}
