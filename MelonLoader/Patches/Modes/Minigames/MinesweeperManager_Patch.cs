using HarmonyLib;
using Il2Cpp;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.Minigames
{
    [HarmonyPatch(typeof(MinesweeperManager))]
    public static class MinesweeperManager_Patch
    {
        // Every frame, the level name labels are replaced by the mine count ("总雷数：{0}，当前已标记：{1}").
        [HarmonyPatch(nameof(MinesweeperManager.Update))]
        [HarmonyPostfix]
        public static void Update()
        {
            InGameUI ui = InGameUI.Instance;
            if (!ui || ui.levelNameText == null) return;

            foreach (var text in ui.levelNameText)
            {
                UITextTranslator.Translate(text);
            }
        }
    }
}
