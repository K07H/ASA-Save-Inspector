using ASA_Save_Inspector.Pages;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Text.Json.Serialization;

namespace ASA_Save_Inspector.ObjectModelUtils
{
    public static class DinoUtils
    {
        public static List<string> DefaultSelectedColumns = new List<string>()
        {
            "CleanName",
            "TamedName",
            "DinoID1",
            "DinoID2",
            "bIsCryopodded",
            "bIsFemale",
            "bIsBaby",
            "BaseLevel",
            "BaseHealth",
            "BaseStamina",
            "BaseOxygen",
            "BaseFood",
            "BaseWeight",
            "BaseDamage",
            "BaseSpeed",
            "CurrentLevel",
            "TamerString",
            "ImprinterName",
            "OwningTribeID",
            "TribeName",
            "TargetingTeam",
            "IsTamed",
            "IsUnclaimed",
            "MapCoords",
            "SubMapName",
            "GeneTraitsString",
        };

        public static List<string> DefaultColumnsOrder = new List<string>()
        {
            "Dino",
            "Level",
            "Base Level",
            "Tamed",
            "Unclaimed",
            "Baby",
            "Female",
            "Cryoed",
            "Map Coords",
            "Sub Map",
            "Base HP",
            "Base Stam",
            "Base Oxy",
            "Base Food",
            "Base Weight",
            "Base Dmg",
            "Base Speed",
            "ID 1",
            "ID 2",
            "Owning Tribe ID",
            "Genes",
        };

        private static readonly Dictionary<string, string> CleanNames = new Dictionary<string, string>()
        {
            { "CleanName", "Dino" },
            { "ShortName", "Short Name" },
            { "TamedName", "Tamed Name" },
            { "DinoID1", "ID 1" },
            { "DinoID2", "ID 2" },
            { "bIsCryopodded", "Cryoed" },
            { "bIsFemale", "Female" },
            { "bIsBaby", "Baby" },
            { "BaseLevel", "Base Level" },
            { "CurrentLevel", "Level" },
            { "TamerString", "Tamer" },
            { "ImprinterName", "Imprinter" },
            { "TribeName", "Tribe" },
            { "IsTamed", "Tamed" },
            { "IsUnclaimed", "Unclaimed" },
            { "OwningTribeID", "Owning Tribe ID" },
            { "TargetingTeam", "Tribe ID" },
            { "GeneTraitsString", "Genes" },
            { "BaseHealth", "Base HP" },
            { "BaseStamina", "Base Stam" },
            { "BaseTorpidity", "Base Torpidity" },
            { "BaseOxygen", "Base Oxy" },
            { "BaseFood", "Base Food" },
            { "BaseWater", "Base Water" },
            { "BaseTemperature", "Base Temperature" },
            { "BaseWeight", "Base Weight" },
            { "BaseDamage", "Base Dmg" },
            { "BaseSpeed", "Base Speed" },
            { "BaseFortitude", "Base Fortitude" },
            { "BaseCraftingSpeed", "Base Crafting" },
            { "MutatedHealth", "Mutated HP" },
            { "MutatedStamina", "Mutated Stam" },
            { "MutatedTorpidity", "Mutated Torpidity" },
            { "MutatedOxygen", "Mutated Oxy" },
            { "MutatedFood", "Mutated Food" },
            { "MutatedWater", "Mutated Water" },
            { "MutatedTemperature", "Mutated Temperature" },
            { "MutatedWeight", "Mutated Weight" },
            { "MutatedDamage", "Mutated Dmg" },
            { "MutatedSpeed", "Mutated Speed" },
            { "MutatedFortitude", "Mutated Fortitude" },
            { "MutatedCraftingSpeed", "Mutated Crafting" },
            { "AddedHealth", "Added HP" },
            { "AddedStamina", "Added Stam" },
            { "AddedTorpidity", "Added Torpidity" },
            { "AddedOxygen", "Added Oxy" },
            { "AddedFood", "Added Food" },
            { "AddedWater", "Added Water" },
            { "AddedTemperature", "Added Temperature" },
            { "AddedWeight", "Added Weight" },
            { "AddedDamage", "Added Dmg" },
            { "AddedSpeed", "Added Speed" },
            { "AddedFortitude", "Added Fortitude" },
            { "AddedCraftingSpeed", "Added Crafting" },
            { "ValueHealth", "Value HP" },
            { "ValueStamina", "Value Stam" },
            { "ValueTorpidity", "Value Torpidity" },
            { "ValueOxygen", "Value Oxy" },
            { "ValueFood", "Value Food" },
            { "ValueWater", "Value Water" },
            { "ValueTemperature", "Value Temperature" },
            { "ValueWeight", "Value Weight" },
            { "ValueDamage", "Value Dmg" },
            { "ValueSpeed", "Value Speed" },
            { "ValueFortitude", "Value Fortitude" },
            { "ValueCraftingSpeed", "Value Crafting" },
            { "MapCoords", "Map Coords" },
            { "SubMapName", "Sub Map" },
        };

