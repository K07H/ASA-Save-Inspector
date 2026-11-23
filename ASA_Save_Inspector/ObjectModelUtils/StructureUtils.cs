using ASA_Save_Inspector.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;

namespace ASA_Save_Inspector.ObjectModelUtils
{
    internal class StructureUtils
    {
        public static List<string> DefaultSelectedColumns = new List<string>()
        {
            "ShortName",
            "TargetingTeam",
            "bIsBlueprint",
            "bIsEngram",
            "bHasItems",
            "bHasFuel",
            "bIsLocked",
            "bIsPinLocked",
            "bIsPowered",
            "BoxName",
            "CurrentItemCount",
            "NumBullets",
            "Health",
            "Location",
            "OwnerName",
            "OriginalPlacedTimeStamp",
            "OriginalPlacerPlayerID",
            "SignText",
            "StructureID",
            "MapCoords",
            "SubMapName"
        };

        public static List<string> DefaultColumnsOrder = new List<string>()
        {
            "Structure",
            "Structure ID",
            "Tribe ID",
            "Owner Name",
            "Map Coords",
            "Sub Map"
        };

        private static readonly Dictionary<string, string> CleanNames = new Dictionary<string, string>()
        {
            { "ShortName", "Structure" },
            { "TargetingTeam", "Tribe ID" },
            { "OwnerName", "Owner Name" },
            { "OwningPlayerID", "Owning Player ID" },
            { "OwningPlayerName", "Owning Player Name" },
            { "bIsBlueprint", "Blueprint" },
            { "bIsEngram", "Engram" },
            { "bHasItems", "Has Items" },
            { "bHasFuel", "Has Fuel" },
            { "bIsFertilized", "Fertilized" },
            { "bIsFoundation", "Foundation" },
            { "bIsLocked", "Locked" },
            { "bIsPinLocked", "Pin Locked" },
            { "bIsPowered", "Powered" },
            { "BoxName", "Box Name" },
            { "CurrentItemCount", "Nb Items" },
            { "NumBullets", "Nb Bullets" },
            { "OriginalPlacedTimeStamp", "Placed Date" },
            { "OriginalPlacerPlayerID", "Placed By" },
            { "SignText", "Sign Text" },
            { "StructureID", "Structure ID" },
            { "MapCoords", "Map Coords" },
            { "SubMapName", "Sub Map" }
        };

        public static string? GetCleanNameFromPropertyName(string? propertyName) => (propertyName != null && CleanNames.ContainsKey(propertyName) ? CleanNames[propertyName] : propertyName);
        public static string? GetPropertyNameFromCleanName(string? cleanName) => Utils.GetPropertyNameFromCleanName(CleanNames, cleanName);
    }
}

namespace ASA_Save_Inspector.ObjectModel
{
    public partial class CustomFolderItem : IComparable, IComparable<CustomFolderItem>
    {
        public int CompareTo(object? obj) => string.Compare(this.ToString(), (obj != null ? obj.ToString() : string.Empty));

        public int CompareTo(CustomFolderItem? other) => string.Compare(this.ToString(), (other != null ? other.ToString() : string.Empty));

        public override string ToString() => $"name={(name ?? string.Empty)} inventory_comp_type={(inventory_comp_type != null && inventory_comp_type.HasValue ? inventory_comp_type.Value.ToString(CultureInfo.InvariantCulture) : string.Empty)} custom_folder_ids={Utils.JoinObjectsToString(custom_folder_ids)}";
    }

    public partial class StoredTrait : IComparable, IComparable<StoredTrait>
    {
        public int CompareTo(object? obj) => string.Compare(this.ToString(), (obj != null ? obj.ToString() : string.Empty));

        public int CompareTo(StoredTrait? other) => string.Compare(this.ToString(), (other != null ? other.ToString() : string.Empty));

        public override string ToString() => $"class_name={(class_name ?? string.Empty)} name={(name ?? string.Empty)} unique_id={(unique_id != null && unique_id.HasValue ? unique_id.Value.ToString(CultureInfo.InvariantCulture) : string.Empty)}";
    }

    public partial class Structure : INotifyPropertyChanged, IComparable, IComparable<Structure>
    {
#pragma warning disable CS0067
        public event PropertyChangedEventHandler? PropertyChanged;
#pragma warning restore CS0067

        public int CompareTo(object? obj) => string.Compare(this.ToString(), (obj != null ? obj.ToString() : string.Empty));

        public int CompareTo(Structure? other) => string.Compare(this.ToString(), (other != null ? other.ToString() : string.Empty));

