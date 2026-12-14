using HarmonyLib;
using Il2Cpp;
using Il2CppTMPro;
using MelonLoader;
using PvZ_Fusion_Translator.AssetStore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace PvZ_Fusion_Translator.Patches.GameObjects
{
    [HarmonyPatch(typeof(LoseMenu))]
    public static class LoseMenu_Patch
    {
        public static void TranslateLoseMenu(BaseMenu __instance)
        {
            if(__instance.TryGetComponent<LoseMenu>(out LoseMenu loseMenu))
            {
                loseMenu.title.text = StringStore.TranslateText(loseMenu.title.text);
            }
        }

        // Start and Update rewrite the title as failure title + "\n<size=85%>本局获得：{0}诸神币" + description when the coins change.
        [HarmonyPatch(nameof(LoseMenu.RefreshGodCoins))]
        [HarmonyPostfix]
        public static void RefreshGodCoins(LoseMenu __instance)
        {
            UITextTranslator.TranslateSegments(__instance.title);
        }
    }
}
