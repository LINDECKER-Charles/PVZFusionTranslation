using Il2CppTMPro;
using PvZ_Fusion_Translator.Patches.BaseTextObjects;
using PvZ_Fusion_Translator.Patches.Modes.Odyssey.ShootingAlmanac;
using System.Collections.Concurrent;
using System.Text.RegularExpressions;
using UnityEngine;

namespace PvZ_Fusion_Translator.AssetStore
{
	public static class StringStore
	{
		internal static Dictionary<string, string> stringsDict = [];

		public static Dictionary<string, string> translationStringRegex = new();

		public static Dictionary<string, string> translationString = new();

		public static Dictionary<string, string> customLevelStringRegex = new();

		public static Dictionary<string, string> customLevelString = new();

		public static Dictionary<string, string> izLevelTipDictionary = new();

		public static Dictionary<string, string> izTipCollectionString = new();

		public static Dictionary<string, string> fsLevelTipDictionary = new();

		public static Dictionary<string, string> fsTipCollectionString = new();

		public static Dictionary<string, Dictionary<string, string>> godsEvolvedBuffDictionary = new();

		public static Dictionary<string, string> godsEvolvedCollectionString = new();

		public static Dictionary<string, Dictionary<string, string>> patchesStore = new()
		{
			{ "Difficulty", new Dictionary<string, string>
				{
					{ "English" , "Difficulty:" },
					{ "French" , "Difficulté:" },
					{ "Italian" , "Difficoltà:" },
					{ "German" , "Schwierigkeit:" },
					{ "Spanish" , "Dificultad:" },
					{ "Portuguese" , "Dificuldade:" },
					{ "Filipino" , "Ang Hirap:" },
					{ "Vietnamese" , "Độ Khó:" },
					{ "Indonesian" , "Kesulitan:" },
					{ "Russian" , "Сложность:" },
					{ "Japanese" , "困難:" },
					{ "Korean", "난이도:" },
					{ "Javanese" , "Kesulitan:" },
					{ "Polish",  "Trudność:"},
					{ "Hungarian",  "Nehézség:"},
					{ "Arabic",  "صعوبة:"},
					// { "Ukrainian" , "Складність:" },
					// { "Slovak" , "Náročnosť:" },
				}
			},
			{ "Zombies", new Dictionary<string, string>
				{
					{ "English" , "Zombies:" },
					{ "French" , "Les Zombies:" },
					{ "Italian" , "Zombi:" },
					{ "German" , "Zombies:" },
					{ "Spanish" , "Zombis:" },
					{ "Portuguese" , "Zumbis:" },
					{ "Filipino" , "Mga Zombie:" },
					{ "Vietnamese" , "Thây Ma:" },
					{ "Indonesian" , "Zombi:" },
					{ "Russian" , "Зомби:" },
					{ "Japanese" , "ゾンビ:" },
					{ "Korean", "좀비:" },
					{ "Javanese" , "Mayit:" },
					{ "Polish" , "Zombi:" },
					{ "Hungarian" , "Zombik:" },
					{ "Arabic" , "الزومبي:" },
					// { "Ukrainian" , "Зомбі:" },
					// { "Slovak" , "Zombíci:"}
				}
			}

		};

		private const int MaxGroupDepth = 2;

		private static readonly ConcurrentDictionary<(string pattern, RegexOptions options), Regex> regexCache = new();

		private static readonly HashSet<string> badTemplates = new();

		public static Dictionary<string, string> customRegexKeys = new()
		{
			{ "^([\\s\\S]+)\\+([\\S]+)$", "START_UNDISCOVERED" },
			{ "^或 ([\\s\\S]+)\\+([\\S]+)$", "CONT_UNDISCOVERED" }
		};

		internal static void Init()
		{
			FileLoader.LoadStrings();
		}

		internal static void Reload()
		{
			translationString.Clear();
			translationStringRegex.Clear();
			customLevelString.Clear();
			customLevelStringRegex.Clear();
			izLevelTipDictionary.Clear();
			izTipCollectionString.Clear();
			fsLevelTipDictionary.Clear();
			fsTipCollectionString.Clear();
			ShootingAlmanacCatalog_Patch.shootingAlmanacContent = "";
			UITextTranslator.Clear();
			/*godsEvolvedBuffDictionary.Clear();
			godsEvolvedCollectionString.Clear();*/
			InGameText_Patch.currentText = "";
			Utils.RegisterNameIndices();
			FileLoader.LoadStrings();
		}

