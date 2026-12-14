using HBS.Logging;
using HeraldryPicker.Utils;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace HeraldryPicker
{
    public class Main
    {
        internal static Harmony harmony;
        internal static string ModDir { get; private set; }
        internal static ILog Log { get; private set; }
        internal static ModSettings Settings { get; private set; }

        public class ModSettings
        {
            public bool ShowColorIdsOnSwatches { get; set; } = true;
            public bool ShowHeraldryFilterDropdown { get; set; } = true;
            public string HeraldryFilterGroup { get; set; } = "Default";
            public bool SortHeraldriesByFactionGroup { get; set; } = false;
        }

        public static void Init(string directory, string settingsJSON)
        {
            ModDir = directory;
            Log = Logger.GetLogger("HeraldryPicker", LogLevel.Debug);

            try
            {
                Settings = JsonConvert.DeserializeObject<ModSettings>(settingsJSON) ?? new ModSettings();
                harmony = new Harmony("com.github.AkiraBrahe.HeraldryPicker");
                LoadFilterGroup();
                harmony.PatchAll();
            }
            catch (Exception ex)
            {
                Log.LogException(ex);
            }
        }

        private class HeraldryGroupInfo
        {
            public string Id { get; set; }
            public string Group { get; set; }
        }

        /// <summary>
        /// Loads the heraldry filter groups from the specified JSON file.
        /// </summary>
        public static void LoadFilterGroup()
        {
            if (!Settings.ShowHeraldryFilterDropdown)
            {
                Log.Log("Heraldry filtering is disabled.");
                return;
            }

            string filterGroup = Settings.HeraldryFilterGroup?.Trim();
            if (string.IsNullOrEmpty(filterGroup) || filterGroup.Equals("Default", StringComparison.OrdinalIgnoreCase))
            {
                Log.Log("Default Vanilla/Modded filter selected.");
                SetDefaultFactionGroups();
                return;
            }
            else if (filterGroup.Equals("BEX", StringComparison.OrdinalIgnoreCase))
            {
                Log.Log("BEX filter selected. Heraldries will be grouped by their associated faction.");
            }

            string filterFilePath = Path.Combine(ModDir, "FilterGroups", filterGroup) + ".csv";
            if (!File.Exists(filterFilePath))
            {
                Log.LogError($"Filter group file '{filterGroup}' not found. Falling back to Vanilla/Modded grouping.");
                SetDefaultFactionGroups();
                return;
            }

            try
            {
                var heraldryList = new List<HeraldryGroupInfo>();
                string[] csvLines = File.ReadAllLines(filterFilePath);

                foreach (string line in csvLines.Skip(1))
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    string[] parts = line.Split(',');
                    if (parts.Length >= 2)
                    {
                        string id = $"heraldrydef_{parts[1].Trim().Trim('"')}";
                        string group = parts.Length > 2 ? parts[2].Trim().Trim('"') : string.Empty;
                        heraldryList.Add(new HeraldryGroupInfo { Id = id, Group = group });
                    }
                }

                if (!heraldryList.Any())
                {
                    Log.LogError($"Filter group file '{filterGroup}' contains no mappings. Falling back to Vanilla/Modded grouping.");
                    SetDefaultFactionGroups();
                    return;
                }

                Log.Log($"Custom filter group '{filterGroup}' loaded.");
                var groupMappings = heraldryList.ToDictionary(h => h.Id, h => h.Group, StringComparer.OrdinalIgnoreCase);
                FactionGroupManager.SetGroups(groupMappings);
            }
            catch (Exception ex)
            {
                Log.LogException($"Failed to load or parse filter group '{filterGroup}'. Falling back to Vanilla/Modded grouping.", ex);
                SetDefaultFactionGroups();
            }
        }

        private static void SetDefaultFactionGroups()
        {
            var groupMappings = HeraldryExporter.vanillaHeraldries.ToDictionary(
                id => $"heraldrydef_{id}",
                id => "Vanilla", StringComparer.OrdinalIgnoreCase);
            FactionGroupManager.SetGroups(groupMappings, "Modded");
        }
    }

    /// <summary>
    /// Manages the mapping of heraldry IDs to custom faction groups.
    /// </summary>
    public static class FactionGroupManager
    {
        private static Dictionary<string, string> FactionGroups = [with(StringComparer.OrdinalIgnoreCase)];
        private const string DefaultGroup = "Other";
        private static string UnmappedGroup = DefaultGroup;

        public static bool IsCustomFilterActive =>
            FactionGroups.Values.Append(UnmappedGroup).Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1;

        public static void SetGroups(Dictionary<string, string> groupMappings, string unmappedGroup = DefaultGroup)
        {
            FactionGroups = [with(StringComparer.OrdinalIgnoreCase)];
            UnmappedGroup = string.IsNullOrWhiteSpace(unmappedGroup) ? DefaultGroup : unmappedGroup.Trim();
            foreach (var kvp in groupMappings)
            {
                if (string.IsNullOrEmpty(kvp.Key)) continue;
                FactionGroups[kvp.Key] = !string.IsNullOrWhiteSpace(kvp.Value) ? kvp.Value.Trim() : DefaultGroup;
            }
        }

        public static string GetGroupForHeraldry(string heraldryId) => FactionGroups.TryGetValue(heraldryId, out string group) ? group : UnmappedGroup;
    }
}