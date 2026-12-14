using HarmonyLib;
using PvZ_Fusion_Translator.AssetStore;
using MultipleChoiceMenu = Il2CppNewPVZ.MultipleChoiceMenu;

namespace PvZ_Fusion_Translator.Patches.Modes.NewPVZ
{
    // Level reward picker ("unlock N plants you like").
    [HarmonyPatch(typeof(MultipleChoiceMenu))]
    public static class MultipleChoiceMenu_Patch
    {
        [HarmonyPatch(nameof(MultipleChoiceMenu.Show))]
        [HarmonyPatch(nameof(MultipleChoiceMenu.UpdateConfirm))]
        [HarmonyPatch(nameof(MultipleChoiceMenu.Confirm))]
        [HarmonyPostfix]
        public static void TranslateMenu(MultipleChoiceMenu __instance)
        {
            UITextTranslator.TranslateTree(__instance);
        }
    }
}