		public static TextMeshPro TranslateText(TextMeshPro originalTMP, bool isLog = false)
		{
			#if MULTI_LANGUAGE
			string currentLanguage = Utils.Language.ToString();
			TMP_FontAsset fontAsset = FontStore.LoadTMPFont(currentLanguage);
			#else
			TMP_FontAsset fontAsset = FontStore.LoadTMPFont();
			#endif

			string translatedText = TranslateText(originalTMP.text);
			originalTMP.font = fontAsset;
			originalTMP.text = translatedText;

			return originalTMP;
		}

		public static TextMeshProUGUI TranslateText(TextMeshProUGUI originalTMP, bool isLog = false)
		{
			/*var frame = new StackTrace().GetFrame(1);
			var method = frame.GetMethod();
			var className = method.DeclaringType.Name;

			Console.WriteLine($"tmp pro ugui: {className}.{method.Name}");*/

			#if MULTI_LANGUAGE
			string currentLanguage = Utils.Language.ToString();
			TMP_FontAsset fontAsset = FontStore.LoadTMPFont(currentLanguage);
			#else
			TMP_FontAsset fontAsset = FontStore.LoadTMPFont();
			#endif

			string translatedText = TranslateText(originalTMP.text);
			originalTMP.font = fontAsset;
			originalTMP.text = translatedText;

			return originalTMP;
		}

		public static string TranslateText(string originalText, bool isLog = false)
		{
			string text = DoTranslateText(originalText, false);
			string checkText;
			#if DEBUG
			Regex regex = new("\\p{IsCJKUnifiedIdeographs}+");
			Match match = regex.Match(text);

			if(match.Success)
			{
				// Log.LogDebug("Untranslated String: " + match.Value);
				FileLoader.DumpUntranslatedStrings(text);
			}
			#endif
			checkText = text;
			
			return checkText;
		}

        public static string TranslateText(string originalText, string pattern, bool isLog = false)
        {
			if (TestRegex(originalText, pattern))
			{
				if(translationStringRegex.ContainsKey(pattern))
				{
					// Extract dynamic parts from the original text
					var regex = new Regex(pattern);
					var match = regex.Match(originalText);
					int groupCount = match.Groups.Count;

					if (isLog)
						Log.LogDebug("Text found in translationStringRegex {0}: {1}", match, groupCount);

					// List to hold formatted dynamic parts
					List<string> dynamicParts = [];

					// Loop through each group and determine its translation
					for (int i = 1; i < groupCount; i++)
					{
						string groupValue = match.Groups[i].Value;
						string translatedValue = DoTranslateString(groupValue);
						dynamicParts.Add(translatedValue);
					}

					// Format the output string with dynamic parts
					return string.Format(translationStringRegex[pattern], [.. dynamicParts]);
				}
				else if(customRegexKeys.TryGetValue(pattern, out string customKey) && translationStringRegex.TryGetValue(customKey, out string customTemplate))
				{
					// Extract dynamic parts from the original text
					var regex = new Regex(pattern);
					var match = regex.Match(originalText);
					int groupCount = match.Groups.Count;

					if (isLog)
						Log.LogDebug("Text found in translationStringRegex {0}: {1}", match, groupCount);

					// List to hold formatted dynamic parts
					List<string> dynamicParts = [];

					// Loop through each group and determine its translation
					for (int i = 1; i < groupCount; i++)
					{
						string groupValue = match.Groups[i].Value;
						string translatedValue = DoTranslateString(groupValue);
						dynamicParts.Add(translatedValue);
					}

					// Format the output string with dynamic parts
					return string.Format(customTemplate, [.. dynamicParts]);
				}
				else if(customLevelStringRegex.ContainsKey(pattern))
				{
					// Extract dynamic parts from the original text
					var regex = new Regex(pattern);
					var match = regex.Match(originalText);
					int groupCount = match.Groups.Count;

					if (isLog)
						Log.LogDebug("Text found in customLevelStringRegex {0}: {1}", match, groupCount);

					// List to hold formatted dynamic parts
					List<string> dynamicParts = [];

					// Loop through each group and determine its translation
					for (int i = 1; i < groupCount; i++)
					{
						string groupValue = match.Groups[i].Value;
						string translatedValue = customLevelString.ContainsKey(groupValue)
							? customLevelString[groupValue]
							: groupValue;
						dynamicParts.Add(translatedValue);
					}

					// Format the output string with dynamic parts
					return string.Format(customLevelStringRegex[pattern], [.. dynamicParts]);
				}
				else
				{
					return originalText;
				}
			}
			else
			{
				if (isLog)
					Log.LogDebug($"Text '{originalText}' not translated");
				FileLoader.DumpUntranslatedStrings(originalText);
				return originalText;
			}
        }

