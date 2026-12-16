using HarmonyLib;
using Il2CppGameLevel.RogueShooting;
using Il2CppTMPro;
using PvZ_Fusion_Translator.AssetStore;
using UnityEngine;

namespace PvZ_Fusion_Translator.Patches.Modes.Odyssey.ShootingAlmanac
{
    [HarmonyPatch(typeof(ShootingAlmanacSelectionHint))]
    public static class ShootingAlmanacSelectionHint_Patch
    {
        [HarmonyPatch(nameof(ShootingAlmanacSelectionHint.Update))]
        [HarmonyPostfix]
        public static void Update(ShootingAlmanacSelectionHint __instance)
        {
            Transform textTransform = __instance.transform.FindChild("Text");
            if (textTransform && textTransform.TryGetComponent<TextMeshProUGUI>(out TextMeshProUGUI text))
            {
                TMP_FontAsset fontAsset = FontStore.LoadTMPFont(Utils.Language.ToString());
                text.text = StringStore.TranslateText(text.text);
                text.font = fontAsset;
            }
        }
    }
}
