using ASA_Save_Inspector.ObjectModel;
using ASA_Save_Inspector.Pages;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using Windows.ApplicationModel.DataTransfer;
using WinUIEx;

namespace ASA_Save_Inspector
{
    internal static class Utils
    {
        private static Version? _version = null;

        public static readonly string ASILatestVersionUrl = "https://github.com/K07H/ASA-Save-Inspector/releases/latest";
        public static readonly string ASIVersionFileUrl = "https://raw.githubusercontent.com/K07H/ASA-Save-Inspector/refs/heads/main/Version.txt";
        public static readonly string ArkParseArchiveUrl = "https://github.com/K07H/ark-save-parser/archive/refs/heads/main.zip";
        public static readonly string ArkParseVersionFileUrl = "https://github.com/K07H/ark-save-parser/raw/refs/heads/main/ASI_VERSION.txt";

        public static string GetBaseDir() => AppDomain.CurrentDomain.BaseDirectory; //AppContext.BaseDirectory

        public static string GetLocalAppDataDir() => Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        public static string GetDataDir() => Path.Combine(GetLocalAppDataDir(), "Programs", "ASA Save Inspector");
        public static string GetAssetsDir() => Path.Combine(GetBaseDir(), "Assets");
        public static string GetLangDir() => Path.Combine(GetDataDir(), "Languages");
        public static string PythonVenvFolder() => Path.Combine(GetDataDir(), "python_venv");
        public static string ArkParseFolder() => Path.Combine(GetDataDir(), "ark-save-parser-main");
        public static string JsonExportsFolder() => Path.Combine(GetDataDir(), "json_exports");
        public static string ClusterDataExportFolder() => Path.Combine(GetDataDir(), "cluster_data");

        public static string PythonFilePathFromVenv() => Path.Combine(PythonVenvFolder(), "Scripts", "python.exe");
        public static string ActivatePythonVenvFilePath() => Path.Combine(PythonVenvFolder(), "Scripts", "activate.bat");
        public static string DeactivatePythonVenvFilePath() => Path.Combine(PythonVenvFolder(), "Scripts", "deactivate.bat");
        public static string LogsFilePath() => Path.Combine(GetDataDir(), "logs.txt");
        public static string PreviousLogsFilePath() => Path.Combine(GetDataDir(), "logs_previous.txt");
        public static string MapsInfoFilePath() => Path.Combine(GetDataDir(), "maps_info.json");
        public static string SettingsFilePath() => Path.Combine(GetDataDir(), "settings.json");
        public static string CustomBlueprintsFilePath() => Path.Combine(GetDataDir(), "custom_blueprints.json");
        public static string CustomBlueprintsForExportFilePath() => Path.Combine(GetDataDir(), "custom_blueprints_for_export.json");
        public static string PlayerPawnSearchQueriesFilePath() => Path.Combine(GetDataDir(), "pawn_search_queries.json");
        public static string DinoSearchQueriesFilePath() => Path.Combine(GetDataDir(), "dino_search_queries.json");
        public static string StructureSearchQueriesFilePath() => Path.Combine(GetDataDir(), "structure_search_queries.json");
        public static string ItemSearchQueriesFilePath() => Path.Combine(GetDataDir(), "item_search_queries.json");
        public static string PlayerSearchQueriesFilePath() => Path.Combine(GetDataDir(), "player_search_queries.json");
        public static string TribeSearchQueriesFilePath() => Path.Combine(GetDataDir(), "tribe_search_queries.json");
        public static string DinoColumnsPresetsFilePath() => Path.Combine(GetDataDir(), "dino_columns.json");
        public static string DinoColumnsOrderFilePath() => Path.Combine(GetDataDir(), "dino_columns_order.json");
        public static string PlayerPawnColumnsPresetsFilePath() => Path.Combine(GetDataDir(), "pawn_columns.json");
        public static string PlayerPawnColumnsOrderFilePath() => Path.Combine(GetDataDir(), "pawn_columns_order.json");
        public static string StructureColumnsPresetsFilePath() => Path.Combine(GetDataDir(), "structure_columns.json");
        public static string StructureColumnsOrderFilePath() => Path.Combine(GetDataDir(), "structure_columns_order.json");
        public static string ItemColumnsPresetsFilePath() => Path.Combine(GetDataDir(), "item_columns.json");
        public static string ItemColumnsOrderFilePath() => Path.Combine(GetDataDir(), "item_columns_order.json");
        public static string PlayerColumnsPresetsFilePath() => Path.Combine(GetDataDir(), "player_columns.json");
        public static string PlayerColumnsOrderFilePath() => Path.Combine(GetDataDir(), "player_columns_order.json");
        public static string TribeColumnsPresetsFilePath() => Path.Combine(GetDataDir(), "tribe_columns.json");
        public static string TribeColumnsOrderFilePath() => Path.Combine(GetDataDir(), "tribe_columns_order.json");
        public static string ExportProfilesFilePath() => Path.Combine(GetDataDir(), "export_profiles.json");
        public static string ExportPresetsFilePath() => Path.Combine(GetDataDir(), "export_presets.json");
        public static string DontCheckForUpdateFilePath() => Path.Combine(GetDataDir(), "skip_update_check.txt");
        public static string ArkParseVersionFilePath() => Path.Combine(ArkParseFolder(), "ASI_VERSION.txt");
        public static string ArkParseJsonApiFilePath() => Path.Combine(ArkParseFolder(), "src", "arkparse", "api", "json_api.py");
        public static string ArkParseArchiveFilePath() => Path.Combine(GetDataDir(), "ark-save-parser-main.zip");
        public static string AsiExportFastOrigFilePath() => Path.Combine(GetAssetsDir(), "asi_export_fast.py");
        public static string AsiExportFastFilePath() => Path.Combine(GetDataDir(), "asi_export_fast.py");
        public static string AsiExportClusterDataOrigFilePath() => Path.Combine(GetAssetsDir(), "asi_export_cluster_data.py");
        public static string AsiExportClusterDataFilePath() => Path.Combine(GetDataDir(), "asi_export_cluster_data.py");
        public static string PythonVenvSetupFilePath() => Path.Combine(GetDataDir(), "python_venv_setup.bat");
        public static string PythonTestScriptPath() => Path.Combine(GetDataDir(), "python_test.py");
        public static string ArkParseSetupFilePath() => Path.Combine(GetDataDir(), "arkparse_setup.bat");
        public static string ArkParseRunnerFilePath() => Path.Combine(GetDataDir(), "arkparse_runner.bat");
        public static string ArkParseClusterDataRunnerFilePath() => Path.Combine(GetDataDir(), "arkparse_cluster_data_runner.bat");
        public static string ArkParseRequiresReinstallFilePath() => Path.Combine(GetDataDir(), "reinstall_arkparse.txt");