		public static string DoTranslateString(string originalText, bool isLog = false)
		{
			if (string.IsNullOrEmpty(originalText))
			{
				if (isLog)
					Log.LogError("Text Null or Empty");

				return string.Empty;
			}

			if (translationString.ContainsKey(originalText))
			{
				if (isLog)
					Log.LogDebug($"Text '{originalText} found in translationString");
				return translationString[originalText];
			}

			if(izTipCollectionString.ContainsKey(originalText))
			{
				if(isLog)
				{
					Log.LogDebug($"Text '{originalText}' found in izTipCollectionString");
				}
				return izTipCollectionString[originalText];
			}

			if(fsTipCollectionString.ContainsKey(originalText))
			{
				if(isLog)
				{
					Log.LogDebug($"Text '{originalText}' found in fsTipCollectionString");
				}
				return fsTipCollectionString[originalText];
			}

			if(customLevelString.ContainsKey(originalText))
			{
				if(isLog)
				{
					Log.LogDebug($"Text '{originalText}' found in customLevelString");
				}
				return customLevelString[originalText];
			}

            /*if (godsEvolvedCollectionString.ContainsKey(originalText))
            {
                if (isLog)
                {
                    Log.LogDebug($"Text '{originalText}' found in godsEvolvedCollectionString");
                }
                return godsEvolvedCollectionString[originalText];
            }*/

            if (Utils.plantIndiceString.ContainsKey(originalText))
			{
				if(isLog)
				{
					Log.LogDebug($"Text '{originalText}' found in plantIndiceString");
				}
				return Utils.plantIndiceString[originalText];
			}

			if (Utils.zombieIndiceString.TryGetValue(originalText, out string zombieName))
				return zombieName;

			return originalText;
		}

        public static string DoTranslateText(string originalText, bool isLog = false) => DoTranslateText(originalText, isLog, 0);

		// A value captured by a regex is often a text with its own entry or regex ("查看相关融合（9）" in "查看(...)"):
		// it is translated like a whole text, a bounded number of levels deep so that a regex matching its own capture cannot loop.
		private static string TranslateGroup(string value, int depth)
		{
			string translated = DoTranslateString(value);
			if (translated != value || depth >= MaxGroupDepth || !Utils.CheckForUntranslatedText(value)) return translated;
			return DoTranslateText(value, false, depth + 1);
		}

		// Formats a regex translation; a template using more placeholders than the regex has groups is a data error:
		// it is reported once and the next regex is tried instead of throwing out of the calling patch.
		private static bool TryFormatMatch(string pattern, string template, Match match, Func<string, string> translateGroup, out string result)
		{
			object[] parts = match.Groups.Cast<Group>().Skip(1).Select(group => (object)translateGroup(group.Value)).ToArray();
			try
			{
				result = string.Format(template, parts);
				return true;
			}
			catch (FormatException)
			{
				if (badTemplates.Add(pattern))
					Log.LogError($"Invalid translation template for regex '{pattern}': '{template}'");
				result = null;
				return false;
			}
		}

