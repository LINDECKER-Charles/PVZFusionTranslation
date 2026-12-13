using Il2CppInterop.Runtime.InteropTypes.Arrays;
using System.Text.RegularExpressions;
using Il2CppTMPro;
using UnityEngine;

namespace PvZ_Fusion_Translator.AssetStore
{
    // Translates text components of the panels 4.2 builds in code. The game keeps rewriting those texts,
    // so each component remembers its last raw text and translation to skip the lookup when nothing changed.
    public static class UITextTranslator
    {
        private const int MaxCachedTexts = 4096;
        private const int TreeRescanFrames = 30;

        private static readonly Dictionary<int, (string raw, string translated)> textCache = new();
        private static readonly Dictionary<int, (int frame, Il2CppArrayBase<TMP_Text> texts)> treeCache = new();
        private static readonly Dictionary<string, string> stringCache = new();
        private static readonly HashSet<string> missedShapes = new();
        private static readonly HashSet<string> missedWholeShapes = new();

        private static readonly string[] Separators = { " · ", "\u3000", "\n" };
        private static readonly Regex SegmentSeparators = new("( · |\u3000|\n)", RegexOptions.Compiled);
        private static readonly Regex Digits = new(@"\d+", RegexOptions.Compiled);

        public static void Translate(TMP_Text text)
        {
            Translate(text, current => Utils.CheckForUntranslatedText(current) ? StringStore.TranslateMultilineText(current) : current);
        }

        // For status lines assembled from independent pieces: a regex matching one piece must not replace the whole line.
        // An entry for the whole line, the shape the strings dump gives its template, is tried first; a regex matching a piece is not.
        public static void TranslateSegments(TMP_Text text)
        {
            Translate(text, current =>
            {
                string whole = TranslateOrSkip(current, StringStore.TranslateWholeText, missedWholeShapes);
                return whole != current ? whole : string.Concat(SegmentSeparators.Split(current).Select(part => IsSeparator(part) ? part : TranslateString(part)));
            });
        }

        private static bool IsSeparator(string part) => Array.IndexOf(Separators, part) >= 0;

        private static void Translate(TMP_Text text, Func<string, string> translate)
        {
            if (!text) return;

            string current = text.text;
            if (string.IsNullOrEmpty(current)) return;

            int id = text.GetInstanceID();
            if (textCache.TryGetValue(id, out var entry))
            {
                if (current == entry.translated) return;
                if (current == entry.raw)
                {
                    Apply(text, entry.translated);
                    return;
                }
            }

            string translated = TranslateOrSkip(current, translate, missedShapes);
            if (textCache.Count >= MaxCachedTexts) textCache.Clear();
            textCache[id] = (current, translated);

            if (translated != current) Apply(text, translated);
        }

        // For menus rebuilt on events: picks up every text, including ones created since the last call.
        public static void TranslateTree(Component root)
        {
            if (!root) return;

            foreach (TMP_Text text in root.GetComponentsInChildren<TMP_Text>(true))
            {
                Translate(text);
            }
        }

        // For panels refreshed every frame: the component list is reused for a few frames instead of being queried each time.
        public static void TranslateTreeEachFrame(Component root)
        {
            if (!root) return;

            int id = root.GetInstanceID();
            int frame = Time.frameCount;
            if (!treeCache.TryGetValue(id, out var entry) || frame - entry.frame >= TreeRescanFrames)
            {
                entry = (frame, root.GetComponentsInChildren<TMP_Text>(true));
                treeCache[id] = entry;
            }

            foreach (TMP_Text text in entry.texts)
            {
                Translate(text);
            }
        }

        // For strings translated before the game displays them (names, titles, story lines): the same names come back
        // on every refresh, and a missed lookup costs a pass over every regex.
        public static string TranslateString(string original)
        {
            if (string.IsNullOrEmpty(original) || !Utils.CheckForUntranslatedText(original)) return original;
            if (stringCache.TryGetValue(original, out string translated)) return translated;

            translated = TranslateOrSkip(original, StringStore.TranslateMultilineText, missedShapes);
            if (stringCache.Count >= MaxCachedTexts) stringCache.Clear();
            stringCache[original] = translated;
            return translated;
        }

        public static void ApplyFont(TMP_Text text)
        {
            if (text && !string.IsNullOrEmpty(text.text) && !Utils.CheckForUntranslatedText(text.text))
                text.font = FontStore.LoadTMPFont(Utils.Language.ToString());
        }

        // Counters ("下波 590秒") give a new string every tick. Once one value of a shape has missed, the others miss too:
        // remembering the shape skips the regex scan and stops the untranslated dump from gaining an entry per tick.
        // Trade-off: an exact entry written for one specific number is not looked up after another number of that shape missed.
        // A lookup nested in another one keeps its own set: the outer one would otherwise skip the text before trying it.
        private static string TranslateOrSkip(string original, Func<string, string> translate, HashSet<string> missed)
        {
            string shape = Digits.Replace(original, "#");
            bool counted = shape != original;
            if (counted && missed.Contains(shape)) return original;

            string translated = translate(original);
            if (counted && translated == original)
            {
                if (missed.Count >= MaxCachedTexts) missed.Clear();
                missed.Add(shape);
            }
            return translated;
        }

        public static void Clear()
        {
            missedShapes.Clear();
            missedWholeShapes.Clear();
            textCache.Clear();
            treeCache.Clear();
            stringCache.Clear();
        }

        private static void Apply(TMP_Text text, string translated)
        {
            text.text = translated;
            text.font = FontStore.LoadTMPFont(Utils.Language.ToString());
        }
    }
}
