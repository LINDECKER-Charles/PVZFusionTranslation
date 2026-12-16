using HarmonyLib;
using Il2Cpp;
using Il2CppGameLevel.EventNodes;
using Il2CppTMPro;
using PvZ_Fusion_Translator.AssetStore;
using UnityEngine;

namespace PvZ_Fusion_Translator.Patches.Modes.Super_Editor.GameLevel.EventNodes
{
    // Level editor guide (制作指南). The window is built in code under a new GameObject, so OnEnable only sees empty texts.
    [HarmonyPatch(typeof(CreatorHelpWindow))]
    public static class CreatorHelpWindow_Patch
    {
        private const string GuideButtonName = "关卡制作指南入口";
        private const string SelectedTopicMark = "● ";
        // The editor windows' close buttons read 关闭, an entry translated for the off state of toggles.
        private const string CloseLabel = "关闭";
        private const string CloseKey = "合上";

        internal static string TranslateButtonLabel(string label) =>
            label == CloseLabel ? StringStore.TranslateText(CloseKey) : UITextTranslator.TranslateString(label);

        // SetPage lays the page out right after writing it, so the page is translated before it is measured.
        // Both parameters are only written to heading and body.
        [HarmonyPatch(nameof(CreatorHelpWindow.SetPage))]
        [HarmonyPrefix]
        public static void SetPage(ref string title, ref string text)
        {
            title = UITextTranslator.TranslateString(title);
            text = TranslatePage(text);
        }

        // The page keeps the window's font, which has no œ, « » or À and spaces out accented letters. The guide is also
        // translated where it is loaded (EventNodeHelp_Patch), so the text is often French already and Translate never sets the font.
        [HarmonyPatch(nameof(CreatorHelpWindow.SetPage))]
        [HarmonyPostfix]
        public static void SetPageFont(CreatorHelpWindow __instance)
        {
            UITextTranslator.ApplyFont(__instance.heading);
            UITextTranslator.ApplyFont(__instance.body);
        }

        [HarmonyPatch(nameof(CreatorHelpWindow.Build))]
        [HarmonyPostfix]
        public static void Build(CreatorHelpWindow __instance)
        {
            TranslateWindow(__instance);
        }

        // Static methods: both open the window through Open, which keeps it in current.
        [HarmonyPatch(nameof(CreatorHelpWindow.ShowGuide))]
        [HarmonyPatch(nameof(CreatorHelpWindow.ShowNode))]
        [HarmonyPostfix]
        public static void TranslateCurrent()
        {
            TranslateWindow(CreatorHelpWindow.current);
        }

        // The selected topic's button reads "● " + title, a shape no entry has.
        [HarmonyPatch(nameof(CreatorHelpWindow.SelectTopic))]
        [HarmonyPostfix]
        public static void SelectTopic(CreatorHelpWindow __instance)
        {
            var buttons = __instance.topicButtons;
            if (buttons != null)
            {
                for (int i = 0; i < buttons.Count; i++)
                {
                    TheButton button = buttons[i];
                    if (button) TranslateTopicLabel(button.GetComponentInChildren<TMP_Text>(true));
                }
            }
            TranslateWindow(__instance);
        }

        // Called by CustomMenu.Awake; the button is created once and found again by its object name.
        [HarmonyPatch(nameof(CreatorHelpWindow.AddGuideButton))]
        [HarmonyPostfix]
        public static void AddGuideButton(Transform parent)
        {
            if (parent) UITextTranslator.TranslateTree(parent.Find(GuideButtonName));
        }

        // The body, already translated by SetPage, is left out: a guide page is several KB, and a regex matching one of its
        // fragments would replace the whole page.
        private static void TranslateWindow(CreatorHelpWindow window)
        {
            if (!window) return;

            foreach (TMP_Text text in window.GetComponentsInChildren<TMP_Text>(true))
            {
                if (text == window.body) continue;

                if (text.text == CloseLabel)
                {
                    text.text = TranslateButtonLabel(CloseLabel);
                    UITextTranslator.ApplyFont(text);
                    continue;
                }
                UITextTranslator.Translate(text);
            }
        }

        // A page is tried whole (an exact entry or a regex spanning it), then line by line: TranslateString would also
        // apply a regex matching a single fragment to the whole page.
        private static string TranslatePage(string text)
        {
            if (string.IsNullOrEmpty(text) || !Utils.CheckForUntranslatedText(text)) return text;

            string whole = StringStore.TranslateWholeText(text);
            if (whole != text) return whole;

            // Node pages are built with StringBuilder.AppendLine, which ends lines with "\r\n" on Windows.
            string[] lines = text.Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].TrimEnd('\r');
                lines[i] = UITextTranslator.TranslateString(line) + lines[i].Substring(line.Length);
            }
            return string.Join('\n', lines);
        }

        private static void TranslateTopicLabel(TMP_Text label)
        {
            if (!label) return;

            string shown = label.text;
            if (string.IsNullOrEmpty(shown) || !shown.StartsWith(SelectedTopicMark, StringComparison.Ordinal))
            {
                UITextTranslator.Translate(label);
                return;
            }

            string title = shown.Substring(SelectedTopicMark.Length);
            string translated = UITextTranslator.TranslateString(title);
            if (translated == title) return;

            label.text = SelectedTopicMark + translated;
            UITextTranslator.ApplyFont(label);
        }
    }
}