        private static string DoTranslateText(string originalText, bool isLog, int depth)
		{
			if (string.IsNullOrEmpty(originalText))
			{
				if (isLog)
					Log.LogError("Text Null or Empty");

				return string.Empty;
			}

			if (!Utils.CheckForUntranslatedText(originalText) && !(originalText).Contains("_")) return originalText;

			if (translationString.ContainsKey(originalText))
			{
				if (isLog)
					Log.LogDebug($"Text '{originalText} found in translationString");
				return translationString[originalText];
			}

			if(izTipCollectionString.ContainsKey(originalText))
			{
				if(isLog)
				{
					Log.LogDebug($"Text '{originalText}' found in izTipCollectionString");
				}
				return izTipCollectionString[originalText];
			}

			if(fsTipCollectionString.ContainsKey(originalText))
			{
				if(isLog)
				{
					Log.LogDebug($"Text '{originalText}' found in fsTipCollectionString");
				}
				return fsTipCollectionString[originalText];
			}

			if(customLevelString.ContainsKey(originalText))
			{
				if(isLog)
				{
					Log.LogDebug($"Text '{originalText}' found in customLevelString");
				}
				return customLevelString[originalText];
			}

			if (Utils.plantIndiceString.ContainsKey(originalText))
			{
				if(isLog)
				{
					Log.LogDebug($"Text '{originalText}' found in plantIndiceString");
				}
				return Utils.plantIndiceString[originalText];
			}

			if (Utils.zombieIndiceString.TryGetValue(originalText, out string zombieName))
				return zombieName;

			// Regex-based dynamic translation: the first regex, in file order, whose match succeeds.
			foreach (var entry in translationStringRegex)
			{
				Match match = GetRegex(entry.Key).Match(originalText);
				if (!match.Success) continue;

				if (isLog)
					Log.LogDebug("Text found in translationStringRegex {0}: {1}", match, match.Groups.Count);

				if (TryFormatMatch(entry.Key, entry.Value, match, value => TranslateGroup(value, depth), out string translated))
					return translated;
			}

			foreach (var entry in customLevelStringRegex)
			{
				Match match = GetRegex(entry.Key).Match(originalText);
				if (!match.Success) continue;

				if (isLog)
					Log.LogDebug("Text found in customLevelRegex {0}: {1}", match, match.Groups.Count);

				if (TryFormatMatch(entry.Key, entry.Value, match, value => customLevelString.TryGetValue(value, out string custom) ? custom : value, out string translated))
					return translated;
			}

			if (isLog)
				Log.LogDebug($"Text '{originalText}' not translated");
			// A nested lookup only translates a fragment: the caller reports the text it is part of.
			if (depth == 0 && Utils.CheckForUntranslatedText(originalText))
			{
				FileLoader.DumpUntranslatedStrings(originalText);
			}
			return originalText;
		}

        public static string TranslateColorText(string originalText, bool isLog = false)
        {
            string text = TranslateColorSegments(originalText);
            string checkText;
#if DEBUG
            Regex regex = new("\\p{IsCJKUnifiedIdeographs}+");
            Match match = regex.Match(text);

            if (match.Success)
            {
                // Log.LogDebug("Untranslated String: " + match.Value);
                FileLoader.DumpUntranslatedStrings(text);
            }
#endif
            checkText = text;

            return checkText;
        }

		public static string TranslateColorSegments(string input)
		{
			string result = "";
            string pattern = @"<color=[^>]+>[\s\S]*?(?:<\/color>|$)|(?:<(?!color=)|[^<])+";
            string smallPattern = @"(<color=[^>]+>)(.*?)(</color>)";
            MatchCollection matches = Regex.Matches(input, pattern);

            for (int i = 0; i < matches.Count; i++)
			{
				Match match = matches[i];
				if (Regex.Match(match.Value, smallPattern, RegexOptions.Singleline).Success)
				{
					result += TranslateColorSegment(match.Value);
                }
				else
				{
                    result += DoTranslateText(match.Value);
                }
            }

            return result;
		}

		public static string TranslateColorSegment(string input)
		{
			string result = input;
			string pattern = @"(<color=[^>]+>)(.*?)(</color>)";
			Match match = Regex.Match(input, pattern, RegexOptions.Singleline);
            string translatedText = DoTranslateText(match.Groups[2].Value);
			if(Utils.CheckForUntranslatedText(translatedText))
			{
				FileLoader.DumpUntranslatedStrings(translatedText);
			}
            result = match.Groups[1].Value + translatedText + match.Groups[3].Value;

            return result;
		}
        public static bool TestRegex(string originalText, string pattern, bool singleLine = false)
		{
			RegexOptions options = (singleLine) ? RegexOptions.None : RegexOptions.Singleline;
			return GetRegex(pattern, options).IsMatch(originalText);
        }

		// A lookup that misses walks every regex of the locale (over a thousand): each one is built once and reused,
		// since the static Regex methods only cache the last 15 patterns.
		internal static Regex GetRegex(string pattern, RegexOptions options = RegexOptions.Singleline)
			=> regexCache.GetOrAdd((pattern, options), key => new Regex(key.pattern, key.options));

