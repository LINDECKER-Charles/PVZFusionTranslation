using System.Diagnostics;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;
using Il2CppGameLevel.EventNodes;
using Il2CppTMPro;
using UnityEngine;
using static PvZ_Fusion_Translator.FileLoader;

namespace PvZ_Fusion_Translator
{
	// Source lists for Strings/translation_strings.json and Strings/translation_regexs.json, the two translation files no dump fed.
	// A text the mod translates from another file wherever it shows is left out: its translation goes in that file.
	internal static class StringsDump
	{
		private static readonly string[] PrefabFolders = { "UI/Prefabs", "UI/Cards/Prefab", "Second/UI/Prefabs" };

		private const uint MetadataSanity = 0xFAB11BAF;
		// Header and string literal layout checked on 4.2 (version 31); older versions share it down to 24.
		private const int OldestMetadataVersion = 24;
		private const int NewestMetadataVersion = 31;

		private static readonly Regex Placeholder = new(@"\{\{|\}\}|\{(\d+)(?:,[^}:]*)?(?::[^}]*)?\}", RegexOptions.Compiled);
		private static readonly Regex RegexMetacharacters = new(@"[\\*+?|{}\[\]()^$.]", RegexOptions.Compiled);
		private static readonly char[] Braces = { '{', '}' };
		private static readonly Regex LogTag = new(@"^\[[A-Za-z_][\w.]*\]", RegexOptions.Compiled);
		private static readonly JsonWriterOptions JsonOptions = new() { Indented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

		internal static void Dump()
		{
			try
			{
				Stopwatch watch = Stopwatch.StartNew();
				string dumpDir = GetAssetDir(AssetType.Dumps);
				HashSet<string> listedElsewhere = TranslatedFromOtherFiles(dumpDir);
				SortedDictionary<string, string> strings = new(StringComparer.Ordinal);
				Dictionary<string, string> regexs = new(StringComparer.Ordinal);

				void Add(string text)
				{
					if (string.IsNullOrWhiteSpace(text) || !Utils.CheckForUntranslatedText(text) || LogTag.IsMatch(text) || listedElsewhere.Contains(text)) return;
					if (IsFormatTemplate(text))
					{
						var (pattern, value) = ToRegex(text);
						regexs[pattern] = value;
					}
					else
					{
						strings[text] = text;
					}
				}

				Collect("game code", CodeLiterals, Add);
				Collect("menu prefabs", PrefabTexts, Add);
				Collect("parallel adventure", ParallelAdventureTexts, Add);
				Collect("level creator guide", LevelCreatorHelpTexts, Add);
				Resources.UnloadUnusedAssets();

				WriteJson(Path.Combine(dumpDir, "translation_strings.json"), strings);
				// The mod applies the first regex that matches: the longer the fixed text, the earlier, so ^([^\n]*?)秒$ comes after ^([^\n]*?)阳光/([^\n]*?)秒$.
				WriteJson(Path.Combine(dumpDir, "translation_regexs.json"), regexs.OrderByDescending(entry => Placeholder.Replace(entry.Value, "").Length).ThenBy(entry => entry.Key, StringComparer.Ordinal));
				Log.LogInfo($"Dumped {strings.Count} strings and {regexs.Count} regexs in {watch.ElapsedMilliseconds} ms.");
			}
			catch (Exception e)
			{
				Log.LogError($"translation_strings and translation_regexs were not dumped: {e}");
			}
		}

		// Written by hand to keep the given order: a serialized dictionary has none.
		private static void WriteJson(string path, IEnumerable<KeyValuePair<string, string>> entries)
		{
			using FileStream file = File.Create(path);
			using Utf8JsonWriter writer = new(file, JsonOptions);
			writer.WriteStartObject();
			foreach (var (key, value) in entries) writer.WriteString(key, value);
			writer.WriteEndObject();
		}

		private static void Collect(string source, Func<IEnumerable<string>> texts, Action<string> add)
		{
			int count = 0;
			try
			{
				foreach (string text in texts())
				{
					add(text);
					count++;
				}
			}
			catch (Exception e)
			{
				Log.LogWarning($"Texts of the {source} stopped being dumped after {count}: {e.Message}");
			}
		}

		// Almanac names and tips: the lookup of every text tries them after translation_strings.json. Travel buffs: their menus try
		// travel_buffs.json first. Read from the dumps written before this one; the stale ones (abyss buffs, achievements) are not.
		// A travel buff the shooting almanac also shows is kept: that menu looks it up in translation_strings.json.
		private static HashSet<string> TranslatedFromOtherFiles(string dumpDir)
		{
			HashSet<string> listed = new(StringComparer.Ordinal);
			ReadDump(dumpDir, "LawnStrings.json", root => AddNames(root, "plants", listed));
			ReadDump(dumpDir, "ZombieStrings.json", root => AddNames(root, "zombies", listed));
			ReadDump(dumpDir, "tips_iz.json", root => AddStrings(root, listed));
			ReadDump(dumpDir, "tips_fs.json", root => AddStrings(root, listed));

			HashSet<string> travelBuffs = new(StringComparer.Ordinal);
			HashSet<string> shootingAlmanac = new(StringComparer.Ordinal);
			ReadDump(dumpDir, "travel_buffs.json", root => AddStrings(root, travelBuffs));
			ReadDump(dumpDir, "ShootingAlmanacIndex.json", root => AddStrings(root, shootingAlmanac));
			travelBuffs.ExceptWith(shootingAlmanac);
			listed.UnionWith(travelBuffs);
			return listed;
		}

		private static void ReadDump(string dumpDir, string name, Action<JsonElement> read)
		{
			string path = Path.Combine(dumpDir, name);
			if (!File.Exists(path)) return;
			try
			{
				using JsonDocument document = JsonDocument.Parse(File.ReadAllText(path));
				read(document.RootElement);
			}
			catch (Exception e) when (e is JsonException || e is InvalidOperationException || e is KeyNotFoundException)
			{
				Log.LogWarning($"{name} could not be read, its texts may also be listed in translation_strings.json: {e.Message}");
			}
		}

		private static void AddNames(JsonElement root, string entries, HashSet<string> sink)
		{
			foreach (JsonElement entry in root.GetProperty(entries).EnumerateArray())
				if (entry.TryGetProperty("name", out JsonElement name) && name.ValueKind == JsonValueKind.String)
					sink.Add(name.GetString());
		}

		private static void AddStrings(JsonElement element, HashSet<string> sink)
		{
			switch (element.ValueKind)
			{
				case JsonValueKind.Object:
					foreach (JsonProperty property in element.EnumerateObject())
					{
						sink.Add(property.Name);
						AddStrings(property.Value, sink);
					}
					break;
				case JsonValueKind.Array:
					foreach (JsonElement item in element.EnumerateArray()) AddStrings(item, sink);
					break;
				case JsonValueKind.String:
					string text = element.GetString();
					sink.Add(text);
					foreach (string line in text.Split('\n')) sink.Add(line.Trim());
					break;
			}
		}

		// Every text written in the game's code, the 4.2 menus built in code included: the IL2CPP string literal table.
		private static IEnumerable<string> CodeLiterals()
		{
			byte[] data = File.ReadAllBytes(Path.Combine(Application.dataPath, "il2cpp_data", "Metadata", "global-metadata.dat"));
			int version = BitConverter.ToInt32(data, 4);
			if (BitConverter.ToUInt32(data, 0) != MetadataSanity || version < OldestMetadataVersion || version > NewestMetadataVersion)
			{
				Log.LogWarning($"global-metadata.dat is encrypted or of an unknown version ({version}): the texts of the game's code were not dumped.");
				yield break;
			}

			int literalsOffset = BitConverter.ToInt32(data, 8);
			int literalsSize = BitConverter.ToInt32(data, 12);
			int textOffset = BitConverter.ToInt32(data, 16);
			int textSize = BitConverter.ToInt32(data, 20);
			for (int entry = literalsOffset; entry + 8 <= literalsOffset + literalsSize; entry += 8)
			{
				int length = BitConverter.ToInt32(data, entry);
				int index = BitConverter.ToInt32(data, entry + 4);
				if (length < 0 || index < 0 || index + length > textSize) continue;
				yield return Encoding.UTF8.GetString(data, textOffset + index, length);
			}
		}

		// Texts typed into the menus: they never go through the game's code, so no literal holds them.
		private static IEnumerable<string> PrefabTexts()
		{
			foreach (string folder in PrefabFolders)
				foreach (GameObject prefab in Resources.LoadAll<GameObject>(folder))
					foreach (TMP_Text text in prefab.GetComponentsInChildren<TMP_Text>(true))
						yield return text.text;
		}

		// The parallel-space adventure (NewPVZ assembly) keeps its texts in its own assets.
		private static IEnumerable<string> ParallelAdventureTexts()
		{
			foreach (var plant in Resources.LoadAll<Il2CppNewPVZ.PlantDataAsset>("Second/Data/EntityData/PlantData"))
			{
				yield return plant.displayName;
				yield return plant.almanacDescription;
			}
			foreach (var zombie in Resources.LoadAll<Il2CppNewPVZ.ZombieDataAsset>("Second/Data/EntityData/ZombieData"))
			{
				yield return zombie.displayName;
				yield return zombie.almanacDescription;
			}
			foreach (var plot in Resources.LoadAll<Il2CppNewPVZ.PlotDataAsset>("Plot"))
			{
				if (plot.startPolts != null) foreach (string line in plot.startPolts) yield return line;
				if (plot.endPolts != null) foreach (string line in plot.endPolts) yield return line;
			}
			foreach (TextAsset level in Resources.LoadAll<TextAsset>("Second/Data/Levels"))
				yield return LevelName(level);
		}

		// The level editor guide (EventNodeHelp) reads its pages from this file. Read raw: EventNodeHelp.book may already hold translated texts.
		// A topic page is shown as written, so it is looked up whole. A node field is looked up whole where it is loaded, and line by line once
		// EventNodeHelp.Details has joined it, escaped, to the page headings.
		private static IEnumerable<string> LevelCreatorHelpTexts()
		{
			TextAsset help = Resources.Load<TextAsset>("Data/Help/LevelCreatorHelp");
			if (!help) yield break;

			using JsonDocument document = JsonDocument.Parse(help.text);
			JsonElement root = document.RootElement;
			if (root.ValueKind != JsonValueKind.Object) yield break;

			foreach (JsonElement topic in Items(root, "topics"))
			{
				yield return Text(topic, "title");
				yield return Text(topic, "body");
			}

			foreach (JsonElement node in Items(root, "nodes"))
			{
				yield return Text(node, "type");
				foreach (string name in new[] { "purpose", "usage", "example", "warning" })
				{
					string field = Text(node, name);
					if (string.IsNullOrEmpty(field)) continue;

					yield return field;
					foreach (string line in EventNodeHelp.Escape(field).Split('\n')) yield return line.TrimEnd('\r');
				}
			}
		}

		private static IEnumerable<JsonElement> Items(JsonElement root, string name) =>
			root.TryGetProperty(name, out JsonElement items) && items.ValueKind == JsonValueKind.Array ? items.EnumerateArray() : Enumerable.Empty<JsonElement>();

		private static string Text(JsonElement item, string name) =>
			item.ValueKind == JsonValueKind.Object && item.TryGetProperty(name, out JsonElement value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

		private static string LevelName(TextAsset level)
		{
			try
			{
				using JsonDocument document = JsonDocument.Parse(level.text);
				JsonElement root = document.RootElement;
				return root.ValueKind == JsonValueKind.Object && root.TryGetProperty("name", out JsonElement name) && name.ValueKind == JsonValueKind.String ? name.GetString() : null;
			}
			catch (JsonException)
			{
				Log.LogWarning($"Parallel adventure level '{level.name}' is not JSON, its name was not dumped.");
				return null;
			}
		}

		// A stray brace means the text is not a format string: string.Format would throw on its regex value.
		private static bool IsFormatTemplate(string text) => Placeholder.Matches(text).Any(match => match.Groups[1].Success) && Placeholder.Replace(text, "").IndexOfAny(Braces) < 0;

		// "作战植物已达上限{0}/{1}" gives ^作战植物已达上限([^\n]*?)/([^\n]*?)$ and 作战植物已达上限{0}/{1}, the shape of translation_regexs.json.
		// A group may be empty, as an argument may be. It never spans a line: the mod tests a regex in Singleline mode but extracts its
		// groups without it, and a text where the two disagree throws in string.Format; a multi-line text falls back to its lines instead.
		// The mod numbers the groups by position, so the placeholders are renumbered in the order they appear.
		private static (string pattern, string value) ToRegex(string template)
		{
			StringBuilder pattern = new("^");
			StringBuilder value = new();
			int position = 0;
			int group = 0;
			foreach (Match match in Placeholder.Matches(template))
			{
				string literal = template.Substring(position, match.Index - position);
				pattern.Append(RegexMetacharacters.Replace(literal, @"\$0"));
				value.Append(literal);
				if (match.Groups[1].Success)
				{
					pattern.Append(@"([^\n]*?)");
					value.Append('{').Append(group++).Append('}');
				}
				else
				{
					pattern.Append('\\').Append(match.Value[0]);
					value.Append(match.Value);
				}
				position = match.Index + match.Length;
			}
			string rest = template.Substring(position);
			pattern.Append(RegexMetacharacters.Replace(rest, @"\$0")).Append('$');
			value.Append(rest);
			return (pattern.ToString(), value.ToString());
		}
	}
}
