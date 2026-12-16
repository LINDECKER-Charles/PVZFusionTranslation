using HarmonyLib;
using Il2CppGameLevel.EventNodes;
using PvZ_Fusion_Translator.AssetStore;

namespace PvZ_Fusion_Translator.Patches.Modes.Super_Editor.GameLevel.EventNodes
{
    // The level creator help (Data/Help/LevelCreatorHelp) is parsed into EventNodeHelp.book on the first Load, and every page of
    // the help window is assembled from its fields: translating them in place covers the guide bodies and all the node sheets.
    // Topic titles stay raw: ShowGuide picks a topic by comparing them with a literal (a node sheet's "节点怎么连接" button), and
    // they are translated where they are displayed, like the node sheet labels added around these fields.
    // Trade-off: the book is translated once, so a language change during the session leaves the guide in the previous language.
    [HarmonyPatch(typeof(EventNodeHelp))]
    public static class EventNodeHelp_Patch
    {
        private static IntPtr translatedBook;

        // Load returns at once when the book exists, but it runs on every Get (each node selected in the editor).
        [HarmonyPatch(nameof(EventNodeHelp.Load))]
        [HarmonyPostfix]
        private static void Load()
        {
            EventNodeHelp.Book book = EventNodeHelp.book;
            if (book == null || book.Pointer == translatedBook) return;
            translatedBook = book.Pointer;

            if (book.topics != null)
            {
                foreach (EventNodeHelp.Topic topic in book.topics)
                {
                    if (topic == null) continue;
                    topic.body = Translate(topic.body);
                }
            }

            if (book.nodes != null)
            {
                foreach (EventNodeHelp.Entry entry in book.nodes)
                {
                    if (entry == null) continue;
                    entry.purpose = Translate(entry.purpose);
                    entry.usage = Translate(entry.usage);
                    entry.example = Translate(entry.example);
                    entry.warning = Translate(entry.warning);
                }
            }
        }

        private static string Translate(string text) => string.IsNullOrEmpty(text) ? text : StringStore.TranslateWholeText(text);
    }
}
