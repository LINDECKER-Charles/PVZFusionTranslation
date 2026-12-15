using HarmonyLib;
using Il2CppGameLevel.EventNodes;
using Il2CppTMPro;
using PvZ_Fusion_Translator.AssetStore;
using PvZ_Fusion_Translator.Patches.BaseTextObjects;
using UnityEngine;

namespace PvZ_Fusion_Translator.Patches.Modes.Super_Editor.GameLevel.EventNodes
{
    [HarmonyPatch(typeof(RuntimeEventNodeEditor))]
    public static class RuntimeEventNodeEditor_Patch
    {
        public static TMP_FontAsset fontAsset => FontStore.LoadTMPFont(Utils.Language.ToString());

        private const string WorkbenchSeparator = "  ·  ";

        // Rule workbench (4.2): its buttons and labels are only built here, and text is only written to the created component.
        [HarmonyPatch(nameof(RuntimeEventNodeEditor.MakeButton))]
        [HarmonyPatch(nameof(RuntimeEventNodeEditor.MakeText))]
        [HarmonyPrefix]
        public static void MakeControl(ref string text)
        {
            text = CreatorHelpWindow_Patch.TranslateButtonLabel(text);
        }

        // The text arrives translated, so the game font stays: it has no œ, « » or À and spaces out accented letters.
        [HarmonyPatch(nameof(RuntimeEventNodeEditor.MakeText))]
        [HarmonyPostfix]
        public static void MakeTextFont(TextMeshProUGUI __result)
        {
            UITextTranslator.ApplyFont(__result);
        }

        // The message is kept raw in workbenchMessage, so only the status line is translated: "事件规则工具  ·  " + message.
        [HarmonyPatch(nameof(RuntimeEventNodeEditor.ShowWorkbenchMessage))]
        [HarmonyPostfix]
        public static void ShowWorkbenchMessage(RuntimeEventNodeEditor __instance)
        {
            TextMeshProUGUI status = __instance.statusText;
            if (!status || string.IsNullOrEmpty(status.text)) return;

            string shown = status.text;
            int separator = shown.IndexOf(WorkbenchSeparator, StringComparison.Ordinal);
            string translated = separator < 0
                ? UITextTranslator.TranslateString(shown)
                : UITextTranslator.TranslateString(shown.Substring(0, separator)) + WorkbenchSeparator + UITextTranslator.TranslateString(shown.Substring(separator + WorkbenchSeparator.Length));
            if (translated == shown) return;

            status.text = translated;
            UITextTranslator.ApplyFont(status);
        }

        [HarmonyPatch(nameof(RuntimeEventNodeEditor.Update))]
        [HarmonyPostfix]
        public static void Update(RuntimeEventNodeEditor __instance)
        {
            // translate the new screens (3.7)
            TranslateFullTransform(__instance.nodeInfoPanel.transform);
            TranslateFullTransform(__instance.attributePanel.transform);
            TranslateFullTransform(__instance.canvas.transform);
            if(__instance.TryGetComponent<EventNodeContextMenu>(out EventNodeContextMenu eventNodeContextMenu))
            {
                TranslateFullTransform(eventNodeContextMenu.transform);
            }
        }
    
        public static void TranslateFullTransform(Transform transform)
        {
            if (transform == null) return;

            foreach(TextMeshProUGUI txt in transform.GetComponentsInChildren<TextMeshProUGUI>())
            {
                txt.text = RuntimeNodeUI_Patch.TranslateCodeText(txt.text);
                txt.font = fontAsset;
            }

            foreach(TMP_InputField inputField in transform.GetComponentsInChildren<TMP_InputField>())
            {
                TMP_InputField_Patch.OnEnable(inputField);
                foreach(TextMeshProUGUI txt in inputField.GetComponentsInChildren<TextMeshProUGUI>(true))
                {
                    txt.text = RuntimeNodeUI_Patch.TranslateCodeText(txt.text);
                }
            }
        }
    }
}
