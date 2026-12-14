using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.HoverGarden
{
    // Super Stack (超级叠叠乐) mode. Its interface is rewritten every frame by Update/LateUpdate,
    // and button events run earlier in the same frame, so translating after both catches every change before rendering.
    [HarmonyPatch(typeof(HoverGardenManager))]
    public static class HoverGardenManager_Patch
    {
        [HarmonyPatch(nameof(HoverGardenManager.UpdateHud))]
        [HarmonyPostfix]
        public static void UpdateHud(HoverGardenManager __instance)
        {
            // The status line joins goal, wave, timer and checkpoint pieces; each piece is translated on its own.
            UITextTranslator.TranslateSegments(__instance.hud);
        }

        [HarmonyPatch(nameof(HoverGardenManager.LateUpdate))]
        [HarmonyPostfix]
        public static void LateUpdate(HoverGardenManager __instance)
        {
            UITextTranslator.Translate(__instance.dockHint);
            UITextTranslator.Translate(__instance.upgradeToolLabel);
            UITextTranslator.TranslateTreeEachFrame(__instance.interfaceMenu);

            HoverGardenPanel panel = __instance.panelMenu;
            if (panel && panel.gameObject.activeInHierarchy)
                UITextTranslator.TranslateTreeEachFrame(panel);
        }

        // Exploration cards ("探索\n...", "{0}阳光", "已完成") are seed cards created by InitBoard.CreateCard, outside the menus above.
        [HarmonyPatch(nameof(HoverGardenManager.BuildExplorationCards))]
        [HarmonyPostfix]
        public static void BuildExplorationCards(HoverGardenManager __instance)
        {
            var cards = __instance.explorationCards;
            if (cards == null) return;

            foreach (var entry in cards)
            {
                UITextTranslator.TranslateTree(entry.Value);
            }
        }
    }
}
