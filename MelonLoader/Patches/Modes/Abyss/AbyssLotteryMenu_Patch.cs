using HarmonyLib;
using Il2CppGameLevel.Abyss;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.Abyss
{
    [HarmonyPatch(typeof(AbyssLotteryMenu))]
    public static class AbyssLotteryMenu_Patch
    {
        private static AbyssLotteryMenu openMenu;

        // Tickets, draw buttons and info line, rewritten on open, after each draw and on scene change.
        [HarmonyPatch(nameof(AbyssLotteryMenu.UpdateText))]
        [HarmonyPostfix]
        public static void UpdateText(AbyssLotteryMenu __instance)
        {
            openMenu = __instance;
            UITextTranslator.Translate(__instance.ticketText);
            UITextTranslator.Translate(__instance.infoText);
            UITextTranslator.Translate(__instance.singleText);
            UITextTranslator.Translate(__instance.tengleText);
        }

        // Pool buttons (["√"]<color>scene</color>·<color>quality</color>) are created by BindingButtons, after the first UpdateText in
        // Start, and rewritten on each selection. Not patched: BindingButtons throws natively on a scene without colors ("curse")
        // and ends Start there; a detour on it or on CreateButton would catch that exception and let the game carry on differently.
        // The open menu is translated from Core.OnLateUpdate instead.
        public static void TranslateOpenMenu()
        {
            if (openMenu is null) return;
            if (!openMenu)
            {
                openMenu = null;
                return;
            }
            if (openMenu.gameObject.activeInHierarchy) UITextTranslator.TranslateTreeEachFrame(openMenu);
        }
    }
}
