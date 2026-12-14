using HarmonyLib;
using Il2CppCore.RightMenu;
using Il2CppTMPro;
using PvZ_Fusion_Translator.AssetStore;
using UnityEngine.UI;

namespace PvZ_Fusion_Translator.Patches.GameObjects
{
    // Right-click plant menu (4.2): plant entries and their actions are buttons cloned and labelled in code.
    [HarmonyPatch(typeof(RightMenu))]
    public static class RightMenu_Patch
    {
        // name is also the button's object name: only the label is translated.
        [HarmonyPatch(nameof(RightMenu.CreateButton))]
        [HarmonyPostfix]
        public static void CreateButton(Button __result)
        {
            if (__result) UITextTranslator.Translate(__result.GetComponentInChildren<TMP_Text>());
        }

        // A plant that left the board gets "已离场 · " before its already translated name.
        [HarmonyPatch(nameof(RightMenu.TargetUnavailable))]
        [HarmonyPostfix]
        public static void TargetUnavailable(Button button)
        {
            if (button) UITextTranslator.TranslateSegments(button.GetComponentInChildren<TMP_Text>());
        }
    }
}
