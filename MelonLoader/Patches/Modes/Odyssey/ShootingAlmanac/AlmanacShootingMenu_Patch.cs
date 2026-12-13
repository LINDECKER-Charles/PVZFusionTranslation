using HarmonyLib;
using Il2CppGameLevel.RogueShooting;
using Il2CppTMPro;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.Odyssey.ShootingAlmanac
{
    [HarmonyPatch(typeof(AlmanacShootingMenu))]
    public static class AlmanacShootingMenu_Patch
    {
        public static TMP_FontAsset fontAsset => FontStore.LoadTMPFont(Utils.Language.ToString());

        [HarmonyPatch(nameof(AlmanacShootingMenu.Awake))]
        [HarmonyPatch(nameof(AlmanacShootingMenu.SelectCategory))]
        [HarmonyPatch(nameof(AlmanacShootingMenu.SelectEntry))]
        [HarmonyPatch(nameof(AlmanacShootingMenu.SelectPlant))]
        [HarmonyPatch(nameof(AlmanacShootingMenu.SelectRoot))]
        [HarmonyPatch(nameof(AlmanacShootingMenu.SelectTacticGroup))]
        [HarmonyPatch(nameof(AlmanacShootingMenu.SelectTacticEntry))]
        [HarmonyPostfix]
        public static void TranslateMenu(AlmanacShootingMenu __instance)
        {
            foreach (TextMeshProUGUI text in __instance.GetComponentsInChildren<TextMeshProUGUI>())
            {
                text.font = fontAsset;
                text.text = StringStore.TranslateMultilineText(text.text);
            }
        }

        // Purchase dialog: ShowPurchase refreshes it while it may already be open, and ConfirmPurchase writes its errors
        // or rebuilds the catalog after a purchase.
        [HarmonyPatch(nameof(AlmanacShootingMenu.ShowPurchase))]
        [HarmonyPatch(nameof(AlmanacShootingMenu.ConfirmPurchase))]
        [HarmonyPostfix]
        public static void TranslatePurchase(AlmanacShootingMenu __instance)
        {
            UITextTranslator.TranslateTree(__instance);
        }
    }
}
