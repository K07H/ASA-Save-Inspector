using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;

namespace ASA_Save_Inspector.ObjectModelUtils
{
    public static class ItemUtils
    {
        public static readonly List<string> DefaultSelectedColumns = new List<string>()
        {
            "ShortName",
            "ContainerName",
            "ContainerTribeID",
            "ContainerTribeName",
            "Armor",
            "bEquippedItem",
            "bIsBlueprint",
            "CraftedSkillBonus",
            "CrafterCharacterName",
            "CrafterTribeName",
            "Damage",
            "Durability",
            "HyperthermalResistance",
            "HypothermalResistance",
            "ItemQualityIndex",
            "ItemQuantity",
            "ItemRating",
            "SavedDurability",
            "MapCoords",
            "SubMapName"
        };

        public static List<string> DefaultColumnsOrder = new List<string>()
        {
            "Item",
            "Container name",
            "Container tribe ID",
            "Container tribe name",
            "Map coords",
            "Sub map",
            "Quantity",
            "Blueprint",
            "Equipped",
            "Durability",
            "Saved durability",
            "Rating",
            "Quality index",
            "Crafter",
            "Crafter tribe",
            "Crafted skill bonus",
            "Armor",
            "Damage",
            "Hyperthermal resistance",
            "Hypothermal resistance",
        };

        private static readonly Dictionary<string, string> CleanNames = new Dictionary<string, string>()
        {
            { "ShortName", "Item" },
            { "bEquippedItem", "Equipped" },
            { "bIsBlueprint", "Blueprint" },
            { "InCryopod", "In Cryopod" },
            { "CraftedSkillBonus", "Crafted skill bonus" },
            { "CrafterCharacterName", "Crafter" },
            { "CrafterTribeName", "Crafter tribe" },
            { "HyperthermalResistance", "Hyperthermal resistance" },
            { "HypothermalResistance", "Hypothermal resistance" },
            { "ItemID", "ID" },
            { "ItemQualityIndex", "Quality index" },
            { "ItemQuantity", "Quantity" },
            { "ItemRating", "Rating" },
            { "SavedDurability", "Saved durability" },
            { "OwnerInventoryUUID", "Owner inv UUID" },
            { "OwnerCryopodUUID", "Owner cryo UUID" },
            { "ContainerType", "Container type" },
            { "ContainerName", "Container name" },
            { "ContainerTribeID", "Container tribe ID" },
            { "ContainerTribeName", "Container tribe name" },
            { "MapCoords", "Map coords" },
            { "SubMapName", "Sub map" }
        };

        public static string? GetCleanNameFromPropertyName(string? propertyName) => (propertyName != null && CleanNames.ContainsKey(propertyName) ? CleanNames[propertyName] : propertyName);
        public static string? GetPropertyNameFromCleanName(string? cleanName) => Utils.GetPropertyNameFromCleanName(CleanNames, cleanName);
    }
}

namespace ASA_Save_Inspector.ObjectModel
{
    public partial class Item : INotifyPropertyChanged, IComparable, IComparable<Item>
    {
#pragma warning disable CS0067
        public event PropertyChangedEventHandler? PropertyChanged;
#pragma warning restore CS0067

        public int CompareTo(object? obj) => string.Compare(this.ToString(), (obj != null ? obj.ToString() : string.Empty));

        public int CompareTo(Item? other) => string.Compare(this.ToString(), (other != null ? other.ToString() : string.Empty));

        public string? ShortName
        {
            get => Utils.GetShortNameFromItemArchetype(ItemArchetype);
            private set { }
        }

        public bool InCryopod
        {
            get => !string.IsNullOrWhiteSpace(OwnerCryopodUUID);
            private set { }
        }

        public string? GetItemID() => $"{(ItemID?.ItemID1?.ToString(CultureInfo.InvariantCulture) ?? "0")}{(ItemID?.ItemID2?.ToString(CultureInfo.InvariantCulture) ?? "0")}";

        private bool _searchedOwner = false;
        private KeyValuePair<ArkObjectType, object?>? _owner = null;
        public KeyValuePair<ArkObjectType, object?>? Owner()
        {
            if (_owner == null && !_searchedOwner && !string.IsNullOrEmpty(OwnerInventoryUUID))
            {
                _owner = Utils.FindObjectByInventoryUUID(this.OwnerInventoryUUID);
                _searchedOwner = true;
            }
            return _owner;
        }