		private static TextAlignmentOptions TextAnchorToTMPAlignment(TextAnchor anchor)
		{
			return anchor switch
			{
				TextAnchor.UpperLeft => TextAlignmentOptions.TopLeft,
				TextAnchor.UpperCenter => TextAlignmentOptions.Top,
				TextAnchor.UpperRight => TextAlignmentOptions.TopRight,
				TextAnchor.MiddleLeft => TextAlignmentOptions.MidlineLeft,
				TextAnchor.MiddleCenter => TextAlignmentOptions.Center,
				TextAnchor.MiddleRight => TextAlignmentOptions.MidlineRight,
				TextAnchor.LowerLeft => TextAlignmentOptions.BottomLeft,
				TextAnchor.LowerCenter => TextAlignmentOptions.Bottom,
				TextAnchor.LowerRight => TextAlignmentOptions.BottomRight,
				_ => TextAlignmentOptions.Center
			};
		}

		public static TextMeshProUGUI ConvertToTextMeshPro(UnityEngine.UI.Text oldText, TMP_FontAsset fontAsset, bool isLog = false)
		{
			if (oldText == null)
			{
				Log.LogError("UnityEngine.UI.Text component is null.");
				return null;
			}

			if (fontAsset == null)
			{
				Log.LogError("TMP_FontAsset is null. Conversion cannot proceed.");
				return null;
			}

			// Log.LogInfo($"Converting UnityEngine.UI.Text: {oldText.name}");

			GameObject textObject = oldText.gameObject;

			// Preserve text content and settings
			string originalText = oldText.text;
			originalText = TranslateText(originalText, isLog);
			TextAnchor alignment = oldText.alignment;
			Color color = oldText.color;

			// Remove old Text component
			UnityEngine.Object.DestroyImmediate(oldText);

			// Add TextMeshProUGUI component
			TextMeshProUGUI newTMP = textObject.AddComponent<TextMeshProUGUI>();
			if (newTMP == null)
			{
				Log.LogError($"Failed to add TextMeshProUGUI to object: {textObject.name}");
				return null;
			}

			// Configure TextMeshProUGUI
			newTMP.text = originalText;
			newTMP.color = color;
			newTMP.alignment = TextAnchorToTMPAlignment(alignment);
			newTMP.font = fontAsset;

			// Log.LogInfo($"Successfully converted {textObject.name} to TextMeshProUGUI.");

			return newTMP;
		}

		public static void TranslateTextTransform(Transform baseTransform, bool isAutoTextContainer = false, bool isLog = false)
		{
			if (!baseTransform) return;

			#if MULTI_LANGUAGE
			string currentLanguage = Utils.Language.ToString();
			TMP_FontAsset fontAsset = FontStore.LoadTMPFont(currentLanguage);
			#else
			TMP_FontAsset fontAsset = FontStore.LoadTMPFont();
			#endif

			if (fontAsset == null)
			{
				#if MULTI_LANGUAGE
				Log.LogError($"Font for language '{currentLanguage}' not found. Translation aborted.");
				#else
				Log.LogError("Font not found. Translation aborted.");
				#endif
				return;
			}

			// Local function for processing transforms
			void ProcessTextTransform(Transform textTransform)
			{
				if (!textTransform) return;

				// Handle TextMeshPro components
				TextMeshPro textTMP = textTransform.GetComponent<TextMeshPro>();
				if (textTMP)
				{
					textTMP.text = TranslateText(textTMP.text, isLog);
					textTMP.autoSizeTextContainer = isAutoTextContainer;
					textTMP.font = fontAsset;
				}

				TextMeshProUGUI textTMPUGUI = textTransform.GetComponent<TextMeshProUGUI>();
				if (textTMPUGUI)
				{
					textTMPUGUI.text = TranslateText(textTMPUGUI.text, isLog);
					textTMPUGUI.enableAutoSizing = isAutoTextContainer;
					textTMPUGUI.font = fontAsset;
				}

				// Handle UnityEngine.UI.Text components
				UnityEngine.UI.Text textUI = textTransform.GetComponent<UnityEngine.UI.Text>();
				if (textUI)
				{
					ConvertToTextMeshPro(textUI, fontAsset, isLog);
				}
			}

			// Process specific text paths
			ProcessTextTransform(baseTransform.Find("text"));
			ProcessTextTransform(baseTransform.Find("text1"));
			// ProcessTextTransform(baseTransform.Find("text2"));

			Transform shadowTransform = baseTransform.Find("text/shadow");
			if (shadowTransform) ProcessTextTransform(shadowTransform);

			shadowTransform = baseTransform.Find("text1/shadow");
			if (shadowTransform) ProcessTextTransform(shadowTransform);
			
			#if TESTING
			Transform childTransform = baseTransform.GetChild(0);
			if (childTransform) ProcessTextTransform(childTransform);
			#endif
		}