        public static List<ArkMapInfo> _allMaps = new List<ArkMapInfo>()
        {
            new ArkMapInfo() { MapName = "The Island", MinimapFilename = "TheIsland_Minimap_Margin.jpg", Bounds = new MapBounds()
                {
                    OriginMinX = -342900.0,
                    OriginMinY = -342900.0,
                    OriginMinZ = -15000.0,
                    OriginMaxX = 342900.0,
                    OriginMaxY = 342900.0,
                    OriginMaxZ = 54695.0,
                    PlayableMinX = -342900.0,
                    PlayableMinY = -342900.0,
                    PlayableMinZ = -15000.0,
                    PlayableMaxX = 342900.0,
                    PlayableMaxY = 342900.0,
                    PlayableMaxZ = 54695.0
                }
            },
            new ArkMapInfo() { MapName = "Scorched Earth", MinimapFilename = "ScorchedEarth_Minimap_Margin.jpg", Bounds = new MapBounds()
                {
                    OriginMinX = -393650.0,
                    OriginMinY = -393650.0,
                    OriginMinZ = -25515.0,
                    OriginMaxX = 393750.0,
                    OriginMaxY = 393750.0,
                    OriginMaxZ = 66645.0,
                    PlayableMinX = -393650.0,
                    PlayableMinY = -393650.0,
                    PlayableMinZ = -25515.0,
                    PlayableMaxX = 393750.0,
                    PlayableMaxY = 393750.0,
                    PlayableMaxZ = 66645.0
                }
            },
            new ArkMapInfo() { MapName = "The Center", MinimapFilename = "TheCenter_Minimap_Margin.jpg", Bounds = new MapBounds()
                {
                    OriginMinX = -524364.0,
                    OriginMinY = -337215.0,
                    OriginMinZ = -171880.46875,
                    OriginMaxX = 513040.0,
                    OriginMaxY = 700189.0,
                    OriginMaxZ = 101159.6875,
                    PlayableMinX = -524364.0,
                    PlayableMinY = -337215.0,
                    PlayableMinZ = -171880.46875,
                    PlayableMaxX = 513040.0,
                    PlayableMaxY = 700189.0,
                    PlayableMaxZ = 101159.6875
                }
            },
            new ArkMapInfo() { MapName = "Aberration", MinimapFilename = "Aberration_Minimap_Margin.jpg", Bounds = new MapBounds()
                {
                    OriginMinX = -400000.0,
                    OriginMinY = -400000.0,
                    OriginMinZ = -15000.0,
                    OriginMaxX = 400000.0,
                    OriginMaxY = 400000.0,
                    OriginMaxZ = 54695.0,
                    PlayableMinX = -400000.0,
                    PlayableMinY = -400000.0,
                    PlayableMinZ = -15000.0,
                    PlayableMaxX = 400000.0,
                    PlayableMaxY = 400000.0,
                    PlayableMaxZ = 54695.0
                }
            },
            new ArkMapInfo() { MapName = "Extinction", MinimapFilename = "Extinction_Minimap_Margin.jpg", Bounds = new MapBounds()
                {
                    OriginMinX = -342900.0,
                    OriginMinY = -342900.0,
                    OriginMinZ = -15000.0,
                    OriginMaxX = 342900.0,
                    OriginMaxY = 342900.0,
                    OriginMaxZ = 54695.0,
                    PlayableMinX = -342900.0,
                    PlayableMinY = -342900.0,
                    PlayableMinZ = -15000.0,
                    PlayableMaxX = 342900.0,
                    PlayableMaxY = 342900.0,
                    PlayableMaxZ = 54695.0
                }
            },
            new ArkMapInfo() { MapName = "Ragnarok", MinimapFilename = "Ragnarok_Minimap_Margin.jpg", Bounds = new MapBounds()
                {
                    OriginMinX = -655000.0,
                    OriginMinY = -655000.0,
                    OriginMinZ = -655000.0,
                    OriginMaxX = 655000.0,
                    OriginMaxY = 655000.0,
                    OriginMaxZ = 54695.0,
                    PlayableMinX = -655000.0,
                    PlayableMinY = -655000.0,
                    PlayableMinZ = -100000.0,
                    PlayableMaxX = 655000.0,
                    PlayableMaxY = 655000.0,
                    PlayableMaxZ = 655000.0
                }
            },
            new ArkMapInfo() { MapName = "Valguero", MinimapFilename = "Valguero_Minimap_Margin.jpg", Bounds = new MapBounds()
                {
                    OriginMinX = -408000.0,
                    OriginMinY = -408000.0,
                    OriginMinZ = -655000.0,
                    OriginMaxX = 408000.0,
                    OriginMaxY = 408000.0,
                    OriginMaxZ = 54695.0,
                    PlayableMinX = -408000.0,
                    PlayableMinY = -408000.0,
                    PlayableMinZ = -100000.0,
                    PlayableMaxX = 408000.0,
                    PlayableMaxY = 408000.0,
                    PlayableMaxZ = 655000.0
                }
            },
            new ArkMapInfo() { MapName = "Astraeos", MinimapFilename = "Astraeos_Minimap_Margin.jpg", Bounds = new MapBounds()
                {
                    OriginMinX = -800000.0,
                    OriginMinY = -800000.0,
                    OriginMinZ = -15000.0,
                    OriginMaxX = 800000.0,
                    OriginMaxY = 800000.0,
                    OriginMaxZ = 54695.0,
                    PlayableMinX = -800000.0,
                    PlayableMinY = -800000.0,
                    PlayableMinZ = -15000.0,
                    PlayableMaxX = 800000.0,
                    PlayableMaxY = 800000.0,
                    PlayableMaxZ = 54695.0
                }
            },
            new ArkMapInfo() { MapName = "Svartalfheim", MinimapFilename = "Svartalfheim_Minimap_Margin.jpg", Bounds = new MapBounds()
                {
                    OriginMinX = -203250.0,
                    OriginMinY = -203250.0,
                    OriginMinZ = -15000.0,
                    OriginMaxX = 203250.0,
                    OriginMaxY = 203250.0,
                    OriginMaxZ = 54695.0,
                    PlayableMinX = -203250.0,
                    PlayableMinY = -203250.0,
                    PlayableMinZ = -15000.0,
                    PlayableMaxX = 203250.0,
                    PlayableMaxY = 203250.0,
                    PlayableMaxZ = 54695.0
                }
            },
            new ArkMapInfo() { MapName = "Club ARK", MinimapFilename = "ClubArk_Minimap_Margin.jpg", Bounds = new MapBounds()
                {
                    OriginMinX = -12812.0,
                    OriginMinY = -15121.0,
                    OriginMinZ = -12500.0,
                    OriginMaxX = 12078.0,
                    OriginMaxY = 9770.0,
                    OriginMaxZ = 12500.0,
                    PlayableMinX = -10581.0,
                    PlayableMinY = -15121.0,
                    PlayableMinZ = -12500.0,
                    PlayableMaxX = 9847.0,
                    PlayableMaxY = 9770.0,
                    PlayableMaxZ = 12500.0
                }
            },
            new ArkMapInfo() { MapName = "LostColony", MinimapFilename = "LostColony_Minimap_Margin.jpg", Bounds = new MapBounds()
                {
                    OriginMinX = -408000.0,
                    OriginMinY = -408000.0,
                    OriginMinZ = -15000.0,
                    OriginMaxX = 408000.0,
                    OriginMaxY = 408000.0,
                    OriginMaxZ = 54695.0,
                    PlayableMinX = -408000.0,
                    PlayableMinY = -408000.0,
                    PlayableMinZ = -15000.0,
                    PlayableMaxX = 408000.0,
                    PlayableMaxY = 408000.0,
                    PlayableMaxZ = 54695.0
                }
            },
            new ArkMapInfo() { MapName = "Genesis1", SubMapName = "Ocean", MinimapFilename = "Genesis1Ocean_Minimap_Margin.jpg",
                SubMinimaps = new List<ArkMapInfo>()
                {
                    new ArkMapInfo()
                    {
                        MapName = "Genesis1",
                        SubMapName = "Biomes",
                        MinimapFilename = "Genesis1Biomes_Minimap_Margin.jpg",
                        Bounds = new MapBounds()
                        {
                            OriginMinX = -410001.0,
                            OriginMinY = -410000.0,
                            OriginMinZ = -399952.0,
                            OriginMaxX = 409999.0,
                            OriginMaxY = 410000.0,
                            OriginMaxZ = 100048.0,
                            PlayableMinX = -410001.0,
                            PlayableMinY = -410000.0,
                            PlayableMinZ = -399952.0,
                            PlayableMaxX = 409999.0,
                            PlayableMaxY = 410000.0,
                            PlayableMaxZ = 100048.0
                        }
                    }
                }, Bounds = new MapBounds()
                {
                    OriginMinX = -1107501.0,
                    OriginMinY = -1107500.0,
                    OriginMinZ = 129392.0,
                    OriginMaxX = 1107499.0,
                    OriginMaxY = 1107500.0,
                    OriginMaxZ = 404392.0,
                    PlayableMinX = -1107501.0,
                    PlayableMinY = -1107500.0,
                    PlayableMinZ = 129392.0,
                    PlayableMaxX = 1107499.0,
                    PlayableMaxY = 1107500.0,
                    PlayableMaxZ = 404392.0
                }
            },
            new ArkMapInfo() { MapName = "Dragontopia", MinimapFilename = "Dragontopia_Minimap_Margin.jpg", Bounds = new MapBounds()
                {
                    OriginMinX = -1900000.0,
                    OriginMinY = -1900000.0,
                    OriginMinZ = -500000.0,
                    OriginMaxX = 1899999.0,
                    OriginMaxY = 1900000.0,
                    OriginMaxZ = 500000.0,
                    PlayableMinX = -1900000.0,
                    PlayableMinY = -1900000.0,
                    PlayableMinZ = -500000.0,
                    PlayableMaxX = 1899999.0,
                    PlayableMaxY = 1900000.0,
                    PlayableMaxZ = 500000.0
                }
            },
            new ArkMapInfo() { MapName = "Unknown", MinimapFilename = "TheIsland_Minimap_Margin.jpg", Bounds = new MapBounds()
                {
                    OriginMinX = -342900.0,
                    OriginMinY = -342900.0,
                    OriginMinZ = -15000.0,
                    OriginMaxX = 342900.0,
                    OriginMaxY = 342900.0,
                    OriginMaxZ = 54695.0,
                    PlayableMinX = -342900.0,
                    PlayableMinY = -342900.0,
                    PlayableMinZ = -15000.0,
                    PlayableMaxX = 342900.0,
                    PlayableMaxY = 342900.0,
                    PlayableMaxZ = 54695.0
                }
            },
        };

        public static JsonSerializerOptions IndentedJson = new JsonSerializerOptions { WriteIndented = true };

        public static string GetVersionStr()
        {
            if (_version == null)
                _version = typeof(MainWindow).Assembly.GetName().Version;
            if (_version != null)
                return $"{_version.Major.ToString(CultureInfo.InvariantCulture)}.{_version.Minor.ToString(CultureInfo.InvariantCulture)}";
            return "1.0";
        }

        private static readonly object _atomicWriteLock = new object();

        public static void WriteAllTextAtomic(string path, string content)
        {
            lock (_atomicWriteLock)
            {
                string tmpPath = path + ".tmp";
                File.WriteAllText(tmpPath, content, System.Text.Encoding.UTF8);
                File.Move(tmpPath, path, true);
            }
        }

        // Warnings about user files renamed by RenameInvalidUserFile, waiting for the main window to be displayed: (file name, backup file name).
        private static readonly ConcurrentQueue<KeyValuePair<string, string>> _pendingUserFileWarnings = new ConcurrentQueue<KeyValuePair<string, string>>();

