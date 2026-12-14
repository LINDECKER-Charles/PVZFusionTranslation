using HarmonyLib;
using Il2Cpp;
using Il2CppTMPro;
using PvZ_Fusion_Translator.AssetStore;
using UnityEngine;

namespace PvZ_Fusion_Translator.Patches.GameObjects
{
    [HarmonyPatch(typeof(Board))]
    public static class Board_Patch
    {
        [HarmonyPatch(nameof(Board.Update))]
        [HarmonyPostfix]
        private static void Update(Board __instance)
        {
            foreach (SpriteRenderer spriteRenderer in __instance.GetComponentsInChildren<SpriteRenderer>())
            {
                if (spriteRenderer.sprite != null)
                {
                    if (TextureStore.spriteDict.ContainsKey(spriteRenderer.sprite.name) && spriteRenderer.drawMode != SpriteDrawMode.Sliced)
                    {
                        spriteRenderer.drawMode = SpriteDrawMode.Sliced;
                    }
                }
            }
        }

        // Points popup ("{0:+0.##}积分"): ShowPointEffect is a coroutine that creates the text, enables it, then writes it.
        [HarmonyPatch(typeof(Board._ShowPointEffect_d__152), nameof(Board._ShowPointEffect_d__152.MoveNext))]
        [HarmonyPostfix]
        private static void ShowPointEffect(Board._ShowPointEffect_d__152 __instance)
        {
            UITextTranslator.Translate(__instance._text_5__3);
        }
    }
}
