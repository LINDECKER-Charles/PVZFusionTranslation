using HarmonyLib;
using Il2CppNewPVZ;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.NewPVZ
{
    // Zombie health labels of the parallel-space adventure, refreshed through Flush whenever a health value changes.
    [HarmonyPatch(typeof(BoardHealthDisplay))]
    public static class BoardHealthDisplay_Patch
    {
        // "HP：{0}/{1}" plus one line per armor ("一类：", "二类："): each line is translated on its own.
        [HarmonyPatch(nameof(BoardHealthDisplay.Refresh))]
        [HarmonyPostfix]
        public static void Refresh(BoardHealthDisplay.Target target)
        {
            if (target != null) UITextTranslator.TranslateSegments(target.ZombieText);
        }
    }
}
