using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.TravelRogue
{
    // Shop, rewards and run management screens of Travel Evolution.
    [HarmonyPatch(typeof(MultipleChoiceMenu3))]
    public static class MultipleChoiceMenu3_Patch
    {
        // Title reads titleLabel.text, and the game compares it to raw titles ("轮间商店", "礼盒：...") to know which screen is open:
        // remember each translated title's raw text so Title keeps returning it.
        private static readonly Dictionary<int, (string raw, string translated)> titles = new();

        [HarmonyPatch(nameof(MultipleChoiceMenu3.Render))]
        [HarmonyPatch(nameof(MultipleChoiceMenu3.SetSummary))]
        [HarmonyPatch(nameof(MultipleChoiceMenu3.SetDescription))]
        [HarmonyPostfix]
        public static void TranslateMenu(MultipleChoiceMenu3 __instance)
        {
            TranslateTitle(__instance);
            UITextTranslator.TranslateTree(__instance);
        }

        [HarmonyPatch(nameof(MultipleChoiceMenu3.Title), MethodType.Getter)]
        [HarmonyPostfix]
        public static void Title(MultipleChoiceMenu3 __instance, ref string __result)
        {
            if (__instance.titleLabel && titles.TryGetValue(__instance.titleLabel.GetInstanceID(), out var title) && __result == title.translated)
                __result = title.raw;
        }

        private static void TranslateTitle(MultipleChoiceMenu3 menu)
        {
            var label = menu.titleLabel;
            if (!label) return;

            string shown = label.text;
            int id = label.GetInstanceID();
            if (string.IsNullOrEmpty(shown) || (titles.TryGetValue(id, out var title) && shown == title.translated)) return;

            string translated = UITextTranslator.TranslateString(shown);
            titles[id] = (shown, translated);
            if (translated != shown)
            {
                label.text = translated;
                UITextTranslator.ApplyFont(label);
            }
        }
    }
}
