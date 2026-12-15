using System.Reflection;
using HarmonyLib;
using Il2CppTMPro;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.BaseTextObjects
{
	// SetText(format, float...) writes TMP's character buffer directly and leaves the text property as it was, so a translation
	// written to text afterwards is not what gets rendered (Fruit Ninja combo line, "{0:1}秒" timers). The format is translated
	// instead, by exact entry only: a regex could rewrite its placeholders.
	[HarmonyPatch]
	public static class TMP_Text_Patch
	{
		private static IEnumerable<MethodBase> TargetMethods() =>
			typeof(TMP_Text).GetMethods(BindingFlags.Public | BindingFlags.Instance)
				.Where(method => method.Name == nameof(TMP_Text.SetText))
				.Where(method =>
				{
					ParameterInfo[] parameters = method.GetParameters();
					return parameters.Length > 1 && parameters[0].ParameterType == typeof(string)
						&& parameters.Skip(1).All(parameter => parameter.ParameterType == typeof(float));
				});

		[HarmonyPrefix]
		private static void SetText(ref string sourceText)
		{
			if (!string.IsNullOrEmpty(sourceText) && Utils.CheckForUntranslatedText(sourceText)
				&& StringStore.translationString.TryGetValue(sourceText, out string translated))
				sourceText = translated;
		}
	}
}