		public static void TranslateTextUI(TextMeshPro textTMP, bool? isAutoTextContainer = null, bool isLog = false)
		{
			string currentLanguage = Utils.Language.ToString();
			if (textTMP)
			{
				textTMP.text = TranslateText(textTMP.text, isLog);
				if (isAutoTextContainer!=null) textTMP.autoSizeTextContainer = isAutoTextContainer.Value;
				textTMP.font = FontStore.LoadTMPFont(currentLanguage);
			}
		}
		public static void TranslateTextUI(TextMeshProUGUI textTMP, bool? isAutoTextContainer = null, bool isLog = false)
		{
			string currentLanguage = Utils.Language.ToString();
			if (textTMP)
			{
				string origText = textTMP.text;

				textTMP.text = TranslateText(origText, isLog) == "" ? origText : TranslateText(origText, isLog);
				if (isAutoTextContainer != null) textTMP.autoSizeTextContainer = isAutoTextContainer.Value;
				if (origText != textTMP.text)
					textTMP.font = FontStore.LoadTMPFont(currentLanguage);
			}
		}

		public static void TranslateTextUI(TMP_InputField TextInput)
		{
			string currentLanguage = Utils.Language.ToString();
			if (TextInput)
			{
				string oriText = TextInput.m_Text;
				TextInput.m_Text = TranslateText(oriText);
				TextInput.m_OriginalText = TranslateText(oriText);
				TextInput.fontAsset = FontStore.LoadTMPFont(currentLanguage);
			}
		}

		// The 4.2 panels build their texts line by line: use an entry or regex spanning the whole text when one exists, otherwise translate each line.
		public static string TranslateMultilineText(string originalText)
		{
			if (string.IsNullOrEmpty(originalText) || !originalText.Contains('\n'))
				return TranslateLine(originalText);

			// TranslateText would also apply a regex matching one line and put that line's translation in place of the whole text.
			string whole = DoTranslateString(originalText);
			if (whole == originalText) whole = TranslateWholeText(originalText);
			if (whole != originalText) return whole;

			string[] lines = originalText.Split('\n');
			for (int i = 0; i < lines.Length; i++)
			{
				string line = lines[i].TrimEnd('\r');
				if (Utils.CheckForUntranslatedText(line))
					lines[i] = TranslateLine(line) + lines[i].Substring(line.Length);
			}
			return string.Join('\n', lines);
		}

		// An exact entry, or a regex whose match spans the whole text. TranslateText also applies a regex matching only a piece and puts
		// that piece's translation in place of the whole text: "(\d+)分" turns a status line ending in "0.2分钟" into "2 $".
		public static string TranslateWholeText(string originalText)
		{
			if (translationString.TryGetValue(originalText, out string translated)) return translated;

			foreach (var entry in translationStringRegex)
			{
				Match match = GetRegex(entry.Key).Match(originalText);
				if (match.Success && match.Index == 0 && match.Length == originalText.Length
					&& TryFormatMatch(entry.Key, entry.Value, match, value => TranslateGroup(value, 0), out string formatted))
					return formatted;
			}
			return originalText;
		}

		private static string TranslateLine(string line)
		{
			string translated = TranslateText(line);
			if (Utils.CheckForUntranslatedText(translated) && line.Contains("<color="))
				translated = TranslateColorText(line);
			return translated;
		}

		public static void LogAll()
		{
			Log.LogInfo("Logging all StringStore entries.");
			Log.LogInfo("Regex Entries: {0}", translationStringRegex.Count);
			Log.LogInfo("String Entries: {0}", translationString.Count);
		}

		public static bool StringFound(string originalText)
		{
			bool res = false;

			res = (translationString.ContainsKey(originalText) ||
				fsTipCollectionString.ContainsKey(originalText) ||
				izTipCollectionString.ContainsKey(originalText) ||
				customLevelString.ContainsKey(originalText));

			return res;
		}
	}
}