        private bool _searchedOwnerCryopod = false;
        private Item? _ownerCryopod = null;
        public Item? OwnerCryopod()
        {
            if (_ownerCryopod == null && !_searchedOwnerCryopod && !string.IsNullOrEmpty(OwnerCryopodUUID))
            {
                _ownerCryopod = Utils.FindItemByUUID(this.OwnerCryopodUUID);
                _searchedOwnerCryopod = true;
            }
            return _ownerCryopod;
        }

        public DateTime? CreationTime_AbsoluteTimeApprox
        {
            get { return Utils.GetDateTimeFromGameTime(CreationTime, true); }
            private set { }
        }

        public string? CreationTime_ExactRelativeTime
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(CreationTime, true); }
            private set { }
        }

        public DateTime? LastAutoDurabilityDecreaseTime_AbsoluteTimeApprox
        {
            get { return Utils.GetDateTimeFromGameTime(LastAutoDurabilityDecreaseTime, true); }
            private set { }
        }

        public string? LastAutoDurabilityDecreaseTime_ExactRelativeTime
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastAutoDurabilityDecreaseTime, true); }
            private set { }
        }

        public DateTime? LastEnterStasisTime_AbsoluteTimeApprox
        {
            get { return Utils.GetDateTimeFromGameTime(LastEnterStasisTime, true); }
            private set { }
        }

        public string? LastEnterStasisTime_ExactRelativeTime
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastEnterStasisTime, true); }
            private set { }
        }

        /// <summary>LastSpoilingTime is not a date for engrams and blueprints (recipes, not real items), nor when it is too small to be
        /// a timestamp of this map (ex: 4800, 7200 or 60000: durations or default values, found on real items whose NextSpoilingTime is valid).</summary>
        private bool IsLastSpoilingTimeUsable() => !(bIsEngram == true || bIsBlueprint == true) && !Utils.IsTooSmallToBeGameTime(LastSpoilingTime);

        public DateTime? LastSpoilingTime_AbsoluteTimeApprox
        {
            get { return (IsLastSpoilingTimeUsable() ? Utils.GetDateTimeFromGameTime(LastSpoilingTime, true) : null); }
            private set { }
        }

        public string? LastSpoilingTime_ExactRelativeTime
        {
            get { return (IsLastSpoilingTimeUsable() ? Utils.GetRelativeTimeStrFromGameTime(LastSpoilingTime, true) : null); }
            private set { }
        }

        public DateTime? LastTorchDurabilityLossTime_AbsoluteTimeApprox
        {
            get { return Utils.GetDateTimeFromGameTime(LastTorchDurabilityLossTime, true); }
            private set { }
        }

        public string? LastTorchDurabilityLossTime_ExactRelativeTime
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastTorchDurabilityLossTime, true); }
            private set { }
        }

        public DateTime? LastUseTime_AbsoluteTimeApprox
        {
            get { return Utils.GetDateTimeFromGameTime(LastUseTime, true); }
            private set { }
        }

        public string? LastUseTime_ExactRelativeTime
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastUseTime, true); }
            private set { }
        }

        public DateTime? NextCraftCompletionTime_AbsoluteTimeApprox
        {
            get { return Utils.GetDateTimeFromGameTime(NextCraftCompletionTime); }
            private set { }
        }

        public string? NextCraftCompletionTime_ExactRelativeTime
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(NextCraftCompletionTime); }
            private set { }
        }

        public DateTime? NextSpoilingTime_AbsoluteTimeApprox
        {
            get { return Utils.GetDateTimeFromGameTime(NextSpoilingTime); }
            private set { }
        }

        public string? NextSpoilingTime_ExactRelativeTime
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(NextSpoilingTime); }
            private set { }
        }

        public DateTime? OriginalCreationTime_AbsoluteTimeApprox
        {
            get { return Utils.GetDateTimeFromGameTime(OriginalCreationTime); }
            private set { }
        }

        public string? OriginalCreationTime_ExactRelativeTime
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(OriginalCreationTime); }
            private set { }
        }

        public string? ContainerType
        {
            get
            {
                KeyValuePair<ArkObjectType, object?>? owner = Owner();
                if (owner != null && owner.HasValue)
                {
                    if (owner.Value.Key == ArkObjectType.PLAYER_PAWN)
                        return "Player";
                    else if (owner.Value.Key == ArkObjectType.DINO)
                        return "Dino";
                    else if (owner.Value.Key == ArkObjectType.STRUCTURE)
                        return "Structure";
                }
                if (!string.IsNullOrEmpty(OwnerCryopodUUID))
                    return "Cryopod";
                return "Unknown";
            }
            private set { }
        }

        public string? ContainerName
        {
            get
            {
                KeyValuePair<ArkObjectType, object?>? owner = Owner();
                if (owner != null && owner.HasValue && owner.Value.Value != null)
                {
                    if (owner.Value.Key == ArkObjectType.PLAYER_PAWN)
                    {
                        PlayerPawn? obj = owner.Value.Value as PlayerPawn;
                        if (obj != null)
                            return $"Player Name={(obj.PlayerName ?? string.Empty)}, ID={(obj.LinkedPlayerDataID != null && obj.LinkedPlayerDataID.HasValue ? obj.LinkedPlayerDataID.Value.ToString(CultureInfo.InvariantCulture) : "0")}, UniqueID={(obj.UniqueNetID ?? string.Empty)}";
                    }
                    else if (owner.Value.Key == ArkObjectType.DINO)
                    {
                        Dino? obj = owner.Value.Value as Dino;
                        if (obj != null)
                            return $"Dino Class={(obj.ShortName ?? string.Empty)}, ID={(obj.GetDinoID() ?? string.Empty)}, Lvl={(obj.CurrentLevel != null && obj.CurrentLevel.HasValue ? obj.CurrentLevel.Value.ToString(CultureInfo.InvariantCulture) : "0")}";
                    }
                    else if (owner.Value.Key == ArkObjectType.STRUCTURE)
                    {
                        Structure? obj = owner.Value.Value as Structure;
                        if (obj != null)
                            return $"Structure Class={(obj.ShortName ?? string.Empty)}, ID={(obj.StructureID != null && obj.StructureID.HasValue ? obj.StructureID.Value.ToString(CultureInfo.InvariantCulture) : "0")}{(!string.IsNullOrWhiteSpace(obj.BoxName) ? $", Label={obj.BoxName}" : string.Empty)}";
                    }
                }
                if (!string.IsNullOrEmpty(OwnerCryopodUUID))
                    return $"Cryopod ID={OwnerCryopodUUID}";
                return null;
            }
            private set { }
        }

        public int? ContainerTribeID
        {
            get
            {
                KeyValuePair<ArkObjectType, object?>? owner = Owner();
                if (owner == null || !owner.HasValue || owner.Value.Value == null)
                    if (!string.IsNullOrEmpty(OwnerCryopodUUID))
                    {
                        Item? cryopod = OwnerCryopod();
                        if (cryopod != null)
                            owner = cryopod.Owner();
                    }
                if (owner != null && owner.HasValue && owner.Value.Value != null)
                {
                    if (owner.Value.Key == ArkObjectType.PLAYER_PAWN)
                    {
                        PlayerPawn? obj = owner.Value.Value as PlayerPawn;
                        if (obj != null)
                            return obj.TargetingTeam;
                    }
                    else if (owner.Value.Key == ArkObjectType.DINO)
                    {
                        Dino? obj = owner.Value.Value as Dino;
                        if (obj != null)
                            return obj.TargetingTeam;
                    }
                    else if (owner.Value.Key == ArkObjectType.STRUCTURE)
                    {
                        Structure? obj = owner.Value.Value as Structure;
                        if (obj != null)
                            return obj.TargetingTeam;
                    }
                }
                return null;
            }
            private set { }
        }

        public string? ContainerTribeName
        {
            get
            {
                KeyValuePair<ArkObjectType, object?>? owner = Owner();
                if (owner != null && owner.HasValue && owner.Value.Value != null)
                {
                    if (owner.Value.Key == ArkObjectType.PLAYER_PAWN)
                    {
                        PlayerPawn? obj = owner.Value.Value as PlayerPawn;
                        if (obj != null)
                            return obj.TribeName;
                    }
                    else if (owner.Value.Key == ArkObjectType.DINO)
                    {
                        Dino? obj = owner.Value.Value as Dino;
                        if (obj != null)
                            return obj.TribeName;
                    }
                    else if (owner.Value.Key == ArkObjectType.STRUCTURE)
                    {
                        Structure? obj = owner.Value.Value as Structure;
                        if (obj != null)
                        {
                            if (obj.OwnerName != null)
                                return obj.OwnerName;
                            else
                                return obj.OwningPlayerName;
                        }
                    }
                }
                return null;
                //SettingsPage._itemsData.Where(i => string.Compare(this.OwnerInventoryUUID, i.UUID, System.StringComparison.InvariantCulture) == 0);
            }
            private set { }
        }

        public string? Location
        {
            get
            {
                KeyValuePair<ArkObjectType, object?>? owner = Owner();
                if (owner != null && owner.HasValue && owner.Value.Value != null)
                {
                    if (owner.Value.Key == ArkObjectType.PLAYER_PAWN)
                    {
                        PlayerPawn? obj = owner.Value.Value as PlayerPawn;
                        if (obj != null)
                            return obj.Location;
                    }
                    else if (owner.Value.Key == ArkObjectType.DINO)
                    {
                        Dino? obj = owner.Value.Value as Dino;
                        if (obj != null)
                            return obj.Location;
                    }
                    else if (owner.Value.Key == ArkObjectType.STRUCTURE)
                    {
                        Structure? obj = owner.Value.Value as Structure;
                        if (obj != null)
                            return obj.Location;
                    }
                }
                return null;
            }
            private set { }
        }

        public Tuple<double?, double?, double?>? UECoords
        {
            get
            {
                KeyValuePair<ArkObjectType, object?>? owner = Owner();
                if (owner != null && owner.HasValue && owner.Value.Value != null)
                {
                    if (owner.Value.Key == ArkObjectType.PLAYER_PAWN)
                    {
                        PlayerPawn? obj = owner.Value.Value as PlayerPawn;
                        if (obj != null)
                            return new Tuple<double?, double?, double?>(obj.ActorTransformX, obj.ActorTransformY, obj.ActorTransformZ);
                    }
                    else if (owner.Value.Key == ArkObjectType.DINO)
                    {
                        Dino? obj = owner.Value.Value as Dino;
                        if (obj != null)
                            return new Tuple<double?, double?, double?>(obj.ActorTransformX, obj.ActorTransformY, obj.ActorTransformZ);
                    }
                    else if (owner.Value.Key == ArkObjectType.STRUCTURE)
                    {
                        Structure? obj = owner.Value.Value as Structure;
                        if (obj != null)
                            return new Tuple<double?, double?, double?>(obj.ActorTransformX, obj.ActorTransformY, obj.ActorTransformZ);
                    }
                }
                return null;
            }
            private set { }
        }

        public string? MapCoords
        {
            get
            {
                KeyValuePair<ArkObjectType, object?>? owner = Owner();
                if (owner != null && owner.HasValue && owner.Value.Value != null)
                {
                    if (owner.Value.Key == ArkObjectType.PLAYER_PAWN)
                    {
                        PlayerPawn? obj = owner.Value.Value as PlayerPawn;
                        if (obj != null)
                            return $"{obj.GetGPSCoords().Key.ToString("F1", CultureInfo.InvariantCulture)} {obj.GetGPSCoords().Value.ToString("F1", CultureInfo.InvariantCulture)}";
                    }
                    else if (owner.Value.Key == ArkObjectType.DINO)
                    {
                        Dino? obj = owner.Value.Value as Dino;
                        if (obj != null)
                            return $"{obj.GetGPSCoords().Key.ToString("F1", CultureInfo.InvariantCulture)} {obj.GetGPSCoords().Value.ToString("F1", CultureInfo.InvariantCulture)}";
                    }
                    else if (owner.Value.Key == ArkObjectType.STRUCTURE)
                    {
                        Structure? obj = owner.Value.Value as Structure;
                        if (obj != null)
                            return $"{obj.GetGPSCoords().Key.ToString("F1", CultureInfo.InvariantCulture)} {obj.GetGPSCoords().Value.ToString("F1", CultureInfo.InvariantCulture)}";
                    }
                }
                return null;
            }
            private set { }
        }

        public string? SubMapName
        {
            get
            {
                KeyValuePair<ArkObjectType, object?>? owner = Owner();
                if (owner != null && owner.HasValue && owner.Value.Value != null)
                {
                    if (owner.Value.Key == ArkObjectType.PLAYER_PAWN)
                    {
                        PlayerPawn? obj = owner.Value.Value as PlayerPawn;
                        if (obj != null)
                            return obj.GetSubMapName();
                    }
                    else if (owner.Value.Key == ArkObjectType.DINO)
                    {
                        Dino? obj = owner.Value.Value as Dino;
                        if (obj != null)
                            return obj.GetSubMapName();
                    }
                    else if (owner.Value.Key == ArkObjectType.STRUCTURE)
                    {
                        Structure? obj = owner.Value.Value as Structure;
                        if (obj != null)
                            return obj.GetSubMapName();
                    }
                }
                return null;
            }
            private set { }
        }
    }
}
