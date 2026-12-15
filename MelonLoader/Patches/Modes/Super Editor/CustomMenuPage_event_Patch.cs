using HarmonyLib;
using Il2CppGameLevel;
using Il2CppTMPro;
using PvZ_Fusion_Translator.AssetStore;
using UnityEngine.UI;

namespace PvZ_Fusion_Translator.Patches.Modes.Super_Editor
{
    [HarmonyPatch(typeof(CustomMenuPage_event))]
    public static class CustomMenuPage_event_Patch
    {
        private const string StateOpen = "  <size=16>";
        private const string StateClose = "</size>";

        // Node details / level variables panel toggles: title + "  <size=16>已显示|已隐藏</size>", title and state translated apart.
        [HarmonyPatch(nameof(CustomMenuPage_event.UpdatePanelToggle))]
        [HarmonyPostfix]
        public static void UpdatePanelToggle(Toggle toggle)
        {
            if (!toggle) return;

            TMP_Text label = toggle.GetComponentInChildren<TMP_Text>(true);
            if (!label || string.IsNullOrEmpty(label.text)) return;

            string shown = label.text;
            int open = shown.IndexOf(StateOpen, StringComparison.Ordinal);
            if (open < 0 || !shown.EndsWith(StateClose, StringComparison.Ordinal))
            {
                UITextTranslator.Translate(label);
                return;
            }

            string title = shown.Substring(0, open);
            string state = shown.Substring(open + StateOpen.Length, shown.Length - open - StateOpen.Length - StateClose.Length);
            string translated = UITextTranslator.TranslateString(title) + StateOpen + UITextTranslator.TranslateString(state) + StateClose;
            if (translated == shown) return;

            label.text = translated;
            UITextTranslator.ApplyFont(label);
        }
    }
}
