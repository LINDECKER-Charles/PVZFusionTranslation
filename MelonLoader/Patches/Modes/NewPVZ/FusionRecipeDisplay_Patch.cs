using HarmonyLib;
using Il2CppNewPVZ;
using PvZ_Fusion_Translator.AssetStore;
using MainPlantType = Il2Cpp.PlantType;
using PlantType = Il2CppNewPVZ.PlantType;

namespace PvZ_Fusion_Translator.Patches.Modes.NewPVZ
{
    [HarmonyPatch(typeof(FusionRecipeDisplay))]
    public static class FusionRecipeDisplay_Patch
    {
        // The parallel adventure renames some plants ("土豆地雷" for "土豆雷") and numbers them its own way,
        // so match its plants to the main almanac by enum name.
        private static readonly Dictionary<string, string> renamedPlants = new()
        {
            ["TwinSunflower"] = nameof(MainPlantType.TwinFlower),
            ["Repeater"] = nameof(MainPlantType.DoubleShooter),
        };

        // Every plant name of the adventure (almanac, fusion list, reward picker) goes through this method,
        // and its callers only display the result.
        // The main almanac name wins: generic entries such as "大嘴花" are translated for other contexts.
        [HarmonyPatch(nameof(FusionRecipeDisplay.GetPlantName))]
        [HarmonyPostfix]
        public static void GetPlantName(PlantType plant, ref string __result)
        {
            string almanacName = TryGetMainPlantType(plant, out MainPlantType mainPlant) ? Utils.GetPlantNameFromAlmanac(mainPlant, removeTags: true) : "";
            __result = string.IsNullOrEmpty(almanacName) ? UITextTranslator.TranslateString(__result) : almanacName;
        }

        private static bool TryGetMainPlantType(PlantType plant, out MainPlantType mainPlant)
        {
            mainPlant = default;
            if (!Enum.IsDefined(plant)) return false;

            string name = plant.ToString();
            if (renamedPlants.TryGetValue(name, out string renamed)) name = renamed;
            return Enum.TryParse(name, true, out mainPlant) && Enum.IsDefined(mainPlant);
        }
    }
}
