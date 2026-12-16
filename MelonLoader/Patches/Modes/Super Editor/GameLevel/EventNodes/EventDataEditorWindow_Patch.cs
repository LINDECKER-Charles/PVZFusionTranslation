using HarmonyLib;
using Il2CppGameLevel.EventNodes;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.Super_Editor.GameLevel.EventNodes
{
    // Level editor: list initial values and per-level number editor, built in code.
    [HarmonyPatch(typeof(EventDataEditorWindow))]
    public static class EventDataEditorWindow_Patch
    {
        [HarmonyPatch(nameof(EventDataEditorWindow.Build))]
        [HarmonyPatch(nameof(EventDataEditorWindow.BuildNumbers))]
        [HarmonyPatch(nameof(EventDataEditorWindow.RefreshRows))]
        [HarmonyPostfix]
        public static void TranslateWindow(EventDataEditorWindow __instance)
        {
            UITextTranslator.TranslateTree(__instance);
        }

        // Edits, page and type changes report in the status line from button and input callbacks; status is the only text they write.
        [HarmonyPatch(nameof(EventDataEditorWindow.Update))]
        [HarmonyPostfix]
        public static void Update(EventDataEditorWindow __instance)
        {
            UITextTranslator.Translate(__instance.status);
        }
    }
}
