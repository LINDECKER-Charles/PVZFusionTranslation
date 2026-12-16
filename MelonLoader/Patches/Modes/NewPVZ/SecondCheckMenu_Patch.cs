using HarmonyLib;
using Il2CppNewPVZ;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.NewPVZ
{
    // Confirmation and notice popups of the parallel-space adventure.
    [HarmonyPatch(typeof(SecondCheckMenu))]
    public static class SecondCheckMenu_Patch
    {
        // "Coming soon" notices.
        [HarmonyPatch(nameof(SecondCheckMenu.Show))]
        [HarmonyPrefix]
        public static void Show(ref string text)
        {
            text = UITextTranslator.TranslateString(text);
        }

        // The quit, restart and standalone-version popups set their title through an inlined SetTitle,
        // so no method runs after it: translate the open popup at the end of the frame, before it is drawn.
        public static void TranslateOpenPopup()
        {
            UIManager manager = GameAPP.UIManager;
            if (manager == null) return;

            SecondCheckMenu popup = manager.Current?.TryCast<SecondCheckMenu>();
            if (popup) UITextTranslator.Translate(popup.title);
        }
    }
}