        /// <summary>
        /// Renames a user file that cannot be read (ex: invalid JSON after a manual edit of maps_info.json) to "[file].invalid_[date]".
        /// Without this, the next save overwrites it and its content (custom maps, export profiles, presets...) is lost.
        /// Returns the path of the renamed file, or null if it could not be renamed.
        /// </summary>
        public static string? RenameInvalidUserFile(string filePath, Exception? reason)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                    return null;
                string backupPath = $"{filePath}.invalid_{DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture)}";
                int suffix = 1;
                while (File.Exists(backupPath))
                    backupPath = $"{filePath}.invalid_{DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture)}_{(suffix++).ToString(CultureInfo.InvariantCulture)}";
                File.Move(filePath, backupPath);
                Logger.Instance.Log($"File '{filePath}' could not be read{(reason != null ? $" ({reason.Message})" : string.Empty)}. It has been renamed to '{backupPath}' so that it is not overwritten. To restore its content: close ASI, fix the file, then rename it back to '{Path.GetFileName(filePath)}'.", Logger.LogLevel.ERROR);
                _pendingUserFileWarnings.Enqueue(new KeyValuePair<string, string>(Path.GetFileName(filePath), Path.GetFileName(backupPath)));
                ShowPendingUserFileWarnings();
                return backupPath;
            }
            catch (Exception ex)
            {
                Logger.Instance.Log($"Failed to rename invalid file '{filePath}'. Exception=[{ex}]", Logger.LogLevel.ERROR);
                return null;
            }
        }

        /// <summary>Shows the pending warnings about renamed user files (only once the main window exists, otherwise they stay pending).</summary>
        public static void ShowPendingUserFileWarnings()
        {
            if (MainWindow._mainWindow == null)
                return;
            List<string> messages = new List<string>();
            while (_pendingUserFileWarnings.TryDequeue(out KeyValuePair<string, string> warning))
                messages.Add(ASILang.Get("UserFileInvalidRenamed").Replace("#FILENAME#", warning.Key, StringComparison.InvariantCulture).Replace("#BACKUP_FILENAME#", warning.Value, StringComparison.InvariantCulture));
            if (messages.Count > 0)
                MainWindow.ShowToast(string.Join(Environment.NewLine, messages), BackgroundColor.ERROR, 10000);
        }

        public static void EnsureDataFolderExist()
        {
            if (!Directory.Exists(GetDataDir()))
            {
                try { Directory.CreateDirectory(GetDataDir()); }
                catch (Exception ex) { Logger.Instance.Log($"Exception caught in EnsureDataFolderExist. Exception=[{ex}]", Logger.LogLevel.ERROR); }
            }
        }

        public static void EnsureLangFolderExist()
        {
            if (!Directory.Exists(GetLangDir()))
            {
                try { Directory.CreateDirectory(GetLangDir()); }
                catch (Exception ex) { Logger.Instance.Log($"Exception caught in EnsureLangFolderExist. Exception=[{ex}]", Logger.LogLevel.ERROR); }
            }
        }

        public static List<string>? GetPathsFromEnvironmentVariables()
        {
            var envVars = Environment.GetEnvironmentVariables();
            if (envVars != null && envVars.Count > 0)
                foreach (DictionaryEntry envVar in envVars)
                    if (string.Compare("Path", envVar.Key.ToString(), StringComparison.InvariantCultureIgnoreCase) == 0)
                    {
                        if (envVar.Value == null)
                            return null;
                        string? paths = envVar.Value.ToString();
                        if (string.IsNullOrWhiteSpace(paths))
                            return null;
                        return paths.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList();
                    }
            return null;
        }

        public static string? GetShortNameFromItemArchetype(string? itemArchetype)
        {
            if (string.IsNullOrEmpty(itemArchetype))
                return itemArchetype;
            string? shortName = itemArchetype;
            if (!string.IsNullOrEmpty(itemArchetype) && itemArchetype.Contains('.'))
            {
                int stt = itemArchetype.LastIndexOf('.');
                if (stt >= 0)
                {
                    stt += 1;
                    if (itemArchetype.Length > stt)
                    {
                        shortName = itemArchetype.Substring(stt);
                        if (shortName.EndsWith("_C") && shortName.Length > 2)
                            shortName = shortName.Substring(0, shortName.Length - 2);
                    }
                }
            }
            return shortName;
        }

        public static string JoinObjectsToString<T>(IList<T?>? objs)
        {
            string result = string.Empty;
            if (objs != null && objs.Count > 0)
                foreach (var obj in objs)
                    if (obj != null)
                    {
                        if (result.Length > 0)
                            result += ", ";
                        result += obj.ToString();
                    }
            return result;
        }

        public static string? GetPropertyNameFromCleanName(Dictionary<string, string> cleanNames, string? cleanName)
        {
            if (cleanNames == null || cleanNames.Count <= 0 || string.IsNullOrEmpty(cleanName))
                return cleanName;

            // Single pass (previously ContainsValue() + a second loop over the dictionary).
            foreach (var elem in cleanNames)
                if (string.Compare(elem.Value, cleanName, StringComparison.InvariantCulture) == 0)
                    return elem.Key;
            return cleanName;
        }

        public static string? GetPropertyValueForObject(PropertyInfo? prop, object? obj)
        {
            if (prop == null || obj == null)
                return null;

            string? propValue = null;
            try { propValue = prop.GetValue(obj)?.ToString(); }
            catch { return null; }
            // Default null booleans to "False".
            if (propValue == null && string.Compare(prop.PropertyType.ToString(), "System.Nullable`1[System.Boolean]", StringComparison.InvariantCulture) == 0)
                propValue = "False";
            // Check if current type is a List.
            if (propValue != null && propValue.StartsWith("System.Collections.Generic.List`1["))
            {
                try
                {
                    IList<object?>? list = prop.GetValue(obj) as IList<object?>;
                    if (list != null)
                        return JoinObjectsToString(list);
                }
                catch { return propValue; }
            }

            return propValue;
        }

        // Cache of the properties found by GetProperty (it is called for every sorted/filtered element, and GetProperties() allocates a new array at each call).
        private static readonly ConcurrentDictionary<(Type, string), PropertyInfo?> _propertiesCache = new ConcurrentDictionary<(Type, string), PropertyInfo?>();

        public static PropertyInfo? GetProperty([DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicProperties)] Type objType, string? propertyName)
        {
            if (objType == null || string.IsNullOrEmpty(propertyName))
                return null;
            if (_propertiesCache.TryGetValue((objType, propertyName), out PropertyInfo? cached))
                return cached;
            PropertyInfo? found = null;
            var properties = objType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            if (properties != null && properties.Length > 0)
                foreach (var property in properties)
                    if (string.Compare(propertyName, property.Name, StringComparison.InvariantCulture) == 0)
                    {
                        found = property;
                        break;
                    }
            _propertiesCache[(objType, propertyName)] = found;
            return found;
        }

        public static List<string> GetPropertyValues(IEnumerable<object?>? objs, PropertyInfo? property, int maxValues = -1)
        {
            List<string> result = new List<string>();
            if (objs == null || objs.Count() <= 0 || property == null)
                return result;
            int nbOptions = 0;
            foreach (var obj in objs)
                if (obj != null)
                {
                    string? propValue = GetPropertyValueForObject(property, obj);
                    if (propValue != null && !result.Contains(propValue))
                    {
                        result.Add(propValue);
                        ++nbOptions;
                        if (maxValues > 0 && nbOptions >= maxValues)
                            return result;
                    }
                }
            return result;
        }

        public static double Lerp(double a, double b, double t)
        {
            return (1 - t) * a + t * b;
        }

        public static double InvertLerp(double a, double b, double v)
        {
            return (v - a) / (b - a);
        }

        /// <summary>
        /// Returns Key Lat (y) and Value Long (x) as minimap coordinates, based on provided UE coords.
        /// </summary>
        /// <param name="mapBounds">The map bounds</param>
        /// <param name="x">X coord</param>
        /// <param name="y">Y coord</param>
        /// <param name="z">Z coord</param>
        /// <returns>Returns Key Lat (y) and Value Long (x) as minimap coordinates, based on provided UE coords.</returns>
        public static KeyValuePair<double, double> transformToMapCoords(MapBounds mapBounds, double x, double y, double z, double minX = 0.0d, double maxX = 100.0d, double minY = 0.0d, double maxY = 100.0d)
        {
            double yMaxDiff = y - mapBounds.OriginMaxY;
            double xMaxDiff = x - mapBounds.OriginMaxX;

            double originYDiff = mapBounds.OriginMinY - mapBounds.OriginMaxY;
            double originXDiff = mapBounds.OriginMinX - mapBounds.OriginMaxX;

            double latRatio = yMaxDiff / originYDiff;
            double lonRatio = xMaxDiff / originXDiff;

            double lat = Lerp(maxY, minY, latRatio);
            double lon = Lerp(maxX, minX, lonRatio);

            return new KeyValuePair<double, double>(Double.Round(lat, 1), Double.Round(lon, 1));
        }

        /// <summary>
        /// Returns Key X (long) and Value Y (lat) as UE coordinates, based on provided minimap coords.
        /// </summary>
        /// <param name="mapBounds">The map bounds</param>
        /// <param name="lat">Latitude</param>
        /// <param name="lon">Longitude</param>
        /// <returns>Returns Key X (long) and Value Y (lat) as UE coordinates, based on provided minimap coords.</returns>
        public static KeyValuePair<double, double> mapCoordsToTransform(MapBounds mapBounds, double lat, double lon)
        {
            double originYDiff = mapBounds.OriginMinY - mapBounds.OriginMaxY;
            double originXDiff = mapBounds.OriginMinX - mapBounds.OriginMaxX;

            double latRatio = InvertLerp(100.0d, 0.0d, lat);
            double lonRatio = InvertLerp(100.0d, 0.0d, lon);

            double yMaxDiff = latRatio * originYDiff;
            double xMaxDiff = lonRatio * originXDiff;

            double y = yMaxDiff + mapBounds.OriginMaxY;
            double x = xMaxDiff + mapBounds.OriginMaxX;

            return new KeyValuePair<double, double>(x, y);
        }

        public static KeyValuePair<MapBounds, string?>? FindMapBounds(ArkMapInfo mapInfo, double? x, double? y, double? z)
        {
            if (mapInfo == null || x == null || !x.HasValue || y == null || !y.HasValue || z == null || !z.HasValue)
                return null;
            MapBounds? bounds = mapInfo.Bounds;
            string? subMapName = mapInfo.SubMapName;
            if (x.Value < mapInfo.Bounds.OriginMinX || x.Value > mapInfo.Bounds.OriginMaxX ||
                y.Value < mapInfo.Bounds.OriginMinY || y.Value > mapInfo.Bounds.OriginMaxY ||
                z.Value < mapInfo.Bounds.OriginMinZ || z.Value > mapInfo.Bounds.OriginMaxZ)
                if (mapInfo.SubMinimaps != null && mapInfo.SubMinimaps.Count > 0)
                    foreach (ArkMapInfo subMap in mapInfo.SubMinimaps)
                        if (subMap != null && subMap.Bounds != null &&
                            x.Value >= subMap.Bounds.OriginMinX && x.Value <= subMap.Bounds.OriginMaxX &&
                            y.Value >= subMap.Bounds.OriginMinY && y.Value <= subMap.Bounds.OriginMaxY &&
                            z.Value >= subMap.Bounds.OriginMinZ && z.Value <= subMap.Bounds.OriginMaxZ)
                        {
                            subMapName = subMap.SubMapName;
                            bounds = subMap.Bounds;
                            break;
                        }
            return new KeyValuePair<MapBounds, string?>(bounds, subMapName);
        }

        /// <summary>
        /// Returns map GPS coordinates from given transform position, with Key being latitude (Y) and Value being longitude (X).
        /// </summary>
        /// <param name="mapName">The map name</param>
        /// <param name="x">Transform x</param>
        /// <param name="y">Transform y</param>
        /// <param name="z">Transform z</param>
        /// <returns>Returns map GPS coordinates from given transform position, with Key being latitude (Y) and Value being longitude (X).</returns>
        public static Tuple<double, double, string?> GetMapCoords(string? mapName, double? x, double? y, double? z)
        {
            if (x == null || !x.HasValue || y == null || !y.HasValue || z == null || !z.HasValue)
                return new Tuple<double, double, string?>(50.0d, 50.0d, null);

            ArkMapInfo? mapInfo = Utils.GetMapInfoFromName(mapName ?? "Unknown");
            if (mapInfo == null)
                mapInfo = Utils.GetMapInfoFromName("Unknown");
            if (mapInfo != null)
            {
                var bounds = FindMapBounds(mapInfo, x, y, z);
                if (bounds != null && bounds.HasValue)
                {
                    var coords = Utils.transformToMapCoords(bounds.Value.Key, x.Value, y.Value, z.Value);
                    return new Tuple<double, double, string?>(coords.Key, coords.Value, bounds.Value.Value);
                }
            }
            return new Tuple<double, double, string?>(50.0d, 50.0d, null);
        }

        /// <summary>
        /// Returns ASI minimap coords, with Key being Y axis and Value being X axis.
        /// </summary>
        /// <param name="mapName">The name of the map.</param>
        /// <param name="x">X coord</param>
        /// <param name="y">Y coord</param>
        /// <param name="z">Z coord</param>
        /// <returns>Returns ASI minimap coords, with Key being Y axis and Value being X axis.</returns>
        public static Tuple<double, double, string?> GetASIMinimapCoords(string? mapName, double? x, double? y, double? z)
        {
            if (x == null || !x.HasValue || y == null || !y.HasValue || z == null || !z.HasValue)
                return new Tuple<double, double, string?>(50.0d, 50.0d, null);

            ArkMapInfo? mapInfo = Utils.GetMapInfoFromName(mapName ?? "Unknown");
            if (mapInfo == null)
                mapInfo = Utils.GetMapInfoFromName("Unknown");
            if (mapInfo != null)
            {
                var bounds = FindMapBounds(mapInfo, x, y, z);
                if (bounds != null && bounds.HasValue)
                {
                    var pos = Utils.transformToMapCoords(bounds.Value.Key, x.Value, y.Value, z.Value, Minimap.X_MIN, Minimap.X_MAX, Minimap.Y_MIN, Minimap.Y_MAX);
                    return new Tuple<double, double, string?>(Minimap.Y_MAX - pos.Key, pos.Value, bounds.Value.Value);
                }
            }
            return new Tuple<double, double, string?>(50.0d, 50.0d, null);
        }

        /// <summary>
        /// Returns map GPS coordinates from given ASI minimap coords, with Key being latitude (Y) and Value being longitude (X).
        /// </summary>
        /// <param name="x">ASI minimap X coord</param>
        /// <param name="y">ASI minimap Y coord</param>
        /// <returns>Returns map GPS coordinates from given ASI minimap coords, with Key being latitude (Y) and Value being longitude (X).</returns>
        public static KeyValuePair<double, double> GetMapCoordsFromASIMinimapCoords(double? y, double? x)
        {
            if (x == null || !x.HasValue || y == null || !y.HasValue)
                return new KeyValuePair<double, double>(50.0d, 50.0d);

            double actualY = Math.Clamp((((((y.Value - Minimap.MARGIN) / Minimap.Y_MAX) * 100.0d) - 100.0f) * -1.0d), 0.0d, 100.0d);
            double actualX = Math.Clamp((((x.Value - Minimap.MARGIN) / Minimap.X_MAX) * 100.0d), 0.0d, 100.0d);
            return new KeyValuePair<double, double>(actualY, actualX);
        }

        public static void AddToClipboard(string str, bool showToast = true)
        {
            DataPackage dataPackage = new();
            dataPackage.RequestedOperation = DataPackageOperation.Copy;
            dataPackage.SetText(str);
            Clipboard.SetContent(dataPackage);
            if (showToast)
                MainWindow.ShowToast("Copied to clipboard", BackgroundColor.SUCCESS);
        }

        private sealed class LookupIndex<T> where T : class
        {
            private readonly Func<T, string?> _keySelector;
            private readonly object _lock = new object();
            private List<T>? _source = null;
            private Dictionary<string, T> _index = new Dictionary<string, T>(StringComparer.Ordinal);

            public LookupIndex(Func<T, string?> keySelector) => _keySelector = keySelector;

            public T? Find(List<T>? source, string key)
            {
                if (source == null || source.Count <= 0)
                    return null;
                Dictionary<string, T> index;
                lock (_lock)
                {
                    if (!ReferenceEquals(_source, source))
                    {
                        Dictionary<string, T> newIndex = new Dictionary<string, T>(source.Count, StringComparer.Ordinal);
                        foreach (T? obj in source)
                        {
                            if (obj == null)
                                continue;
                            string? objKey = _keySelector(obj);
                            if (!string.IsNullOrEmpty(objKey))
                                newIndex.TryAdd(objKey, obj);
                        }
                        _index = newIndex;
                        _source = source;
                    }
                    index = _index;
                }
                return index.TryGetValue(key, out T? found) ? found : null;
            }
        }

        private static readonly LookupIndex<Item> _itemsByUUID = new LookupIndex<Item>(i => i.UUID);
        private static readonly LookupIndex<PlayerPawn> _playerPawnsByInventoryUUID = new LookupIndex<PlayerPawn>(p => p.InventoryUUID);
        private static readonly LookupIndex<Structure> _structuresByInventoryUUID = new LookupIndex<Structure>(s => s.InventoryUUID);
        private static readonly LookupIndex<Dino> _dinosByInventoryUUID = new LookupIndex<Dino>(d => d.InventoryUUID);

        public static Item? FindItemByUUID(string? uuid)
        {
            if (string.IsNullOrEmpty(uuid))
                return null;
            return _itemsByUUID.Find(SettingsPage._itemsData, uuid);
        }

        public static KeyValuePair<ArkObjectType, object?> FindObjectByInventoryUUID(string? inventoryUUID)
        {
            if (!string.IsNullOrEmpty(inventoryUUID))
            {
                // Same search order as before: player pawns, then structures, then dinos.
                PlayerPawn? pawn = _playerPawnsByInventoryUUID.Find(SettingsPage._playerPawnsData, inventoryUUID);
                if (pawn != null)
                    return new KeyValuePair<ArkObjectType, object?>(ArkObjectType.PLAYER_PAWN, pawn);
                Structure? structure = _structuresByInventoryUUID.Find(SettingsPage._structuresData, inventoryUUID);
                if (structure != null)
                    return new KeyValuePair<ArkObjectType, object?>(ArkObjectType.STRUCTURE, structure);
                Dino? dino = _dinosByInventoryUUID.Find(SettingsPage._dinosData, inventoryUUID);
                if (dino != null)
                    return new KeyValuePair<ArkObjectType, object?>(ArkObjectType.DINO, dino);
            }
            return new KeyValuePair<ArkObjectType, object?>(ArkObjectType.UNKNOWN, null);
        }

        public static T? FindParent<T>(DependencyObject childElement) where T : Control
        {
            DependencyObject currentElement = childElement;
            while (currentElement != null)
            {
                if (currentElement is T matchingElement)
                    return matchingElement;
                currentElement = VisualTreeHelper.GetParent(currentElement);
            }
            return null;
        }

        public static ArkMapInfo? GetMapInfoFromName(string mapName)
        {
            foreach (ArkMapInfo mapInfo in Utils._allMaps)
                if (mapInfo != null && string.Compare(mapName, mapInfo.MapName, StringComparison.InvariantCulture) == 0)
                    return mapInfo;
            return null;
        }

        public static Tuple<double, double, double> GetCryopodCoordsByUUID(string? cryopodUUID)
        {
            if (!string.IsNullOrEmpty(cryopodUUID))
            {
                Item? item = Utils.FindItemByUUID(cryopodUUID);
                if (item != null)
                {
                    var found = Utils.FindObjectByInventoryUUID(item.OwnerInventoryUUID);
                    if (found.Key != ArkObjectType.UNKNOWN && found.Value != null)
                    {
                        if (found.Key == ArkObjectType.PLAYER_PAWN)
                        {
                            PlayerPawn? pp = found.Value as PlayerPawn;
                            if (pp != null)
                                return new Tuple<double, double, double>((pp.ActorTransformX != null && pp.ActorTransformX.HasValue ? pp.ActorTransformX.Value : 0.0d), (pp.ActorTransformY != null && pp.ActorTransformY.HasValue ? pp.ActorTransformY.Value : 0.0d), (pp.ActorTransformZ != null && pp.ActorTransformZ.HasValue ? pp.ActorTransformZ.Value : 0.0d));
                        }
                        if (found.Key == ArkObjectType.DINO)
                        {
                            Dino? d = found.Value as Dino;
                            if (d != null)
                                return new Tuple<double, double, double>((d.ActorTransformX != null && d.ActorTransformX.HasValue ? d.ActorTransformX.Value : 0.0d), (d.ActorTransformY != null && d.ActorTransformY.HasValue ? d.ActorTransformY.Value : 0.0d), (d.ActorTransformZ != null && d.ActorTransformZ.HasValue ? d.ActorTransformZ.Value : 0.0d));
                        }
                        if (found.Key == ArkObjectType.STRUCTURE)
                        {
                            Structure? s = found.Value as Structure;
                            if (s != null)
                                return new Tuple<double, double, double>((s.ActorTransformX != null && s.ActorTransformX.HasValue ? s.ActorTransformX.Value : 0.0d), (s.ActorTransformY != null && s.ActorTransformY.HasValue ? s.ActorTransformY.Value : 0.0d), (s.ActorTransformZ != null && s.ActorTransformZ.HasValue ? s.ActorTransformZ.Value : 0.0d));
                        }
                    }
                }
            }
            return new Tuple<double, double, double>(0.0d, 0.0d, 0.0d);
        }

        public static string? GetSaveFileDateTimeStr() => (SettingsPage._saveFileData?.SaveDateTime != null && SettingsPage._saveFileData.SaveDateTime.HasValue ? SettingsPage._saveFileData.SaveDateTime.Value : DateTime.UnixEpoch).ToString("yyyy-MM-dd HH\\hmm\\mss\\s", CultureInfo.InvariantCulture);

        public static string GetInGameTimeStr()
        {
            if (SettingsPage._saveFileData?.CurrentTime != null && SettingsPage._saveFileData.CurrentTime.HasValue)
            {
                int currTime = Math.Max(0, Convert.ToInt32(Math.Floor(SettingsPage._saveFileData.CurrentTime.Value), CultureInfo.InvariantCulture));
                int hours = Math.Max(0, Convert.ToInt32(Math.Floor((double)currTime / 3600.0d), CultureInfo.InvariantCulture));
                int remaining = (currTime % 3600);
                int minutes = Math.Max(0, Convert.ToInt32(Math.Floor((double)remaining / 60.0d), CultureInfo.InvariantCulture));
                remaining = (remaining % 60);
                int seconds = Math.Max(0, remaining);
                string hoursStr = hours.ToString(CultureInfo.InvariantCulture);
                if (hoursStr.Length < 2)
                    hoursStr = $"0{hoursStr}";
                string minutesStr = minutes.ToString(CultureInfo.InvariantCulture);
                if (minutesStr.Length < 2)
                    minutesStr = $"0{minutesStr}";
                string secondsStr = seconds.ToString(CultureInfo.InvariantCulture);
                if (secondsStr.Length < 2)
                    secondsStr = $"0{secondsStr}";
                return $"{hoursStr}:{minutesStr}:{secondsStr}";
            }
            return "00:00:00";
        }

        public static string GetInGameDateTimeStr() => $"Day {(SettingsPage._saveFileData?.CurrentDay != null && SettingsPage._saveFileData.CurrentDay.HasValue ? SettingsPage._saveFileData.CurrentDay.Value.ToString(CultureInfo.InvariantCulture) : "0")}, {GetInGameTimeStr()}";

        // Tolerance used by "pastOnly": a past event cannot be after the save.
        private const double PAST_ONLY_TOLERANCE_SECONDS = 1.0d;

        /// <summary>Returns the offset (in seconds) between a game time and the save, or null if the game time is not a usable timestamp:
        /// not set, 0 or negative ("never" values used by the game, ex: TimeOfLastFeeding = -1000, TimeOfLastHarvest = -10000), not finite,
        /// or (if pastOnly) after the save, which is impossible for a past event (ex: LastSpoilingTime "24 years after the save").</summary>
        private static double? GetOffsetFromSave(double? gameTime, bool pastOnly)
        {
            if (gameTime == null || !gameTime.HasValue || gameTime.Value <= 0.0d || double.IsNaN(gameTime.Value) || double.IsInfinity(gameTime.Value))
                return null;
            double? saveGameTime = SettingsPage._saveFileData?.GameTime;
            if (saveGameTime == null || !saveGameTime.HasValue)
                return null;
            double offset = gameTime.Value - saveGameTime.Value;
            if (pastOnly && offset > PAST_ONLY_TOLERANCE_SECONDS)
                return null;
            return offset;
        }

        /// <summary>Returns SaveDateTime + offset, or null if SaveDateTime is unknown or if the result is out of the DateTime range.</summary>
        private static DateTime? GetDateTimeFromOffset(double? offset)
        {
            DateTime? saveDateTime = SettingsPage._saveFileData?.SaveDateTime;
            if (offset == null || !offset.HasValue || saveDateTime == null || !saveDateTime.HasValue)
                return null;
            try { return saveDateTime.Value.AddSeconds(offset.Value); }
            catch (ArgumentOutOfRangeException) { return null; } // Absurd value (ex: timestamp from another map): nothing is displayed.
        }

        /// <summary>Converts a game time (timestamp of this map) into a real date.</summary>
        public static DateTime? GetDateTimeFromGameTime(double? gameTime, bool pastOnly = false) => GetDateTimeFromOffset(GetOffsetFromSave(gameTime, pastOnly));

        /// <summary>Converts a duration counted from the save (ex: remaining fuel time) into a real date.</summary>
        public static DateTime? GetDateTimeFromDuration(double? duration)
        {
            if (duration == null || !duration.HasValue || duration.Value < 0.0d || double.IsNaN(duration.Value) || double.IsInfinity(duration.Value))
                return null;
            return GetDateTimeFromOffset(duration.Value);
        }

        private static readonly (long Seconds, string SingularKey, string PluralKey)[] _relativeTimeUnits = new (long, string, string)[]
        {
            (86400L, "RelativeTime_Day", "RelativeTime_Days"),
            (3600L, "RelativeTime_Hour", "RelativeTime_Hours"),
            (60L, "RelativeTime_Minute", "RelativeTime_Minutes"),
            (1L, "RelativeTime_Second", "RelativeTime_Seconds")
        };

        /// <summary>Formats an offset from the save, in seconds ("In 3 minutes", "In 29 minutes and 12 seconds", "2 hours ago", "Now", ...).</summary>
        private static string FormatRelativeOffset(double offset)
        {
            long totalSeconds = (long)Math.Round(Math.Min(Math.Abs(offset), (double)long.MaxValue / 2.0d));
            if (totalSeconds < 1L)
                return ASILang.Get("RelativeTime_Now");

            CultureInfo culture = ASILang.GetCultureInfo();
            List<string> parts = new List<string>(2);
            long remaining = totalSeconds;
            // First non-zero unit, and the next unit if it is not zero.
            for (int i = 0; i < _relativeTimeUnits.Length && parts.Count < 2; i++)
            {
                long value = remaining / _relativeTimeUnits[i].Seconds;
                remaining %= _relativeTimeUnits[i].Seconds;
                if (value <= 0L)
                {
                    if (parts.Count > 0)
                        break; // Only consecutive units ("3 days" instead of "3 days and 5 minutes").
                    continue;
                }
                string key = (value == 1L ? _relativeTimeUnits[i].SingularKey : _relativeTimeUnits[i].PluralKey);
                parts.Add(ASILang.Get(key).Replace("#NB#", value.ToString("N0", culture), StringComparison.InvariantCulture));
            }

            string duration = (parts.Count >= 2
                ? ASILang.Get("RelativeTime_And").Replace("#FIRST#", parts[0], StringComparison.InvariantCulture).Replace("#SECOND#", parts[1], StringComparison.InvariantCulture)
                : parts[0]);
            return ASILang.Get(offset > 0.0d ? "RelativeTime_In" : "RelativeTime_Ago").Replace("#DURATION#", duration, StringComparison.InvariantCulture);
        }

        /// <summary>Returns a game time (timestamp of this map) as an offset relative to the moment of the save (ex: "In 3 minutes", "2 hours ago").
        /// Returns null for values that are not usable timestamps, or if no save is loaded.</summary>
        public static string? GetRelativeTimeStrFromGameTime(double? gameTime, bool pastOnly = false)
        {
            double? offset = GetOffsetFromSave(gameTime, pastOnly);
            return (offset != null && offset.HasValue ? FormatRelativeOffset(offset.Value) : null);
        }

        /// <summary>Returns a duration counted from the save (for example remaining fuel time) as a relative offset.</summary>
        public static string? GetRelativeTimeStrFromDuration(double? duration)
        {
            if (duration == null || !duration.HasValue || duration.Value < 0.0d || double.IsNaN(duration.Value) || double.IsInfinity(duration.Value))
                return null;
            return FormatRelativeOffset(duration.Value);
        }

        /// <summary>True if a game time is too small to be a timestamp of this map: less than one day of game time, while the world is
        /// more than two days old (ex: LastSpoilingTime = 4800 or 60000 on Genesis, which is 2 440 days old). These values are durations
        /// or default values, not dates. On a brand new world (less than two days old), nothing is considered too small.</summary>
        public static bool IsTooSmallToBeGameTime(double? gameTime)
        {
            const double ONE_DAY = 86400.0d;
            double? saveGameTime = SettingsPage._saveFileData?.GameTime;
            return gameTime != null && gameTime.HasValue && gameTime.Value < ONE_DAY &&
                saveGameTime != null && saveGameTime.HasValue && saveGameTime.Value >= 2.0d * ONE_DAY;
        }

        #region LEGACY MIGRATION

        // LEGACY MIGRATION - added in November 2026 (ASI v4.1).
        // The time properties "...Readable" (and the misspelled "BabyNextCuddleTimeReadble") were renamed "..._AbsoluteTimeApprox".
        // Users files can still contain the old names: columns presets (*_columns.json), columns order (*_columns_order.json)
        // and saved search queries (*_search_queries.json).
        // The old names are converted when these files are loaded, and the files are written with the new names at their next save.
        // THIS CODE CAN BE REMOVED IN THE FUTURE, once every user's data has been migrated: for example in one year, around November 2027.

        private static readonly object _legacyPropertyNamesLock = new object();
        private static Dictionary<string, string>? _legacyPropertyNames = null;

        private static Dictionary<string, string> BuildLegacyPropertyNames()
        {
            const string absoluteTimeSuffix = "_AbsoluteTimeApprox";
            const string relativeTimeSuffix = "_ExactRelativeTime";
            Dictionary<string, string> result = new Dictionary<string, string>(StringComparer.Ordinal);
            PropertyInfo[][] allProperties = new PropertyInfo[][]
            {
                typeof(ASA_Save_Inspector.ObjectModel.Dino).GetProperties(BindingFlags.Public | BindingFlags.Instance),
                typeof(ASA_Save_Inspector.ObjectModel.Item).GetProperties(BindingFlags.Public | BindingFlags.Instance),
                typeof(ASA_Save_Inspector.ObjectModel.Structure).GetProperties(BindingFlags.Public | BindingFlags.Instance),
                typeof(ASA_Save_Inspector.ObjectModel.PlayerPawn).GetProperties(BindingFlags.Public | BindingFlags.Instance),
                typeof(ASA_Save_Inspector.ObjectModel.Player).GetProperties(BindingFlags.Public | BindingFlags.Instance),
                typeof(ASA_Save_Inspector.ObjectModel.Tribe).GetProperties(BindingFlags.Public | BindingFlags.Instance)
            };
            foreach (PropertyInfo[] properties in allProperties)
                foreach (PropertyInfo prop in properties)
                {
                    string name = prop.Name;
                    if (name.EndsWith(absoluteTimeSuffix, StringComparison.Ordinal))
                    {
                        string baseName = name.Substring(0, name.Length - absoluteTimeSuffix.Length);
                        result[baseName + "Readable"] = name;
                    }
                    else if (name.EndsWith(relativeTimeSuffix, StringComparison.Ordinal))
                        result[name.Substring(0, name.Length - relativeTimeSuffix.Length) + "Relative"] = name;
                }
            result["BabyNextCuddleTimeReadble"] = "BabyNextCuddleTime_AbsoluteTimeApprox"; // Misspelled old name.
            return result;
        }

        /// <summary>LEGACY MIGRATION (can be removed in the future, see the comment above): returns the new name of a renamed time
        /// property (for example "LastTimeShearedReadable" -> "LastTimeSheared_AbsoluteTimeApprox"), or the given name if it was not renamed.</summary>
        public static string? MigrateLegacyPropertyName(string? name)
        {
            if (string.IsNullOrEmpty(name))
                return name;
            Dictionary<string, string>? legacyNames;
            lock (_legacyPropertyNamesLock)
            {
                if (_legacyPropertyNames == null)
                    _legacyPropertyNames = BuildLegacyPropertyNames();
                legacyNames = _legacyPropertyNames;
            }
            return (legacyNames.TryGetValue(name, out string? newName) ? newName : name);
        }

        #endregion

        public static void ClearAllPagesFilters()
        {
            PlayerPawnsPage.ClearPageFilters();
            DinosPage.ClearPageFilters();
            StructuresPage.ClearPageFilters();
            ItemsPage.ClearPageFilters();
            // Quick search fields (see DataPageBase).
            PlayerPawnsPage.ClearQuickSearch();
            DinosPage.ClearQuickSearch();
            StructuresPage.ClearQuickSearch();
            ItemsPage.ClearQuickSearch();
            PlayersPage.ClearQuickSearch();
            TribesPage.ClearQuickSearch();
        }

        public static string BytesSizeToReadableString(double size)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            int order = 0;
            while (size >= 1024.0d && order < sizes.Length - 1)
            {
                order++;
                size = size / 1024.0d;
            }
            return String.Format(CultureInfo.InvariantCulture, "{0:0.##} {1}", size, sizes[order]);
        }

        public static double GetDirectorySize(string path)
        {
            string[] files = Directory.GetFiles(path, "*.*", SearchOption.AllDirectories);
            double totalSize = 0.0d;
            int nbIgnored = 0;
            foreach (string name in files)
                try
                {
                    if (File.Exists(name))
                    {
                        FileInfo info = new FileInfo(name);
                        totalSize += Convert.ToDouble(info.Length);
                    }
                }
                catch { ++nbIgnored; } // Ex: file deleted or locked while computing the size.
            if (nbIgnored > 0)
                Logger.Instance.Log($"{nbIgnored.ToString(CultureInfo.InvariantCulture)} file(s) ignored while computing the size of folder '{path}'.", Logger.LogLevel.WARNING);
            return totalSize;
        }

        public static void FireAndForget(this System.Threading.Tasks.Task? task, string context)
        {
            if (task == null)
                return;
            task.ContinueWith(t => Logger.Instance.Log($"Exception caught in {context}. Exception=[{t.Exception}]", Logger.LogLevel.ERROR),
                System.Threading.CancellationToken.None,
                System.Threading.Tasks.TaskContinuationOptions.OnlyOnFaulted | System.Threading.Tasks.TaskContinuationOptions.ExecuteSynchronously,
                System.Threading.Tasks.TaskScheduler.Default);
        }

        /// <summary>Logs (short warning) an exception that is caught and ignored on purpose, because the operation is optional (ex: deleting a temporary file).</summary>
        public static void LogIgnoredException(string context, Exception ex) => Logger.Instance.Log($"Ignored exception in {context}: {ex.GetType().Name}: {ex.Message}", Logger.LogLevel.WARNING);

        public static bool IsDarkTheme() => (SettingsPage._darkTheme != null && SettingsPage._darkTheme.HasValue && !SettingsPage._darkTheme.Value ? false : true);

        public static readonly Brush _greenNotificationBackground = new SolidColorBrush(Colors.DarkGreen);
        public static readonly Brush _orangeNotificationBackground = new SolidColorBrush(Colors.DarkOrange);
        public static readonly Brush _redNotificationBackground = new SolidColorBrush(Colors.DarkRed);
        public static readonly Brush _grayNotificationBackground = new SolidColorBrush(Colors.DarkGray);
        public static readonly Brush _darkBlueForeground = new SolidColorBrush(Colors.Blue);
        public static readonly Brush _lightBlueForeground = new SolidColorBrush(Colors.CornflowerBlue);
        public static readonly Brush _darkGreenForeground = new SolidColorBrush(Colors.DarkGreen);
        public static readonly Brush _lightGreenForeground = new SolidColorBrush(Colors.Green);
        public static Brush BlueForeground() => Utils.IsDarkTheme() ? _lightBlueForeground : _darkBlueForeground;
        public static Brush GreenForeground() => Utils.IsDarkTheme() ? _lightGreenForeground : _darkGreenForeground;

        public static string GetSearchOperatorAsString(SearchOperator op)
        {
            if (op == SearchOperator.NOT_MATCHING)
                return ASILang.Get("FilterType_NotMatching");
            else if (op == SearchOperator.EQUALS)
                return ASILang.Get("FilterType_Equals");
            else if (op == SearchOperator.NOT_EQUALS)
                return ASILang.Get("FilterType_NotEquals");
            else if (op == SearchOperator.STARTING_WITH)
                return ASILang.Get("FilterType_StartingWith");
            else if (op == SearchOperator.ENDING_WITH)
                return ASILang.Get("FilterType_EndingWith");
            else if (op == SearchOperator.CONTAINING)
                return ASILang.Get("FilterType_Containing");
            else if (op == SearchOperator.NOT_CONTAINING)
                return ASILang.Get("FilterType_NotContaining");
            else if (op == SearchOperator.LOWER_THAN)
                return ASILang.Get("FilterType_LowerThan");
            else if (op == SearchOperator.GREATER_THAN)
                return ASILang.Get("FilterType_GreaterThan");
            else
                return ASILang.Get("FilterType_Matching");
        }

        public static SearchOperator GetSearchOperatorFromString(string? str)
        {
            if (string.IsNullOrWhiteSpace(str))
                return SearchOperator.MATCHING;

            if (string.Compare(str, ASILang.Get("FilterType_NotMatching"), StringComparison.InvariantCulture) == 0)
                return SearchOperator.NOT_MATCHING;
            else if (string.Compare(str, ASILang.Get("FilterType_Equals"), StringComparison.InvariantCulture) == 0)
                return SearchOperator.EQUALS;
            else if (string.Compare(str, ASILang.Get("FilterType_NotEquals"), StringComparison.InvariantCulture) == 0)
                return SearchOperator.NOT_EQUALS;
            else if (string.Compare(str, ASILang.Get("FilterType_StartingWith"), StringComparison.InvariantCulture) == 0)
                return SearchOperator.STARTING_WITH;
            else if (string.Compare(str, ASILang.Get("FilterType_EndingWith"), StringComparison.InvariantCulture) == 0)
                return SearchOperator.ENDING_WITH;
            else if (string.Compare(str, ASILang.Get("FilterType_Containing"), StringComparison.InvariantCulture) == 0)
                return SearchOperator.CONTAINING;
            else if (string.Compare(str, ASILang.Get("FilterType_NotContaining"), StringComparison.InvariantCulture) == 0)
                return SearchOperator.NOT_CONTAINING;
            else if (string.Compare(str, ASILang.Get("FilterType_LowerThan"), StringComparison.InvariantCulture) == 0)
                return SearchOperator.LOWER_THAN;
            else if (string.Compare(str, ASILang.Get("FilterType_GreaterThan"), StringComparison.InvariantCulture) == 0)
                return SearchOperator.GREATER_THAN;
            else
                return SearchOperator.MATCHING;
        }

        private static SearchOperator GetOperatorFromSelectionChanged(SelectionChangedEventArgs e)
        {
            if (e != null && e.AddedItems != null && e.AddedItems.Count > 0)
            {
                string? selected = e.AddedItems[0] as string;
                if (selected != null)
                    return Utils.GetSearchOperatorFromString(selected);
            }
            return SearchOperator.MATCHING;
        }

        private static LogicalOperator GetLogicalOperatorFromSelectionChanged(SelectionChangedEventArgs e)
        {
            if (e != null && e.AddedItems != null && e.AddedItems.Count > 0)
            {
                string? selected = e.AddedItems[0] as string;
                if (selected != null)
                {
                    if (string.Compare(selected, ASILang.Get("OperatorOR"), StringComparison.InvariantCulture) == 0)
                        return LogicalOperator.OR;
                    else
                        return LogicalOperator.AND;
                }
            }
            return LogicalOperator.AND;
        }

        private static string GetDropdownValueFromSelectionChanged(SelectionChangedEventArgs e)
        {
            if (e != null && e.AddedItems != null && e.AddedItems.Count > 0)
            {
                string? selected = e.AddedItems[0] as string;
                if (selected != null)
                    return selected;
            }
            return string.Empty;
        }

        public static void FormatQuery(ref StackPanel mainSp, SearchQuery? query, bool isEditable, bool isBuilderWindow, SearchType searchType, Type searchObjType)
        {
            mainSp.Children.Clear();

            if (query == null || query.Parts == null || query.Parts.Count <= 0)
                return;

            int currentGroup = 0;

            Dictionary<string, string> allProperties = new Dictionary<string, string>();
            if (searchObjType != null)
            {
                PropertyInfo[]? properties = searchObjType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
                if (properties != null && properties.Count() > 0)
                {
                    foreach (var p in properties)
                    {
                        if (!string.IsNullOrEmpty(p.Name))
                        {
                            string? cleanName = SearchBuilder.GetCleanNameFromPropName(searchType, p.Name);
                            if (!string.IsNullOrEmpty(cleanName))
                                allProperties[cleanName] = p.Name;
                        }
                    }
                }
            }

            TextBlock? tb0 = new TextBlock()
            {
                FontSize = 14.0d,
                TextWrapping = TextWrapping.Wrap,
                Text = ASILang.Get("FilterBy"),
                VerticalAlignment = VerticalAlignment.Center,
                HorizontalAlignment = HorizontalAlignment.Left,
                Margin = new Thickness(5.0d, 0.0d, 0.0d, 0.0d)
            };
            mainSp.Children.Add(tb0);
            for (int i = 0; i < query.Parts.Count; i++)
                if (query.Parts[i] != null)
                {
                    Grid grd = new Grid();
                    grd.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });
                    grd.ColumnDefinitions.Add(new ColumnDefinition());
                    StackPanel sp = new StackPanel() { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Top, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(5.0d, 5.0d, 0.0d, 0.0d) };
                    StackPanel spPad = new StackPanel() { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Top, HorizontalAlignment = HorizontalAlignment.Left };
                    int j = 0;
                    while (j < currentGroup)
                    {
                        TextBlock padBlock = new TextBlock()
                        {
                            FontSize = 14.0d,
                            TextWrapping = TextWrapping.Wrap,
                            Text = "",
                            VerticalAlignment = VerticalAlignment.Center,
                            HorizontalAlignment = HorizontalAlignment.Right,
                            TextAlignment = TextAlignment.Right,
                            Width = 40.0d
                        };
                        spPad.Children.Add(padBlock);
                        ++j;
                    }
                    while (j < query.Parts[i].Group)
                    {
                        TextBlock padBlockGroup = new TextBlock()
                        {
                            FontSize = 14.0d,
                            TextWrapping = TextWrapping.Wrap,
                            Text = "(",
                            VerticalAlignment = VerticalAlignment.Center,
                            HorizontalAlignment = HorizontalAlignment.Right,
                            TextAlignment = TextAlignment.Right,
                            Width = 40.0d,
                            Margin = new Thickness(0.0d, 6.0d, 0.0d, 0.0d)
                        };
                        spPad.Children.Add(padBlockGroup);
                        ++j;
                        ++currentGroup;
                    }
                    TextBlock tb1 = new TextBlock()
                    {
                        FontSize = 14.0d,
                        TextWrapping = TextWrapping.Wrap,
                        Text = query.Parts[i].PropertyCleanName,
                        Foreground = Utils.GreenForeground(),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Left,
                        Margin = new Thickness(5.0d, 0.0d, 0.0d, 0.0d)
                    };

                    ComboBox? cbb2 = null;
                    TextBlock? tb2 = null;
                    if (isEditable)
                    {
                        cbb2 = new ComboBox()
                        {
                            FontSize = 14.0d,
                            Foreground = Utils.BlueForeground(),
                            VerticalAlignment = VerticalAlignment.Center,
                            HorizontalAlignment = HorizontalAlignment.Left,
                            Margin = new Thickness(5.0d, 0.0d, 0.0d, 0.0d),
                            Tag = i
                        };
                        cbb2.Items.Add(ASILang.Get("FilterType_Matching"));
                        cbb2.Items.Add(ASILang.Get("FilterType_NotMatching"));
                        cbb2.Items.Add(ASILang.Get("FilterType_Equals"));
                        cbb2.Items.Add(ASILang.Get("FilterType_NotEquals"));
                        cbb2.Items.Add(ASILang.Get("FilterType_StartingWith"));
                        cbb2.Items.Add(ASILang.Get("FilterType_EndingWith"));
                        cbb2.Items.Add(ASILang.Get("FilterType_Containing"));
                        cbb2.Items.Add(ASILang.Get("FilterType_NotContaining"));
                        cbb2.Items.Add(ASILang.Get("FilterType_LowerThan"));
                        cbb2.Items.Add(ASILang.Get("FilterType_GreaterThan"));
                        if (query.Parts[i].Operator == SearchOperator.NOT_MATCHING)
                            cbb2.SelectedIndex = 1;
                        else if (query.Parts[i].Operator == SearchOperator.EQUALS)
                            cbb2.SelectedIndex = 2;
                        else if (query.Parts[i].Operator == SearchOperator.NOT_EQUALS)
                            cbb2.SelectedIndex = 3;
                        else if (query.Parts[i].Operator == SearchOperator.STARTING_WITH)
                            cbb2.SelectedIndex = 4;
                        else if (query.Parts[i].Operator == SearchOperator.ENDING_WITH)
                            cbb2.SelectedIndex = 5;
                        else if (query.Parts[i].Operator == SearchOperator.CONTAINING)
                            cbb2.SelectedIndex = 6;
                        else if (query.Parts[i].Operator == SearchOperator.NOT_CONTAINING)
                            cbb2.SelectedIndex = 7;
                        else if (query.Parts[i].Operator == SearchOperator.LOWER_THAN)
                            cbb2.SelectedIndex = 8;
                        else if (query.Parts[i].Operator == SearchOperator.GREATER_THAN)
                            cbb2.SelectedIndex = 9;
                        else // if (query.Parts[i].Operator == SearchOperator.MATCHING)
                            cbb2.SelectedIndex = 0;
                        cbb2.SelectionChanged += (o, e) =>
                        {
                            ComboBox? cbb = o as ComboBox;
                            if (cbb != null)
                            {
                                int partId = (int)cbb.Tag;
                                SearchOperator newSearchOperator = GetOperatorFromSelectionChanged(e);
                                if (isBuilderWindow)
                                {
                                    if (SearchBuilder._searchBuilder != null)
                                        SearchBuilder._searchBuilder.ModifyQuerySearchOperator(partId, newSearchOperator);
                                }
                                else // Edit window
                                {
                                    if (EditSearchQuery._editSearchQuery != null)
                                        EditSearchQuery._editSearchQuery.ModifyQuerySearchOperator(partId, newSearchOperator);
                                }
                            }
                        };
                    }
                    else
                    {
                        tb2 = new TextBlock()
                        {
                            FontSize = 14.0d,
                            TextWrapping = TextWrapping.Wrap,
                            Text = Utils.GetSearchOperatorAsString(query.Parts[i].Operator),
                            Foreground = Utils.BlueForeground(),
                            VerticalAlignment = VerticalAlignment.Center,
                            HorizontalAlignment = HorizontalAlignment.Left,
                            Margin = new Thickness(5.0d, 0.0d, 0.0d, 0.0d)
                        };
                    }

                    ComboBox? cbb3 = null;
                    TextBox? tb3_a = null;
                    TextBlock? tb3_b = null;
                    if (isEditable)
                    {
                        bool addAsTextBox = true;
                        if (searchObjType != null && (query.Parts[i].Operator == SearchOperator.MATCHING || query.Parts[i].Operator == SearchOperator.NOT_MATCHING))
                        {
                            string? cleanPropertyName = query.Parts[i].PropertyCleanName;
                            if (!string.IsNullOrEmpty(cleanPropertyName) && allProperties.ContainsKey(cleanPropertyName))
                            {
                                PropertyInfo? property = Utils.GetProperty(searchObjType, allProperties[cleanPropertyName]);
                                if (property != null)
                                {
                                    List<string> propertyValues = Utils.GetPropertyValues(SearchBuilder.GetData(searchType), property, SearchBuilder.MAX_PROPERTY_VALUES);
                                    if (propertyValues.Count > 0)
                                    {
                                        addAsTextBox = false;

                                        cbb3 = new ComboBox()
                                        {
                                            FontSize = 14.0d,
                                            VerticalAlignment = VerticalAlignment.Center,
                                            HorizontalAlignment = HorizontalAlignment.Left,
                                            Margin = new Thickness(5.0d, 0.0d, 0.0d, 0.0d),
                                            Tag = i
                                        };

                                        propertyValues.Sort();
                                        int cbb3Index = 0;
                                        bool foundValue = false;
                                        foreach (string val in propertyValues)
                                            if (!string.IsNullOrEmpty(val))
                                            {
                                                cbb3.Items.Add(val);
                                                if (!foundValue && string.Compare(val, query.Parts[i].Value, StringComparison.InvariantCulture) == 0)
                                                {
                                                    foundValue = true;
                                                    cbb3.SelectedIndex = cbb3Index;
                                                }
                                                cbb3Index++;
                                            }
                                        if (!foundValue)
                                        {
#if DEBUG
                                            Logger.Instance.Log("Value not found for match filter!", Logger.LogLevel.WARNING);
#endif
                                            cbb3.SelectedIndex = 0;
                                        }

                                        cbb3.SelectionChanged += (o, e) =>
                                        {
                                            ComboBox? cbb = o as ComboBox;
                                            if (cbb != null)
                                            {
                                                int partId = (int)cbb.Tag;
                                                string newValue = GetDropdownValueFromSelectionChanged(e);
                                                if (isBuilderWindow)
                                                {
                                                    if (SearchBuilder._searchBuilder != null)
                                                        SearchBuilder._searchBuilder.ModifyQueryValue(partId, newValue);
                                                }
                                                else // Edit window
                                                {
                                                    if (EditSearchQuery._editSearchQuery != null)
                                                        EditSearchQuery._editSearchQuery.ModifyQueryValue(partId, newValue);
                                                }
                                            }
                                        };
                                    }
                                }
                            }
                        }
                        if (addAsTextBox)
                        {
                            tb3_a = new TextBox()
                            {
                                FontSize = 14.0d,
                                TextWrapping = TextWrapping.Wrap,
                                Text = query.Parts[i].Value ?? string.Empty,
                                VerticalAlignment = VerticalAlignment.Center,
                                HorizontalAlignment = HorizontalAlignment.Left,
                                Margin = new Thickness(5.0d, 0.0d, 0.0d, 0.0d),
                                IsReadOnly = false,
                                AcceptsReturn = false,
                                Tag = i
                            };
                            tb3_a.TextChanged += (o, e) =>
                            {
                                TextBox? tb = o as TextBox;
                                if (tb != null)
                                {
                                    int partId = (int)tb.Tag;
                                    string newValue = tb.Text;
                                    if (isBuilderWindow)
                                    {
                                        if (SearchBuilder._searchBuilder != null)
                                            SearchBuilder._searchBuilder.ModifyQueryValue(partId, newValue);
                                    }
                                    else
                                    {
                                        if (EditSearchQuery._editSearchQuery != null)
                                            EditSearchQuery._editSearchQuery.ModifyQueryValue(partId, newValue);
                                    }
                                }
                            };
                        }
                    }
                    else
                    {
                        tb3_b = new TextBlock()
                        {
                            FontSize = 14.0d,
                            TextWrapping = TextWrapping.Wrap,
                            Text = query.Parts[i].Value ?? string.Empty,
                            Foreground = Utils.GreenForeground(),
                            VerticalAlignment = VerticalAlignment.Center,
                            HorizontalAlignment = HorizontalAlignment.Left,
                            Margin = new Thickness(5.0d, 0.0d, 0.0d, 0.0d)
                        };
                    }

                    TextBlock? tb4 = null;
                    TextBlock? tb5 = null;
                    ComboBox? cbb5 = null;
                    if (i + 1 < query.Parts.Count)
                    {
                        if (currentGroup > query.Parts[i + 1].Group)
                        {
                            tb4 = new TextBlock()
                            {
                                FontSize = 14.0d,
                                TextWrapping = TextWrapping.Wrap,
                                Text = "",
                                VerticalAlignment = VerticalAlignment.Center,
                                HorizontalAlignment = HorizontalAlignment.Left,
                                Margin = new Thickness(5.0d, 0.0d, 0.0d, 0.0d)
                            };
                            string txt = string.Empty;
                            while (currentGroup > query.Parts[i + 1].Group)
                            {
                                txt += ") ";
                                --currentGroup;
                            }
                            tb4.Text = txt;
                        }
                        if (isEditable)
                        {
                            cbb5 = new ComboBox()
                            {
                                FontSize = 14.0d,
                                VerticalAlignment = VerticalAlignment.Center,
                                HorizontalAlignment = HorizontalAlignment.Left,
                                Margin = new Thickness(5.0d, 0.0d, 0.0d, 0.0d),
                                Tag = i + 1
                            };
                            cbb5.Items.Add(ASILang.Get("OperatorAND"));
                            cbb5.Items.Add(ASILang.Get("OperatorOR"));
                            if (query.Parts[i + 1].LogicalOperator == LogicalOperator.OR)
                                cbb5.SelectedIndex = 1;
                            else
                                cbb5.SelectedIndex = 0;
                            cbb5.SelectionChanged += (o, e) =>
                            {
                                ComboBox? cbb = o as ComboBox;
                                if (cbb != null)
                                {
                                    int partId = (int)cbb.Tag;
                                    LogicalOperator newLogicalOperator = GetLogicalOperatorFromSelectionChanged(e);
                                    if (isBuilderWindow)
                                    {
                                        if (SearchBuilder._searchBuilder != null)
                                            SearchBuilder._searchBuilder.ModifyQueryLogicalOperator(partId, newLogicalOperator);
                                    }
                                    else // Edit window
                                    {
                                        if (EditSearchQuery._editSearchQuery != null)
                                            EditSearchQuery._editSearchQuery.ModifyQueryLogicalOperator(partId, newLogicalOperator);
                                    }
                                }
                            };
                        }
                        else
                        {
                            tb5 = new TextBlock()
                            {
                                FontSize = 14.0d,
                                TextWrapping = TextWrapping.Wrap,
                                Text = query.Parts[i + 1].LogicalOperator == LogicalOperator.OR ? ASILang.Get("OperatorOR") : ASILang.Get("OperatorAND"),
                                VerticalAlignment = VerticalAlignment.Center,
                                HorizontalAlignment = HorizontalAlignment.Left,
                                Margin = new Thickness(5.0d, 0.0d, 0.0d, 0.0d)
                            };
                        }
                    }
                    else
                    {
                        if (currentGroup > 0)
                        {
                            tb4 = new TextBlock()
                            {
                                FontSize = 14.0d,
                                TextWrapping = TextWrapping.Wrap,
                                Text = "",
                                VerticalAlignment = VerticalAlignment.Center,
                                HorizontalAlignment = HorizontalAlignment.Left,
                                Margin = new Thickness(5.0d, 0.0d, 0.0d, 0.0d)
                            };
                            string txt = string.Empty;
                            while (currentGroup > 0)
                            {
                                txt += ") ";
                                --currentGroup;
                            }
                            tb4.Text = txt;
                        }
                    }

                    Button removePartBtn = new Button()
                    {
                        FontSize = 14.0d,
                        Content = ASILang.Get("Remove"),
                        VerticalAlignment = VerticalAlignment.Center,
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Margin = new Thickness(5.0d, 0.0d, 5.0d, 0.0d),
                        Tag = i
                    };
                    removePartBtn.Click += (o, e) =>
                    {
                        Button? btn = o as Button;
                        if (btn != null)
                        {
                            int partId = (int)btn.Tag;
                            if (isBuilderWindow)
                            {
                                if (SearchBuilder._searchBuilder != null)
                                    SearchBuilder._searchBuilder.RemoveQueryPart(partId);
                            }
                            else // Edit window
                            {
                                if (EditSearchQuery._editSearchQuery != null)
                                    EditSearchQuery._editSearchQuery.RemoveQueryPart(partId);
                            }
                        }
                    };

                    if (spPad != null && spPad.Children.Count > 0)
                        sp.Children.Add(spPad);
                    sp.Children.Add(tb1);
                    if (isEditable)
                        sp.Children.Add(cbb2);
                    else
                        sp.Children.Add(tb2);
                    if (isEditable)
                    {
                        if (cbb3 != null)
                            sp.Children.Add(cbb3);
                        else
                            sp.Children.Add(tb3_a);
                    }
                    else
                        sp.Children.Add(tb3_b);
                    if (tb4 != null)
                        sp.Children.Add(tb4);
                    if (isEditable)
                    {
                        if (cbb5 != null)
                            sp.Children.Add(cbb5);
                    }
                    else
                    {
                        if (tb5 != null)
                            sp.Children.Add(tb5);
                    }

                    grd.Children.Add(sp);
                    Grid.SetColumn(sp, 0);
                    grd.Children.Add(removePartBtn);
                    Grid.SetColumn(removePartBtn, 1);

                    mainSp.Children.Add(grd);
                }
        }

        public static void DuplicateSearchQuery(string? selected, SearchType sType)
        {
            if (string.IsNullOrWhiteSpace(selected))
            {
                MainWindow.ShowToast(ASILang.Get("NoFilterSelected"), BackgroundColor.WARNING);
                return;
            }
            if (SearchBuilder._queries == null || SearchBuilder._queries.Queries == null || !SearchBuilder._queries.Queries.ContainsKey(selected) || SearchBuilder._queries.Queries[selected] == null)
            {
                MainWindow.ShowToast(ASILang.Get("FilterNotFound"), BackgroundColor.WARNING);
                return;
            }

            SearchQuery prefill = SearchBuilder._queries.Queries[selected];
            if (SearchBuilder._searchBuilder != null)
            {
                SearchBuilder._query = SearchQuery.GetCopy(prefill);
                SearchBuilder._searchBuilder.Show();
                SearchBuilder._searchBuilder.Activate();
                SearchBuilder._searchBuilder.ShowQueryDispatched();
                SearchBuilder._searchBuilder.UpdateBtnsStatesDispatched();
            }
            else
            {
                var s = new SearchBuilder();
                s.Initialize(sType, prefill);
                s.Show();
                s.ShowQueryDispatched();
                s.UpdateBtnsStatesDispatched();
            }
        }

        public static void LogASIDataFolder()
        {
            string dataDirPath = GetDataDir();
            if (!Directory.Exists(dataDirPath))
            {
                Logger.Instance.Log($"{ASILang.Get("CannotFindASIDataFolder")} Path=[{dataDirPath ?? "NULL"}]", Logger.LogLevel.ERROR);
                return;
            }
            List<string>? files = null;
            try
            {
                // The "json_exports" folder is excluded from the listing.
                string jsonExportsPath = Path.TrimEndingDirectorySeparator(Path.GetFullPath(JsonExportsFolder()));
                files = new List<string>(Directory.GetFiles(dataDirPath, "*.*", SearchOption.TopDirectoryOnly));
                foreach (string subDirPath in Directory.GetDirectories(dataDirPath, "*", SearchOption.TopDirectoryOnly))
                {
                    if (string.Equals(Path.TrimEndingDirectorySeparator(Path.GetFullPath(subDirPath)), jsonExportsPath, StringComparison.OrdinalIgnoreCase))
                        continue;
                    files.AddRange(Directory.GetFiles(subDirPath, "*.*", SearchOption.AllDirectories));
                }
            }
            catch (Exception ex)
            {
                files = null;
                Logger.Instance.Log($"{ASILang.Get("ListingASIDataFolderError")} Exception=[{ex}]");
            }
            if (files == null || files.Count <= 0)
                return;
            Logger.Instance.Log($"{ASILang.Get("ListingASIDataFolder")}{Environment.NewLine}{string.Join(Environment.NewLine, files)}", Logger.LogLevel.INFO);
        }

        public static string? GetComboBoxSelection(object cbb, bool asComboBoxItem)
        {
            if (cbb == null)
                return null;
            ComboBox? cb = cbb as ComboBox;
            if (cb == null)
                return null;
            if (!asComboBoxItem)
            {
                if (cb.SelectedItem == null)
                    return null;
                return cb.SelectedItem.ToString();
            }
            ComboBoxItem? cbi = cb.SelectedItem as ComboBoxItem;
            if (cbi == null)
                return null;
            return cbi.Content.ToString();
        }

        public static void LockAllPages(bool doLock)
        {
            if (MainWindow._mainWindow != null && MainWindow._mainWindow._navView != null)
                MainWindow._mainWindow._navView.IsEnabled = !doLock;
            if (AboutPage._page != null)
                AboutPage._page.IsEnabled = !doLock;
            if (DinosPage._page != null)
                DinosPage._page.IsEnabled = !doLock;
            if (ItemsPage._page != null)
                ItemsPage._page.IsEnabled = !doLock;
            if (OtherPage._page != null)
                OtherPage._page.IsEnabled = !doLock;
            if (PlayerPawnsPage._page != null)
                PlayerPawnsPage._page.IsEnabled = !doLock;
            if (PlayersPage._page != null)
                PlayersPage._page.IsEnabled = !doLock;
            if (SettingsPage._page != null)
                SettingsPage._page.IsEnabled = !doLock;
            if (StructuresPage._page != null)
                StructuresPage._page.IsEnabled = !doLock;
            if (TribesPage._page != null)
                TribesPage._page.IsEnabled = !doLock;
            if (ClusterDataPage._page != null)
                ClusterDataPage._page.IsEnabled = !doLock;
        }

        public static Type? GetCurrentlyDisplayedPageType()
        {
            NavigationView? navView = MainWindow._mainWindow?._navView;
            if (navView == null || navView.DispatcherQueue == null || !navView.DispatcherQueue.HasThreadAccess)
                return null;
            return (navView.Content as Frame)?.Content?.GetType();
        }
    }

    public enum ArkObjectType
    {
        UNKNOWN = 0,
        PLAYER_PAWN = 1,
        DINO = 2,
        STRUCTURE = 3
    }

    public enum FilterOperator
    {
        NONE = 0,
        AND = 1,
        OR = 2
    }

    public enum FilterType
    {
        NONE = 0,
        EXACT_MATCH = 1,
        STARTING_WITH = 2,
        ENDING_WITH = 3,
        CONTAINING = 4,
        GREATER_THAN = 5,
        LOWER_THAN = 6,
        NOT_CONTAINING = 7
    }

    public class Filter
    {
        public FilterOperator FilterOperator { get; set; } = FilterOperator.NONE;
        public FilterType FilterType { get; set; } = FilterType.NONE;
        public string? FilterValue { get; set; } = null;
        public List<string>? FilterValues { get; set; } = null;
    }

    public class JsonColumnsPreset
    {
        public string? Name { get; set; } = null;
        public List<string>? Columns { get; set; } = null;
    }

    class SwapVisitor : ExpressionVisitor
    {
        private readonly Expression from;
        private readonly Expression to;

        public SwapVisitor(Expression from, Expression to)
        {
            this.from = from;
            this.to = to;
        }

        [return: NotNullIfNotNull("node")]
        public override Expression? Visit(Expression? node)
        {
            return node == from ? to : base.Visit(node);
        }
    }

    public class GroupInfoCollection<K, T> : IGrouping<K, T>
    {
        private readonly IEnumerable<T> _items;

        public GroupInfoCollection(K key, IEnumerable<T> items)
        {
            Key = key;
            _items = items;
        }

        public K Key { get; }

        public IEnumerator<T> GetEnumerator()
        {
            return _items.GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return _items.GetEnumerator();
        }
    }

    public class ColumnOrder
    {
        public string? HeaderName { get; set; } = null;
        public int DisplayIndex { get; set; } = -1;
    }

    public class SingleOrArrayStringConverter : JsonConverter<string?>
    {
        public override string? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.StartArray)
            {
                reader.Read();
                string? first = ExtractValue(ref reader);
                while (reader.TokenType != JsonTokenType.EndArray)
                    reader.Read();
                return first;
            }

            return ExtractValue(ref reader);
        }

        private static string? ExtractValue(ref Utf8JsonReader reader)
        {
            switch (reader.TokenType)
            {
                case JsonTokenType.String:
                    return reader.GetString();
                case JsonTokenType.Null:
                    return null;
                case JsonTokenType.EndArray:
                    return null;
                default:
                    using (var doc = JsonDocument.ParseValue(ref reader))
                    {
                        return doc.RootElement.GetRawText();
                    }
            }
        }

        public override void Write(Utf8JsonWriter writer, string? value, JsonSerializerOptions options) => writer.WriteStringValue(value);
    }
}