        public static string? GetCleanNameFromPropertyName(string? propertyName) => (propertyName != null && CleanNames.ContainsKey(propertyName) ? CleanNames[propertyName] : propertyName);
        public static string? GetPropertyNameFromCleanName(string? cleanName) => Utils.GetPropertyNameFromCleanName(CleanNames, cleanName);
    }
}

namespace ASA_Save_Inspector.ObjectModel
{
    public partial class BondedDinoData : IComparable, IComparable<BondedDinoData>
    {
        public int CompareTo(object? obj) => string.Compare(this.ToString(), (obj != null ? obj.ToString() : string.Empty));

        public int CompareTo(BondedDinoData? other) => string.Compare(this.ToString(), (other != null ? other.ToString() : string.Empty));

        public override string ToString() => $"dino_class={(dino_class ?? string.Empty)} dino_name={(dino_name ?? string.Empty)} id1={(id1 != null && id1.HasValue ? id1.Value.ToString(CultureInfo.InvariantCulture) : string.Empty)} id2={(id2 != null && id2.HasValue ? id2.Value.ToString(CultureInfo.InvariantCulture) : string.Empty)}";
    }

    public partial class SaddleStructure : IComparable, IComparable<SaddleStructure>
    {
        public int CompareTo(object? obj) => string.Compare(this.ToString(), (obj != null ? obj.ToString() : string.Empty));

        public int CompareTo(SaddleStructure? other) => string.Compare(this.ToString(), (other != null ? other.ToString() : string.Empty));

        public override string ToString() => $"bone_name={(bone_name ?? string.Empty)} location={(location != null ? location.ToString() : string.Empty)} my_structure={(my_structure ?? string.Empty)} rotation={(rotation != null ? rotation.ToString() : string.Empty)}";
    }

    public partial class Dino : INotifyPropertyChanged, IComparable, IComparable<Dino>
    {
#pragma warning disable CS0067
        public event PropertyChangedEventHandler? PropertyChanged;
#pragma warning restore CS0067

        public int CompareTo(object? obj) => string.Compare(this.ToString(), (obj != null ? obj.ToString() : string.Empty));

        public int CompareTo(Dino? other) => string.Compare(this.ToString(), (other != null ? other.ToString() : string.Empty));

        private int[]? _baseStats = null;
        private int[]? _mutatedStats = null;
        private int[]? _addedStats = null;
        private double[]? _statsValues = null;

        public void InitStats()
        {
            _baseStats = ParseStatsPoints(BaseStatPoints);
            _mutatedStats = ParseStatsPoints(MutatedStatPoints);
            _addedStats = ParseStatsPoints(AddedStatPoints);
            _statsValues = ParseStatsValues(StatValues);
        }

        public bool IsTamed
        {
            get { return TargetingTeam > 50000; }
            private set { }
        }

        public bool IsUnclaimed
        {
            get { return TargetingTeam == 2000000000; }
            private set { }
        }

        public string? CleanName
        {
            get
            {
                string? cleanName = DinoNames.GetNameFromArchetype(ItemArchetype);
                if (!string.IsNullOrEmpty(cleanName))
                    return cleanName;
                return ShortName != null ? ShortName : ItemArchetype;
            }
            private set { }
        }

        public int OwningTribeID
        {
            get
            {
                if (Cryopod != null && Cryopod.ContainerTribeID != null && Cryopod.ContainerTribeID.HasValue)
                    return Cryopod.ContainerTribeID.Value;
                else if (TargetingTeam != null && TargetingTeam.HasValue)
                    return TargetingTeam.Value;
                else
                    return 0;
            }
            private set { }
        }

