using MelonLoader;
using HarmonyLib;
using UnityEngine;
using Il2Cpp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Il2CppTMPro;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.Super_Editor
{
    [HarmonyPatch(typeof(CustomMenu_page3))]
    public static class CustomMenuPage_page3_Patch
    {
        [HarmonyPatch(nameof(CustomMenu_page3.UpdateCardsText))]
        [HarmonyPostfix]
        public static void UpdateCardsText(CustomMenu_page3 __instance)
        {
            string plantName = Utils.GetPlantNameFromAlmanac(__instance.nameText.text);
            __instance.nameText.text = (plantName != "") ? (plantName) : StringStore.TranslateText(__instance.nameText.text);
        }

        [HarmonyPatch(nameof(CustomMenu_page3.UpdateAdvancedInfo))]
        [HarmonyPostfix]
        public static void UpdateAdvancedInfo(CustomMenu_page3 __instance)
        {
            string plantName = Utils.GetPlantNameFromAlmanac(__instance.nameText.text);
            __instance.nameText.text = (plantName != "") ? (plantName) : StringStore.TranslateText(__instance.nameText.text);
        }

        // The "full stats" button (4.2) is added to the advanced panel by code, its label written once the button is active.
        [HarmonyPatch(nameof(CustomMenu_page3.AddFullStatsButton))]
        [HarmonyPostfix]
        public static void AddFullStatsButton(CustomMenu_page3 __instance)
        {
            GameObject container = __instance.advancedContainer;
            if (container) UITextTranslator.TranslateTree(container.transform.Find("完整数值"));
        }
    }
}