        public string? ShortName
        {
            get => Utils.GetShortNameFromItemArchetype(ItemArchetype);
            private set { }
        }

        public string? Location
        {
            get { return $"{(ActorTransformX != null && ActorTransformX.HasValue ? ActorTransformX.Value.ToString("F0", CultureInfo.InvariantCulture) : "0")} {(ActorTransformY != null && ActorTransformY.HasValue ? ActorTransformY.Value.ToString("F0", CultureInfo.InvariantCulture) : "0")} {(ActorTransformZ != null && ActorTransformZ.HasValue ? ActorTransformZ.Value.ToString("F0", CultureInfo.InvariantCulture) : "0")}"; }
            private set { }
        }

        public string? MapCoords
        {
            get { return $"{GetGPSCoords().Key.ToString("F1", CultureInfo.InvariantCulture)} {GetGPSCoords().Value.ToString("F1", CultureInfo.InvariantCulture)}"; }
            private set { }
        }

        public string? SubMapName
        {
            get { return GetSubMapName(); }
            private set { }
        }

        public DateTime? ActivatedAtTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(ActivatedAtTime); }
            private set { }
        }

        public string? ActivatedAtTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(ActivatedAtTime); }
            private set { }
        }

        public DateTime? CropRefreshTimeCacheReadable
        {
            get { return Utils.GetDateTimeFromGameTime(CropRefreshTimeCache); }
            private set { }
        }

        public string? CropRefreshTimeCacheRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(CropRefreshTimeCache); }
            private set { }
        }

        public DateTime? CurrentFuelTimeCacheReadable
        {
            get { return Utils.GetDateTimeFromDuration(CurrentFuelTimeCache); }
            private set { }
        }

        public string? CurrentFuelTimeCacheRelative
        {
            get { return Utils.GetRelativeTimeStrFromDuration(CurrentFuelTimeCache); }
            private set { }
        }

        public DateTime? LastActivatedTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastActivatedTime, true); }
            private set { }
        }

        public string? LastActivatedTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastActivatedTime, true); }
            private set { }
        }

        public DateTime? LastAppliedEffectTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastAppliedEffectTime, true); }
            private set { }
        }

        public string? LastAppliedEffectTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastAppliedEffectTime, true); }
            private set { }
        }

        public DateTime? LastAttachedDinoTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastAttachedDinoTime, true); }
            private set { }
        }

        public string? LastAttachedDinoTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastAttachedDinoTime, true); }
            private set { }
        }

        public DateTime? LastAutoDurabilityDecreaseTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastAutoDurabilityDecreaseTime, true); }
            private set { }
        }

        public string? LastAutoDurabilityDecreaseTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastAutoDurabilityDecreaseTime, true); }
            private set { }
        }

        public DateTime? LastCheckedFuelTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastCheckedFuelTime, true); }
            private set { }
        }

        public string? LastCheckedFuelTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastCheckedFuelTime, true); }
            private set { }
        }

        public DateTime? LastCropRefreshTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastCropRefreshTime, true); }
            private set { }
        }

        public string? LastCropRefreshTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastCropRefreshTime, true); }
            private set { }
        }

        public DateTime? LastDamagedAtTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastDamagedAtTime, true); }
            private set { }
        }

        public string? LastDamagedAtTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastDamagedAtTime, true); }
            private set { }
        }

        public DateTime? LastDeactivatedTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastDeactivatedTime, true); }
            private set { }
        }

        public string? LastDeactivatedTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastDeactivatedTime, true); }
            private set { }
        }

        public DateTime? LastEnterStasisTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastEnterStasisTime, true); }
            private set { }
        }

        public string? LastEnterStasisTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastEnterStasisTime, true); }
            private set { }
        }

        public DateTime? LastFireTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastFireTime, true); }
            private set { }
        }

        public string? LastFireTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastFireTime, true); }
            private set { }
        }

        public DateTime? LastHarvestedTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastHarvestedTime, true); }
            private set { }
        }

        public string? LastHarvestedTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastHarvestedTime, true); }
            private set { }
        }

        public DateTime? LastInAllyRangeTimeSerializedReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastInAllyRangeTimeSerialized, true); }
            private set { }
        }

        public string? LastInAllyRangeTimeSerializedRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastInAllyRangeTimeSerialized, true); }
            private set { }
        }

        public DateTime? LastInventoryRefreshTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastInventoryRefreshTime, true); }
            private set { }
        }

        public string? LastInventoryRefreshTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastInventoryRefreshTime, true); }
            private set { }
        }

        public DateTime? LastLongReloadStartTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastLongReloadStartTime, true); }
            private set { }
        }

        public string? LastLongReloadStartTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastLongReloadStartTime, true); }
            private set { }
        }

        public DateTime? NetDestructionTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(NetDestructionTime); }
            private set { }
        }

        public string? NetDestructionTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(NetDestructionTime); }
            private set { }
        }

        public DateTime? NetOrigCreationTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(NetOrigCreationTime); }
            private set { }
        }

        public string? NetOrigCreationTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(NetOrigCreationTime); }
            private set { }
        }

        public DateTime? NextAllowedUseTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(NextAllowedUseTime); }
            private set { }
        }

        public string? NextAllowedUseTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(NextAllowedUseTime); }
            private set { }
        }

        public DateTime? NextBoostActivationTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(NextBoostActivationTime); }
            private set { }
        }

        public string? NextBoostActivationTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(NextBoostActivationTime); }
            private set { }
        }

        public DateTime? NextBoostDeactivationTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(NextBoostDeactivationTime); }
            private set { }
        }

        public string? NextBoostDeactivationTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(NextBoostDeactivationTime); }
            private set { }
        }

        public DateTime? OriginalCreationTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(OriginalCreationTime); }
            private set { }
        }

        public string? OriginalCreationTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(OriginalCreationTime); }
            private set { }
        }

        public DateTime? OriginalRespecStartTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(OriginalRespecStartTime); }
            private set { }
        }

        public string? OriginalRespecStartTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(OriginalRespecStartTime); }
            private set { }
        }

        public DateTime? PreventCryopodDeploymentTilTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(PreventCryopodDeploymentTilTime); }
            private set { }
        }

        public string? PreventCryopodDeploymentTilTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(PreventCryopodDeploymentTilTime); }
            private set { }
        }

        public DateTime? timeStateStartedReadable
        {
            get { return Utils.GetDateTimeFromGameTime(timeStateStarted); }
            private set { }
        }

        public string? timeStateStartedRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(timeStateStarted); }
            private set { }
        }

        private KeyValuePair<double, double>? _gpsCoords = null;
        public KeyValuePair<double, double> GetGPSCoords()
        {
            if (_gpsCoords != null && _gpsCoords.HasValue)
                return _gpsCoords.Value;
            if (string.IsNullOrEmpty(SettingsPage._currentlyLoadedMapName))
                return new KeyValuePair<double, double>(0.0d, 0.0d);
            var coords = Utils.GetMapCoords(SettingsPage._currentlyLoadedMapName, ActorTransformX, ActorTransformY, ActorTransformZ);
            if (coords == null)
                return new KeyValuePair<double, double>(0.0d, 0.0d);
            if (!string.IsNullOrWhiteSpace(coords.Item3))
                _subMapName = coords.Item3;
            _gpsCoords = new KeyValuePair<double, double>(coords.Item1, coords.Item2);
            return _gpsCoords.Value;
        }

        private KeyValuePair<double, double>? _asiMinimapCoords = null;
        public KeyValuePair<double, double> GetASIMinimapCoords()
        {
            if (_asiMinimapCoords != null && _asiMinimapCoords.HasValue)
                return _asiMinimapCoords.Value;
            if (string.IsNullOrEmpty(SettingsPage._currentlyLoadedMapName))
                return new KeyValuePair<double, double>(0.0d, 0.0d);
            var coords = Utils.GetASIMinimapCoords(SettingsPage._currentlyLoadedMapName, ActorTransformX, ActorTransformY, ActorTransformZ);
            if (coords == null)
                return new KeyValuePair<double, double>(0.0d, 0.0d);
            if (!string.IsNullOrWhiteSpace(coords.Item3))
                _subMapName = coords.Item3;
            _asiMinimapCoords = new KeyValuePair<double, double>(coords.Item1, coords.Item2);
            return _asiMinimapCoords.Value;
        }

        private string? _subMapName = null;
        public string? GetSubMapName()
        {
            if (!string.IsNullOrWhiteSpace(_subMapName))
                return _subMapName;
            if (!string.IsNullOrEmpty(SettingsPage._currentlyLoadedMapName))
            {
                var coords = Utils.GetMapCoords(SettingsPage._currentlyLoadedMapName, ActorTransformX, ActorTransformY, ActorTransformZ);
                if (coords != null)
                {
                    if (!string.IsNullOrWhiteSpace(coords.Item3))
                        _subMapName = coords.Item3;
                    if (_gpsCoords == null || !_gpsCoords.HasValue)
                        _gpsCoords = new KeyValuePair<double, double>(coords.Item1, coords.Item2);
                }
            }
            return _subMapName;
        }
    }
}