        public string? Location
        {
            get { return $"{(ActorTransformX != null && ActorTransformX.HasValue ? ActorTransformX.Value.ToString("F0", CultureInfo.InvariantCulture) : "0")} {(ActorTransformY != null && ActorTransformY.HasValue ? ActorTransformY.Value.ToString("F0", CultureInfo.InvariantCulture) : "0")} {(ActorTransformZ != null && ActorTransformZ.HasValue ? ActorTransformZ.Value.ToString("F0", CultureInfo.InvariantCulture) : "0")}"; }
            private set { }
        }

        public string? MapCoords
        {
            get
            {
                if (Cryopod != null)
                    return Cryopod.MapCoords;
                return $"{GetGPSCoords().Key.ToString("F1", CultureInfo.InvariantCulture)} {GetGPSCoords().Value.ToString("F1", CultureInfo.InvariantCulture)}";
            }
            private set { }
        }

        public string? SubMapName
        {
            get { return GetSubMapName(); }
            private set { }
        }

        public string? GeneTraitsString
        {
            get { return GeneTraits != null && GeneTraits.Count > 0 ? GeneTraits.ToString() : string.Empty; }
            private set { }
        }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int BaseHealth { get { return (_baseStats == null ? 0 : _baseStats[0]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int BaseStamina { get { return (_baseStats == null ? 0 : _baseStats[1]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int BaseTorpidity { get { return (_baseStats == null ? 0 : _baseStats[2]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int BaseOxygen { get { return (_baseStats == null ? 0 : _baseStats[3]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int BaseFood { get { return (_baseStats == null ? 0 : _baseStats[4]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int BaseWater { get { return (_baseStats == null ? 0 : _baseStats[5]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int BaseTemperature { get { return (_baseStats == null ? 0 : _baseStats[6]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int BaseWeight { get { return (_baseStats == null ? 0 : _baseStats[7]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int BaseDamage { get { return (_baseStats == null ? 0 : _baseStats[8]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int BaseSpeed { get { return (_baseStats == null ? 0 : _baseStats[9]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int BaseFortitude { get { return (_baseStats == null ? 0 : _baseStats[10]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int BaseCraftingSpeed { get { return (_baseStats == null ? 0 : _baseStats[11]); } private set { } }


        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int MutatedHealth { get { return (_mutatedStats == null ? 0 : _mutatedStats[0]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int MutatedStamina { get { return (_mutatedStats == null ? 0 : _mutatedStats[1]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int MutatedTorpidity { get { return (_mutatedStats == null ? 0 : _mutatedStats[2]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int MutatedOxygen { get { return (_mutatedStats == null ? 0 : _mutatedStats[3]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int MutatedFood { get { return (_mutatedStats == null ? 0 : _mutatedStats[4]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int MutatedWater { get { return (_mutatedStats == null ? 0 : _mutatedStats[5]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int MutatedTemperature { get { return (_mutatedStats == null ? 0 : _mutatedStats[6]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int MutatedWeight { get { return (_mutatedStats == null ? 0 : _mutatedStats[7]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int MutatedDamage { get { return (_mutatedStats == null ? 0 : _mutatedStats[8]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int MutatedSpeed { get { return (_mutatedStats == null ? 0 : _mutatedStats[9]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int MutatedFortitude { get { return (_mutatedStats == null ? 0 : _mutatedStats[10]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int MutatedCraftingSpeed { get { return (_mutatedStats == null ? 0 : _mutatedStats[11]); } private set { } }


        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int AddedHealth { get { return (_addedStats == null ? 0 : _addedStats[0]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int AddedStamina { get { return (_addedStats == null ? 0 : _addedStats[1]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int AddedTorpidity { get { return (_addedStats == null ? 0 : _addedStats[2]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int AddedOxygen { get { return (_addedStats == null ? 0 : _addedStats[3]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int AddedFood { get { return (_addedStats == null ? 0 : _addedStats[4]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int AddedWater { get { return (_addedStats == null ? 0 : _addedStats[5]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int AddedTemperature { get { return (_addedStats == null ? 0 : _addedStats[6]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int AddedWeight { get { return (_addedStats == null ? 0 : _addedStats[7]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int AddedDamage { get { return (_addedStats == null ? 0 : _addedStats[8]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int AddedSpeed { get { return (_addedStats == null ? 0 : _addedStats[9]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int AddedFortitude { get { return (_addedStats == null ? 0 : _addedStats[10]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public int AddedCraftingSpeed { get { return (_addedStats == null ? 0 : _addedStats[11]); } private set { } }


        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public double ValueHealth { get { return (_statsValues == null ? 0.0d : _statsValues[0]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public double ValueStamina { get { return (_statsValues == null ? 0.0d : _statsValues[1]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public double ValueTorpidity { get { return (_statsValues == null ? 0.0d : _statsValues[2]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public double ValueOxygen { get { return (_statsValues == null ? 0.0d : _statsValues[3]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public double ValueFood { get { return (_statsValues == null ? 0.0d : _statsValues[4]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public double ValueWater { get { return (_statsValues == null ? 0.0d : _statsValues[5]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public double ValueTemperature { get { return (_statsValues == null ? 0.0d : _statsValues[6]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public double ValueWeight { get { return (_statsValues == null ? 0.0d : _statsValues[7]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public double ValueDamage { get { return (_statsValues == null ? 0.0d : _statsValues[8]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public double ValueSpeed { get { return (_statsValues == null ? 0.0d : _statsValues[9]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public double ValueFortitude { get { return (_statsValues == null ? 0.0d : _statsValues[10]); } private set { } }

        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public double ValueCraftingSpeed { get { return (_statsValues == null ? 0.0d : _statsValues[11]); } private set { } }

        private bool _searchedCryo = false;
        private Item? _cryopod = null;
        public Item? Cryopod
        {
            get
            {
                if (_cryopod == null && !_searchedCryo && bIsCryopodded != null && bIsCryopodded.HasValue && bIsCryopodded.Value && !string.IsNullOrEmpty(CryopodUUID))
                {
                    _cryopod = Utils.FindItemByUUID(CryopodUUID);
                    _searchedCryo = true;
                }
                return _cryopod;
            }
            private set { }
        }

        public DateTime? BabyNextCuddleTimeReadble
        {
            get { return (bIsBaby == true ? Utils.GetDateTimeFromGameTime(BabyNextCuddleTime) : null); } // Only meaningful for babies (adults keep an outdated value).
            private set { }
        }

        public string? BabyNextCuddleTimeRelative
        {
            get { return (bIsBaby == true ? Utils.GetRelativeTimeStrFromGameTime(BabyNextCuddleTime) : null); } // Only meaningful for babies (adults keep an outdated value).
            private set { }
        }

        public DateTime? BiteCorpseTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(BiteCorpseTime); }
            private set { }
        }

        public string? BiteCorpseTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(BiteCorpseTime); }
            private set { }
        }

        public DateTime? CorpseDestructionTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(CorpseDestructionTime); }
            private set { }
        }

        public string? CorpseDestructionTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(CorpseDestructionTime); }
            private set { }
        }

        public DateTime? CorpseDestructionTimerReadable
        {
            get { return Utils.GetDateTimeFromDuration(CorpseDestructionTimer); }
            private set { }
        }

        public string? CorpseDestructionTimerRelative
        {
            get { return Utils.GetRelativeTimeStrFromDuration(CorpseDestructionTimer); }
            private set { }
        }

        public DateTime? DinoDownloadedAtTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(DinoDownloadedAtTime); }
            private set { }
        }

        public string? DinoDownloadedAtTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(DinoDownloadedAtTime); }
            private set { }
        }

        public DateTime? FriendModeEndTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(FriendModeEndTime); }
            private set { }
        }

        public string? FriendModeEndTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(FriendModeEndTime); }
            private set { }
        }

        public DateTime? LastEggSpawnChanceTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastEggSpawnChanceTime, true); }
            private set { }
        }

        public string? LastEggSpawnChanceTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastEggSpawnChanceTime, true); }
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

        public DateTime? LastEyeHealthDepletedTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastEyeHealthDepletedTime, true); }
            private set { }
        }

        public string? LastEyeHealthDepletedTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastEyeHealthDepletedTime, true); }
            private set { }
        }

        public DateTime? LastFeatherPluckTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastFeatherPluckTime, true); }
            private set { }
        }

        public string? LastFeatherPluckTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastFeatherPluckTime, true); }
            private set { }
        }

        public DateTime? LastMilkProductionTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastMilkProductionTime, true); }
            private set { }
        }

        public string? LastMilkProductionTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastMilkProductionTime, true); }
            private set { }
        }

        public DateTime? LastNoZombieFollowersTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastNoZombieFollowersTime, true); }
            private set { }
        }

        public string? LastNoZombieFollowersTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastNoZombieFollowersTime, true); }
            private set { }
        }

        public DateTime? LastReincarnateTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastReincarnateTime, true); }
            private set { }
        }

        public string? LastReincarnateTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastReincarnateTime, true); }
            private set { }
        }

        public DateTime? LastSkinnedTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastSkinnedTime, true); }
            private set { }
        }

        public string? LastSkinnedTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastSkinnedTime, true); }
            private set { }
        }

        public DateTime? LastSpikeSpawnTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastSpikeSpawnTime, true); }
            private set { }
        }

        public string? LastSpikeSpawnTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastSpikeSpawnTime, true); }
            private set { }
        }

        public DateTime? LastTameConsumedFoodTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastTameConsumedFoodTime, true); }
            private set { }
        }

        public string? LastTameConsumedFoodTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastTameConsumedFoodTime, true); }
            private set { }
        }

        public DateTime? LastTamingProgressTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastTamingProgressTime, true); }
            private set { }
        }

        public string? LastTamingProgressTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastTamingProgressTime, true); }
            private set { }
        }

        public DateTime? LastTimeFinishedTrainingReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastTimeFinishedTraining, true); }
            private set { }
        }

        public string? LastTimeFinishedTrainingRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastTimeFinishedTraining, true); }
            private set { }
        }

        public DateTime? LastTimeHarvestedReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastTimeHarvested, true); }
            private set { }
        }

        public string? LastTimeHarvestedRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastTimeHarvested, true); }
            private set { }
        }

        public DateTime? LastTimeShearedReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastTimeSheared, true); }
            private set { }
        }

        public string? LastTimeShearedRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastTimeSheared, true); }
            private set { }
        }

        public DateTime? LastTimeSpawnedOrRecruitedZombieFollowersReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastTimeSpawnedOrRecruitedZombieFollowers, true); }
            private set { }
        }

        public string? LastTimeSpawnedOrRecruitedZombieFollowersRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastTimeSpawnedOrRecruitedZombieFollowers, true); }
            private set { }
        }

        public DateTime? LastTimeSwimming_AlgaeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastTimeSwimming_Algae, true); }
            private set { }
        }

        public string? LastTimeSwimming_AlgaeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastTimeSwimming_Algae, true); }
            private set { }
        }

        public DateTime? LastTimeUpdatedCharacterStatusComponentReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastTimeUpdatedCharacterStatusComponent, true); }
            private set { }
        }

        public string? LastTimeUpdatedCharacterStatusComponentRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastTimeUpdatedCharacterStatusComponent, true); }
            private set { }
        }

        public DateTime? LastTimeUpdatedCorpseDestructionTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastTimeUpdatedCorpseDestructionTime, true); }
            private set { }
        }

        public string? LastTimeUpdatedCorpseDestructionTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastTimeUpdatedCorpseDestructionTime, true); }
            private set { }
        }

        private CustomList<DateTime?>? _lastTimeUsedSkillsArrayReadable = null;
        public CustomList<DateTime?>? LastTimeUsedSkillsArrayReadable
        {
            get
            {
                if (_lastTimeUsedSkillsArrayReadable != null)
                    return _lastTimeUsedSkillsArrayReadable;
                _lastTimeUsedSkillsArrayReadable = new CustomList<DateTime?>();
                if (LastTimeUsedSkillsArray != null && LastTimeUsedSkillsArray.Count > 0)
                    foreach (var lastTimeUsedSkill in LastTimeUsedSkillsArray)
                    {
                        if (lastTimeUsedSkill == null)
                            _lastTimeUsedSkillsArrayReadable.Add(null);
                        else
                            _lastTimeUsedSkillsArrayReadable.Add(Utils.GetDateTimeFromGameTime(lastTimeUsedSkill, true));
                    }
                return _lastTimeUsedSkillsArrayReadable;
            }
            private set { }
        }

        private CustomList<string?>? _lastTimeUsedSkillsArrayRelative = null;
        public CustomList<string?>? LastTimeUsedSkillsArrayRelative
        {
            get
            {
                if (_lastTimeUsedSkillsArrayRelative != null)
                    return _lastTimeUsedSkillsArrayRelative;
                _lastTimeUsedSkillsArrayRelative = new CustomList<string?>();
                if (LastTimeUsedSkillsArray != null && LastTimeUsedSkillsArray.Count > 0)
                    foreach (var lastTimeUsedSkill in LastTimeUsedSkillsArray)
                        _lastTimeUsedSkillsArrayRelative.Add(Utils.GetRelativeTimeStrFromGameTime(lastTimeUsedSkill, true));
                return _lastTimeUsedSkillsArrayRelative;
            }
            private set { }
        }

        public DateTime? LastUnstasisStructureTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastUnstasisStructureTime, true); }
            private set { }
        }

        public string? LastUnstasisStructureTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastUnstasisStructureTime, true); }
            private set { }
        }

        public DateTime? LastUpdatedBabyAgeAtTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastUpdatedBabyAgeAtTime, true); }
            private set { }
        }

        public string? LastUpdatedBabyAgeAtTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastUpdatedBabyAgeAtTime, true); }
            private set { }
        }

        public DateTime? LastUpdatedGestationAtTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastUpdatedGestationAtTime, true); }
            private set { }
        }

        public string? LastUpdatedGestationAtTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastUpdatedGestationAtTime, true); }
            private set { }
        }

        public DateTime? LastUpdatedMatingAtTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastUpdatedMatingAtTime, true); }
            private set { }
        }

        public string? LastUpdatedMatingAtTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastUpdatedMatingAtTime, true); }
            private set { }
        }

        public DateTime? LastUpkeepNetworkTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastUpkeepNetworkTime, true); }
            private set { }
        }

        public string? LastUpkeepNetworkTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastUpkeepNetworkTime, true); }
            private set { }
        }

        public DateTime? LastWildNestSpawnTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(LastWildNestSpawnTime, true); }
            private set { }
        }

        public string? LastWildNestSpawnTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(LastWildNestSpawnTime, true); }
            private set { }
        }

        public DateTime? NetworkCreationTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(NetworkCreationTime); }
            private set { }
        }

        public string? NetworkCreationTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(NetworkCreationTime); }
            private set { }
        }

        public DateTime? NextAllowedMatingTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(NextAllowedMatingTime); }
            private set { }
        }

        public string? NextAllowedMatingTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(NextAllowedMatingTime); }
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

        public DateTime? TamedAtTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(TamedAtTime, true); }
            private set { }
        }

        public string? TamedAtTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(TamedAtTime, true); }
            private set { }
        }

        public DateTime? TamingLastFoodConsumptionTimeReadable
        {
            get { return Utils.GetDateTimeFromGameTime(TamingLastFoodConsumptionTime); }
            private set { }
        }

        public string? TamingLastFoodConsumptionTimeRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(TamingLastFoodConsumptionTime); }
            private set { }
        }

        public DateTime? TimeOfLastFeedingReadable
        {
            get { return Utils.GetDateTimeFromGameTime(TimeOfLastFeeding); }
            private set { }
        }

        public string? TimeOfLastFeedingRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(TimeOfLastFeeding); }
            private set { }
        }

        public DateTime? TimeOfLastHarvestReadable
        {
            get { return Utils.GetDateTimeFromGameTime(TimeOfLastHarvest); }
            private set { }
        }

        public string? TimeOfLastHarvestRelative
        {
            get { return Utils.GetRelativeTimeStrFromGameTime(TimeOfLastHarvest); }
            private set { }
        }

        public DateTime? UntamedPoopTimeCacheReadable
        {
            get { return Utils.GetDateTimeFromDuration(UntamedPoopTimeCache); }
            private set { }
        }

        public string? UntamedPoopTimeCacheRelative
        {
            get { return Utils.GetRelativeTimeStrFromDuration(UntamedPoopTimeCache); }
            private set { }
        }

        public string GetDinoID() => $"{(DinoID1 != null && DinoID1.HasValue ? DinoID1.Value.ToString(CultureInfo.InvariantCulture) : "0")}{(DinoID2 != null && DinoID2.HasValue ? DinoID2.Value.ToString(CultureInfo.InvariantCulture) : "0")}";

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

        private int[]? ParseStatsPoints(string? stats)
        {
            //Statpoints(None)([health=30, stamina=27, torpidity=0, oxygen=33, food=30, water=0, temperature=0, weight=34, melee_damage=35, movement_speed=0, fortitude=0, crafting_speed=0])
            if (string.IsNullOrEmpty(stats))
                return null;

            int stt = stats.IndexOf('[', StringComparison.InvariantCulture);
            stt += 1;
            int end = stats.IndexOf("]", stt, StringComparison.InvariantCulture);
            if (stt > 0 && end > 0 && end > stt && stats.Length > end)
            {
                string statsStr = stats.Substring(stt, (end - stt));
                string[] splitted = statsStr.Split(", ", StringSplitOptions.RemoveEmptyEntries);
                if (splitted != null && splitted.Length == 12)
                {
                    int[] statsPoints = new int[12];
                    for (int i = 0; i < 12; i++)
                    {
                        string[] nameValue = splitted[i].Split('=', StringSplitOptions.RemoveEmptyEntries);
                        if (nameValue != null && nameValue.Length == 2)
                        {
                            if (int.TryParse(nameValue[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int currentStat) && currentStat >= 0 && currentStat <= 255)
                                statsPoints[i] = currentStat;
                            else
                            {
                                statsPoints[i] = 0;
                                Logger.Instance.Log($"Incorrect amount of points '{nameValue[1]}' for stat '{nameValue[0]}' (dino ID: {DinoID1} {DinoID2}).", Logger.LogLevel.WARNING);
                            }
                        }
                        else
                            Logger.Instance.Log($"Incorrect stat string '{splitted[i]}' (dino ID: {DinoID1} {DinoID2}).", Logger.LogLevel.WARNING);
                    }
                    return statsPoints;
                }
            }
            return null;
        }

        private double[]? ParseStatsValues(string? stats)
        {
            //Statvalues(points added)([health=12973.373046875, stamina=879.046875, torpidity=0.0, oxygen=645.0, food=8598.466796875, water=100.0, temperature=0.0, weight=260.70001220703125, melee_damage=2.5868003368377686, movement_speed=0.0, fortitude=0.0, crafting_speed=0.0])
            if (string.IsNullOrEmpty(stats))
                return null;

            int stt = stats.IndexOf('[', StringComparison.InvariantCulture);
            stt += 1;
            int end = stats.IndexOf("]", stt, StringComparison.InvariantCulture);
            if (stt > 0 && end > 0 && end > stt && stats.Length > end)
            {
                string statsStr = stats.Substring(stt, (end - stt));
                string[] splitted = statsStr.Split(", ", StringSplitOptions.RemoveEmptyEntries);
                if (splitted != null && splitted.Length == 12)
                {
                    double[] statsPoints = new double[12];
                    for (int i = 0; i < 12; i++)
                    {
                        string[] nameValue = splitted[i].Split('=', StringSplitOptions.RemoveEmptyEntries);
                        if (nameValue != null && nameValue.Length == 2)
                        {
                            if (double.TryParse(nameValue[1], NumberStyles.Any, CultureInfo.InvariantCulture, out double currentStat))
                                statsPoints[i] = currentStat;
                            else
                            {
                                statsPoints[i] = 0.0d;
                                Logger.Instance.Log($"Incorrect value '{nameValue[1]}' for stat '{nameValue[0]}' (dino ID: {DinoID1} {DinoID2}).", Logger.LogLevel.WARNING);
                            }
                        }
                        else
                            Logger.Instance.Log($"Incorrect stat values string '{splitted[i]}' (dino ID: {DinoID1} {DinoID2}).", Logger.LogLevel.WARNING);
                    }
                    return statsPoints;
                }
            }
            return null;
        }
    }
}
