using ASA_Save_Inspector.ObjectModel;
using ASA_Save_Inspector.ObjectModelUtils;
using ASA_Save_Inspector.Pages;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Linq.Dynamic.Core.CustomTypeProviders;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace ASA_Save_Inspector
{
    public enum SearchType
    {
        PAWNS = 0,
        DINOS = 1,
        STRUCTURES = 2,
        ITEMS = 3,
        PLAYERS = 4,
        TRIBES = 5
    }

    public enum LogicalOperator
    {
        AND = 0,
        OR = 1
    }

    public enum SearchOperator
    {
        MATCHING = 0,
        NOT_MATCHING = 1,
        EQUALS = 2,
        NOT_EQUALS = 3,
        STARTING_WITH = 4,
        ENDING_WITH = 5,
        CONTAINING = 6,
        NOT_CONTAINING = 7,
        LOWER_THAN = 8,
        GREATER_THAN = 9
    }

    [DynamicLinqType]
    public static class LinqUtils
    {
        public static string GetObjAsString(object obj) => (obj != null ? obj.ToString() ?? string.Empty : string.Empty);
        public static string GetObjAsString(Int32 obj) => obj.ToString(CultureInfo.InvariantCulture);
        public static string GetObjAsString(Int64 obj) => obj.ToString(CultureInfo.InvariantCulture);
        public static string GetObjAsString(Single obj) => obj.ToString(CultureInfo.InvariantCulture);
        public static string GetObjAsString(Double obj) => obj.ToString(CultureInfo.InvariantCulture);
        public static string GetObjAsString(Int32? obj) => (obj != null && obj.HasValue ? obj.Value.ToString(CultureInfo.InvariantCulture) : string.Empty);
        public static string GetObjAsString(Int64? obj) => (obj != null && obj.HasValue ? obj.Value.ToString(CultureInfo.InvariantCulture) : string.Empty);
        public static string GetObjAsString(Single? obj) => (obj != null && obj.HasValue ? obj.Value.ToString(CultureInfo.InvariantCulture) : string.Empty);
        public static string GetObjAsString(Double? obj) => (obj != null && obj.HasValue ? obj.Value.ToString(CultureInfo.InvariantCulture) : string.Empty);

        private const CompareOptions TEXT_COMPARE_OPTIONS = CompareOptions.IgnoreCase | CompareOptions.IgnoreNonSpace;
        private static CompareInfo TextCompareInfo => CultureInfo.CurrentCulture.CompareInfo;

        public static bool TextContains(string? value, string? search) => value != null && search != null && TextCompareInfo.IndexOf(value, search, TEXT_COMPARE_OPTIONS) >= 0;
        public static bool TextStartsWith(string? value, string? search) => value != null && search != null && TextCompareInfo.IsPrefix(value, search, TEXT_COMPARE_OPTIONS);
        public static bool TextEndsWith(string? value, string? search) => value != null && search != null && TextCompareInfo.IsSuffix(value, search, TEXT_COMPARE_OPTIONS);
        public static bool TextEquals(string? value, string? search) => TextCompareInfo.Compare(value ?? string.Empty, search ?? string.Empty, TEXT_COMPARE_OPTIONS) == 0;
    }

    public class SearchQueryValueException : FormatException
    {
        public string? UserMessage { get; }
        public SearchQueryValueException(string message, string? userMessage) : base(message) { UserMessage = userMessage; }
    }

    public class SearchQueryPart
    {
        [JsonInclude]
        public SearchType Type { get; set; } = SearchType.PAWNS;
        [JsonInclude]
        public LogicalOperator LogicalOperator { get; set; } = LogicalOperator.AND;
        [JsonInclude]
        public string? PropertyName { get; set; } = null;
        [JsonInclude]
        public string? PropertyCleanName { get; set; } = null;
        [JsonInclude]
        public SearchOperator Operator { get; set; } = SearchOperator.MATCHING;
        [JsonInclude]
        public string? Value { get; set; } = null;
        [JsonInclude]
        public int Group { get; set; } = 0;

        [JsonIgnore]
        private PropertyInfo? _prop = null;
        [JsonIgnore]
        public PropertyInfo? Property
        {
            get
            {
                if (_prop != null)
                    return _prop;
                Type objType = SearchBuilder.GetTypeFromSearchType(this.Type);
                _prop = Utils.GetProperty(objType, PropertyName);
                return _prop;
            }
            private set { }
        }

        [JsonIgnore]
        public bool IsComplexObject
        {
            get { return IsNonNullableComplexObject || IsNullableComplexObject; }
            private set { }
        }

        [JsonIgnore]
        public bool IsNonNullableComplexObject
        {
            get
            {
                return (Property != null && (
                    string.Compare(Property.PropertyType.ToString(), "ASA_Save_Inspector.ObjectModel.TypeStringValue", StringComparison.InvariantCulture) == 0 ||
                    string.Compare(Property.PropertyType.ToString(), "ASA_Save_Inspector.ObjectModel.TypeIntValue", StringComparison.InvariantCulture) == 0 ||
                    string.Compare(Property.PropertyType.ToString(), "ASA_Save_Inspector.ObjectModel.NameStringValue", StringComparison.InvariantCulture) == 0));
            }
            private set { }
        }

        [JsonIgnore]
        public bool IsNullableComplexObject
        {
            get
            {
                return (Property != null && (
                    string.Compare(Property.PropertyType.ToString(), "System.Nullable`1[ASA_Save_Inspector.ObjectModel.TypeStringValue]", StringComparison.InvariantCulture) == 0 ||
                    string.Compare(Property.PropertyType.ToString(), "System.Nullable`1[ASA_Save_Inspector.ObjectModel.TypeIntValue]", StringComparison.InvariantCulture) == 0 ||
                    string.Compare(Property.PropertyType.ToString(), "System.Nullable`1[ASA_Save_Inspector.ObjectModel.NameStringValue]", StringComparison.InvariantCulture) == 0));
            }
            private set { }
        }

        [JsonIgnore]
        public bool IsNumber
        {
            get { return IsNonNullableNumber || IsNullableNumber; }
            private set { }
        }

        [JsonIgnore]
        public bool IsNonNullableNumber
        {
            get
            {
                return (Property != null && (
                    string.Compare(Property.PropertyType.ToString(), "System.Int32", StringComparison.InvariantCulture) == 0 ||
                    string.Compare(Property.PropertyType.ToString(), "System.Int64", StringComparison.InvariantCulture) == 0 ||
                    string.Compare(Property.PropertyType.ToString(), "System.Single", StringComparison.InvariantCulture) == 0 ||
                    string.Compare(Property.PropertyType.ToString(), "System.Double", StringComparison.InvariantCulture) == 0));
            }
            private set { }
        }

        [JsonIgnore]
        public bool IsNullableNumber
        {
            get
            {
                return (Property != null && (
                    string.Compare(Property.PropertyType.ToString(), "System.Nullable`1[System.Int32]", StringComparison.InvariantCulture) == 0 ||
                    string.Compare(Property.PropertyType.ToString(), "System.Nullable`1[System.Int64]", StringComparison.InvariantCulture) == 0 ||
                    string.Compare(Property.PropertyType.ToString(), "System.Nullable`1[System.Single]", StringComparison.InvariantCulture) == 0 ||
                    string.Compare(Property.PropertyType.ToString(), "System.Nullable`1[System.Double]", StringComparison.InvariantCulture) == 0));
            }
            private set { }
        }

        [JsonIgnore]
        public bool IsBool
        {
            get { return IsNonNullableBool || IsNullableBool; }
            private set { }
        }

        [JsonIgnore]
        public bool IsNonNullableBool
        {
            get { return (Property != null && string.Compare(Property.PropertyType.ToString(), "System.Boolean", StringComparison.InvariantCulture) == 0); }
            private set { }
        }

        [JsonIgnore]
        public bool IsNullableBool
        {
            get { return (Property != null && string.Compare(Property.PropertyType.ToString(), "System.Nullable`1[System.Boolean]", StringComparison.InvariantCulture) == 0); }
            private set { }
        }

        [JsonIgnore]
        public Type? NumberType
        {
            get
            {
                if (!IsNumber || Property == null)
                    return null;
                return Nullable.GetUnderlyingType(Property.PropertyType) ?? Property.PropertyType;
            }
            private set { }
        }

        [JsonIgnore]
        public bool UsesNumberValue => IsNumber && !IsBool && Operator != SearchOperator.STARTING_WITH && Operator != SearchOperator.ENDING_WITH && Operator != SearchOperator.CONTAINING && Operator != SearchOperator.NOT_CONTAINING;

        public static bool TryParseNumber(string? text, Type? numberType, out object? value)
        {
            value = null;
            if (string.IsNullOrWhiteSpace(text) || numberType == null)
                return false;
            string s = text.Trim().Replace(" ", string.Empty).Replace("\u00A0", string.Empty).Replace("\u202F", string.Empty);
            if (s.Contains(',') && !s.Contains('.'))
                s = s.Replace(',', '.');
            CultureInfo inv = CultureInfo.InvariantCulture;
            if (numberType == typeof(int) || numberType == typeof(long))
            {
                // Integers: "12", but also "12.0" or "12,0".
                if (long.TryParse(s, NumberStyles.Integer, inv, out long l) ||
                    (double.TryParse(s, NumberStyles.Float, inv, out double asDouble) && double.IsFinite(asDouble) && Math.Floor(asDouble) == asDouble && asDouble >= long.MinValue && asDouble <= long.MaxValue && (l = (long)asDouble) == asDouble))
                {
                    if (numberType == typeof(long))
                    {
                        value = l;
                        return true;
                    }
                    if (l >= int.MinValue && l <= int.MaxValue)
                    {
                        value = (int)l;
                        return true;
                    }
                }
                return false;
            }
            if (numberType == typeof(float) && float.TryParse(s, NumberStyles.Float, inv, out float f) && float.IsFinite(f))
            {
                value = f;
                return true;
            }
            if (numberType == typeof(double) && double.TryParse(s, NumberStyles.Float, inv, out double d) && double.IsFinite(d))
            {
                value = d;
                return true;
            }
            return false;
        }

        public string GetInvalidNumberMessage() => ASILang.Get("InvalidNumberValue").Replace("#VALUE#", Value ?? string.Empty, StringComparison.InvariantCulture).Replace("#PROPERTY#", PropertyCleanName ?? PropertyName ?? string.Empty, StringComparison.InvariantCulture);

        private static bool IsValidIdentifier(string? name)
        {
            if (string.IsNullOrEmpty(name) || !(char.IsLetter(name[0]) || name[0] == '_'))
                return false;
            foreach (char c in name)
                if (!(char.IsLetterOrDigit(c) || c == '_'))
                    return false;
            return true;
        }

        private static string AddParameter(List<object?> parameters, object? value)
        {
            parameters.Add(value);
            return "@" + (parameters.Count - 1).ToString(CultureInfo.InvariantCulture);
        }

        public string ToExpression(List<object?> parameters)
        {
            if (!IsValidIdentifier(PropertyName) || Property == null)
                throw new SearchQueryValueException($"Invalid property name '{PropertyName}' for type '{Type}'.", null);

            string prop = $"x.{PropertyName}";
            string strParam() => AddParameter(parameters, Value ?? string.Empty);
            string numParam()
            {
                if (!TryParseNumber(Value, NumberType, out object? number))
                    throw new SearchQueryValueException($"Invalid number '{Value}' for property '{PropertyName}'.", GetInvalidNumberMessage());
                return AddParameter(parameters, number);
            }

            switch (Operator)
            {
                case SearchOperator.NOT_MATCHING:
                    // Value picked in the list of existing values: exact comparison.
                    return (IsBool ? $"{prop} {(Value == "True" ? "!= true" : "== true")}" : (IsNumber ? $"{prop} != {numParam()}" : $"LinqUtils.GetObjAsString({prop}) != {strParam()}"));
                case SearchOperator.NOT_EQUALS:
                    // Value typed by the user: case and accent insensitive comparison for texts.
                    return (IsBool ? $"{prop} {(Value == "True" ? "!= true" : "== true")}" : (IsNumber ? $"{prop} != {numParam()}" : $"!LinqUtils.TextEquals(LinqUtils.GetObjAsString({prop}), {strParam()})"));
                case SearchOperator.STARTING_WITH:
                    return $"LinqUtils.TextStartsWith(LinqUtils.GetObjAsString({prop}), {strParam()})";
                case SearchOperator.ENDING_WITH:
                    return $"LinqUtils.TextEndsWith(LinqUtils.GetObjAsString({prop}), {strParam()})";
                case SearchOperator.CONTAINING:
                    return $"LinqUtils.TextContains(LinqUtils.GetObjAsString({prop}), {strParam()})";
                case SearchOperator.NOT_CONTAINING:
                    return $"!LinqUtils.TextContains(LinqUtils.GetObjAsString({prop}), {strParam()})";
                case SearchOperator.LOWER_THAN:
                    return $"{prop} < {(IsNumber ? numParam() : strParam())}";
                case SearchOperator.GREATER_THAN:
                    return $"{prop} > {(IsNumber ? numParam() : strParam())}";
                case SearchOperator.MATCHING:
                    // SearchOperator.MATCHING (value picked in the list of existing values: exact comparison).
                    return (IsBool ? $"{prop} {(Value == "True" ? "== true" : "!= true")}" : (IsNumber ? $"{prop} == {numParam()}" : $"LinqUtils.GetObjAsString({prop}) == {strParam()}"));
                default:
                    // SearchOperator.EQUALS : Value typed by the user: case and accent insensitive comparison for texts.
                    return (IsBool ? $"{prop} {(Value == "True" ? "== true" : "!= true")}" : (IsNumber ? $"{prop} == {numParam()}" : $"LinqUtils.TextEquals(LinqUtils.GetObjAsString({prop}), {strParam()})"));
            }
        }

        public static string? ToJson(SearchQueryPart? part)
        {
            if (part == null)
                return null;

            string? json = null;
            try { json = JsonSerializer.Serialize(part, Utils.IndentedJson); }
            catch (Exception ex) { json = null; Logger.Instance.Log($"Failed to serialize SearchQueryPart into JSON. Exception=[{ex}]", Logger.LogLevel.ERROR); }
            return json;
        }

        public static SearchQueryPart? FromJson(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            SearchQueryPart? part = null;
            try { part = JsonSerializer.Deserialize<SearchQueryPart>(json); }
            catch (Exception ex) { part = null; Logger.Instance.Log($"Failed to deserialize SearchQueryPart from JSON. Exception=[{ex}]", Logger.LogLevel.ERROR); }
            return part;
        }
    }

    public class SearchQuery
    {
        [JsonInclude]
        public List<SearchQueryPart> Parts { get; set; } = new List<SearchQueryPart>();

        public static SearchQuery? GetCopy(SearchQuery query)
        {
            if (query == null)
                return null;
            SearchQuery? copy = new SearchQuery();
            if (query.Parts != null && query.Parts.Count > 0)
                foreach (var part in query.Parts)
                    copy.Parts.Add(new SearchQueryPart()
                    {
                        Type = part.Type,
                        LogicalOperator = part.LogicalOperator,
                        PropertyName = part.PropertyName,
                        PropertyCleanName = part.PropertyCleanName,
                        Operator = part.Operator,
                        Value = part.Value,
                        Group = part.Group
                    });
            return copy;
        }

        public string ToExpression(List<object?> parameters)
        {
            if (Parts.Count <= 0)
                return string.Empty;

            string ret = string.Empty;
            int currentGroup = 0;
            for (int i = 0; i < Parts.Count; i++)
            {
                while (currentGroup > Parts[i].Group)
                {
                    ret += ")";
                    --currentGroup;
                }

                if (i > 0)
                    ret += Parts[i].LogicalOperator == LogicalOperator.OR ? " or " : " and ";

                while (currentGroup < Parts[i].Group)
                {
                    ret += "(";
                    ++currentGroup;
                }

                ret += Parts[i].ToExpression(parameters);
            }

            while (currentGroup > 0)
            {
                ret += ")";
                --currentGroup;
            }

            return ret;
        }

        public override string ToString()
        {
            if (Parts.Count <= 0)
                return string.Empty;

            string ret = string.Empty;
            int currentGroup = 0;
            for (int i = 0; i < Parts.Count; i++)
            {
                while (currentGroup > Parts[i].Group)
                {
                    ret += ")";
                    --currentGroup;
                }

                if (i > 0)
                    ret += Parts[i].LogicalOperator == LogicalOperator.OR ? $" {ASILang.Get("OperatorOR")} " : $" {ASILang.Get("OperatorAND")} ";

                while (currentGroup < Parts[i].Group)
                {
                    ret += "(";
                    ++currentGroup;
                }

                ret += Parts[i].PropertyCleanName;

                ret += $" {Utils.GetSearchOperatorAsString(Parts[i].Operator)} ";

                ret += Parts[i].Value;
            }

            while (currentGroup > 0)
            {
                ret += ")";
                --currentGroup;
            }

            return ret;
        }

        public static string? ToJson(SearchQuery? query)
        {
            if (query == null || query.Parts == null || query.Parts.Count <= 0)
                return null;

            string? json = null;
            try { json = JsonSerializer.Serialize(query, Utils.IndentedJson); }
            catch (Exception ex) { json = null; Logger.Instance.Log($"Failed to serialize SearchQuery into JSON. Exception=[{ex}]", Logger.LogLevel.ERROR); }
            return json;
        }

        public static SearchQuery? FromJson(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            SearchQuery? query = null;
            try { query = JsonSerializer.Deserialize<SearchQuery>(json); }
            catch (Exception ex) { query = null; Logger.Instance.Log($"Failed to deserialize SearchQuery from JSON. Exception=[{ex}]", Logger.LogLevel.ERROR); }
            return query;
        }
    }

    public class SearchQueries
    {
        [JsonInclude]
        public Dictionary<string, SearchQuery> Queries { get; set; } = new Dictionary<string, SearchQuery>();

        public static string? ToJson(SearchQueries? queries)
        {
            if (queries == null || queries.Queries == null || queries.Queries.Count <= 0)
                return null;

            string? json = null;
            try { json = JsonSerializer.Serialize(queries, Utils.IndentedJson); }
            catch (Exception ex) { json = null; Logger.Instance.Log($"Failed to serialize SearchQueries into JSON. Exception=[{ex}]", Logger.LogLevel.ERROR); }
            return json;
        }

        public static SearchQueries? FromJson(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return null;

            SearchQueries? queries = null;
            try { queries = JsonSerializer.Deserialize<SearchQueries>(json); }
            catch (Exception ex) { queries = null; Logger.Instance.Log($"Failed to deserialize SearchQueries from JSON. Exception=[{ex}]", Logger.LogLevel.ERROR); }
            return queries;
        }
    }

    public sealed partial class SearchBuilder : Window
    {
        public const int MAX_PROPERTY_VALUES = 300;

        public static SearchBuilder? _searchBuilder = null;

        public static SearchQueries? _queries = null;
        public static string? _savedQueriesFilePath = null;
        public static SearchQuery? _query = null;

        public AppWindow? _appWindow = null;
        public SearchType _searchType = SearchType.PAWNS;
        public Type _searchObjType = typeof(PlayerPawn);
        public SearchOperator _operator = SearchOperator.EQUALS;
        public int _currentGroup = 0;

        private Dictionary<string, string> _properties = new Dictionary<string, string>();

        public event PropertyChangedEventHandler? PropertyChanged;

        public SearchBuilder()
        {
            InitializeComponent();
            _searchBuilder = this;
            _appWindow = this.AppWindow;

            // Calculate page center.
            AdjustToSizeChange();

            // Hide system title bar.
            ExtendsContentIntoTitleBar = true;
            if (ExtendsContentIntoTitleBar == true)
                this._appWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;

            // Set title bar title.
            this.Title = $"{MainWindow._appName} v{Utils.GetVersionStr()} - {ASILang.Get("Filtering")}";
            TitleBarTextBlock.Text = $"{MainWindow._appName} v{Utils.GetVersionStr()} - {ASILang.Get("Filtering")}";

            // Set icon.
            if (_appWindow != null)
            {
                _appWindow.SetIcon(@"Assets\ASI.ico");
                _appWindow.SetTitleBarIcon(@"Assets\ASI.ico");
                _appWindow.SetTaskbarIcon(@"Assets\ASI.ico");
            }

            // Set window default size.
            AppWindow.Resize(new Windows.Graphics.SizeInt32(700, 500));
        }

        public void Initialize(SearchType type, SearchQuery? prefill = null)
        {
            this._searchType = type;
            this._searchObjType = GetTypeFromSearchType(type);
            // Fill query builder dropdown.
            FillPropertiesDropdown();
            // Init search statics.
            InitSearch(type, prefill);
            // Update queries dropdown.
            UpdateSavedSearchQueriesDropdownLocal();
        }

        public static void InitSearch(SearchType type, SearchQuery? prefill = null)
        {
            // Init current search query.
            if (prefill != null && prefill.Parts != null && prefill.Parts.Count > 0)
                _query = SearchQuery.GetCopy(prefill);
            else
                _query = new SearchQuery();
            if (type == SearchType.PAWNS)
                _savedQueriesFilePath = Utils.PlayerPawnSearchQueriesFilePath();
            else if (type == SearchType.DINOS)
                _savedQueriesFilePath = Utils.DinoSearchQueriesFilePath();
            else if (type == SearchType.STRUCTURES)
                _savedQueriesFilePath = Utils.StructureSearchQueriesFilePath();
            else if (type == SearchType.ITEMS)
                _savedQueriesFilePath = Utils.ItemSearchQueriesFilePath();
            else if (type == SearchType.PLAYERS)
                _savedQueriesFilePath = Utils.PlayerSearchQueriesFilePath();
            else if (type == SearchType.TRIBES)
                _savedQueriesFilePath = Utils.TribeSearchQueriesFilePath();
            else
                _savedQueriesFilePath = null;
            LoadSearchQueries();
            // Update saved search queries in main window.
            UpdateSavedSearchQueriesDropdownInMain(type);
        }

        private void page_SearchBuilder_SizeChanged(object sender, WindowSizeChangedEventArgs args)
        {
            AdjustToSizeChange();
        }

        private int _windowWidth = 0;
        public int WindowWidth
        {
            get { return _windowWidth; }
            set { _windowWidth = value; OnPropertyChanged(); }
        }
        private int _windowHeight = 0;
        public int WindowHeight
        {
            get { return _windowHeight; }
            set { _windowHeight = value; OnPropertyChanged(); }
        }

#pragma warning disable CS8625
        public void OnPropertyChanged([CallerMemberName] string name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
#pragma warning restore CS8625

        private void AdjustToSizeChange()
        {
            WindowWidth = Math.Max(1, Convert.ToInt32(Math.Round(this.Bounds.Width)) - 52);
            WindowHeight = Math.Max(1, Convert.ToInt32(Math.Round(this.Bounds.Height)) - 52);
        }

        private void FillPropertiesDropdown()
        {
            _properties.Clear();

            PropertyInfo[]? properties = _searchObjType.GetProperties(BindingFlags.Public | BindingFlags.Instance);
            if (properties != null && properties.Count() > 0)
            {
                List<string> toAdd = new List<string>();
                foreach (var p in properties)
                {
                    if (!string.IsNullOrEmpty(p.Name))
                    {
                        string? cleanName = GetCleanNameFromPropName(_searchType, p.Name);
                        if (!string.IsNullOrEmpty(cleanName))
                        {
                            toAdd.Add(cleanName);
                            _properties[cleanName] = p.Name;
                        }
                    }
                }
                if (toAdd.Count > 0)
                {
                    toAdd.Sort();
                    foreach (string cleanName in toAdd)
                        if (!string.IsNullOrEmpty(cleanName))
                            cbb_Property.Items.Add(cleanName);
                }
                toAdd.Clear();
            }
        }

        public static string? GetCleanNameFromPropName(SearchType type, string propName)
        {
            string? result = null;
            if (type == SearchType.PAWNS)
                result = PlayerPawnUtils.GetCleanNameFromPropertyName(propName);
            else if (type == SearchType.DINOS)
                result = DinoUtils.GetCleanNameFromPropertyName(propName);
            else if (type == SearchType.STRUCTURES)
                result = StructureUtils.GetCleanNameFromPropertyName(propName);
            else if (type == SearchType.ITEMS)
                result = ItemUtils.GetCleanNameFromPropertyName(propName);
            else if (type == SearchType.PLAYERS)
                result = PlayerUtils.GetCleanNameFromPropertyName(propName);
            else if (type == SearchType.TRIBES)
                result = TribeUtils.GetCleanNameFromPropertyName(propName);
            return result;
        }

        public static IEnumerable<object?>? GetData(SearchType type)
        {
            if (type == SearchType.DINOS)
                return SettingsPage._dinosData;
            else if (type == SearchType.STRUCTURES)
                return SettingsPage._structuresData;
            else if (type == SearchType.ITEMS)
                return SettingsPage._itemsData;
            else if (type == SearchType.PLAYERS)
                return SettingsPage._playersData;
            else if (type == SearchType.TRIBES)
                return SettingsPage._tribesData;
            else
                return SettingsPage._playerPawnsData;
        }

        private void SelectionChanged()
        {
            cbb_Value.Visibility = Visibility.Collapsed;
            tb_Value.Visibility = Visibility.Collapsed;
            cbb_Value.Items.Clear();
            if (_operator == SearchOperator.MATCHING || _operator == SearchOperator.NOT_MATCHING)
            {
                string? cleanPropertyName = Utils.GetComboBoxSelection(cbb_Property, false);
                if (!string.IsNullOrEmpty(cleanPropertyName) && _properties.ContainsKey(cleanPropertyName))
                {
                    PropertyInfo? property = Utils.GetProperty(_searchObjType, _properties[cleanPropertyName]);
                    List<string> propertyValues = Utils.GetPropertyValues(GetData(_searchType), property, MAX_PROPERTY_VALUES);
                    if (propertyValues.Count > 0)
                    {
                        propertyValues.Sort();
                        foreach (string val in propertyValues)
                            if (!string.IsNullOrEmpty(val))
                                cbb_Value.Items.Add(val);
                    }
                }
                cbb_Value.Visibility = Visibility.Visible;
            }
            else
                tb_Value.Visibility = Visibility.Visible;
        }

        private void cbb_Operator_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string? selected = Utils.GetComboBoxSelection(sender, true);
            if (string.IsNullOrEmpty(selected))
                return;

            _operator = Utils.GetSearchOperatorFromString(selected);

            SelectionChanged();
        }

        private void cbb_Property_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            cbb_Operator.IsEnabled = true;
            cbi_GreaterThan.IsEnabled = true;
            cbi_LowerThan.IsEnabled = true;
            string? cleanPropertyName = Utils.GetComboBoxSelection(cbb_Property, false);
            if (!string.IsNullOrEmpty(cleanPropertyName) && _properties.ContainsKey(cleanPropertyName))
            {
                PropertyInfo? property = Utils.GetProperty(_searchObjType, _properties[cleanPropertyName]);
                if (property != null)
                {
                    string propertyType = property.PropertyType.ToString();
                    if (!string.IsNullOrEmpty(propertyType))
                    {
                        bool isNumber = false;
                        if (string.Compare(propertyType, "System.Boolean", StringComparison.InvariantCulture) == 0 ||
                            string.Compare(propertyType, "System.Nullable`1[System.Boolean]", StringComparison.InvariantCulture) == 0)
                        {
                            cbb_Operator.SelectedIndex = 0; // Set operator to "Matching".
                            cbb_Operator.IsEnabled = false;
                        }
                        else if (string.Compare(propertyType, "System.Int32", StringComparison.InvariantCulture) == 0 ||
                            string.Compare(propertyType, "System.Int64", StringComparison.InvariantCulture) == 0 ||
                            string.Compare(propertyType, "System.Single", StringComparison.InvariantCulture) == 0 ||
                            string.Compare(propertyType, "System.Double", StringComparison.InvariantCulture) == 0 ||
                            string.Compare(propertyType, "System.Nullable`1[System.Int32]", StringComparison.InvariantCulture) == 0 ||
                            string.Compare(propertyType, "System.Nullable`1[System.Int64]", StringComparison.InvariantCulture) == 0 ||
                            string.Compare(propertyType, "System.Nullable`1[System.Single]", StringComparison.InvariantCulture) == 0 ||
                            string.Compare(propertyType, "System.Nullable`1[System.Double]", StringComparison.InvariantCulture) == 0)
                        {
                            isNumber = true;
                        }
                        if (!isNumber)
                        {
                            if (cbb_Operator.SelectedIndex == 8 || cbb_Operator.SelectedIndex == 9) // GreaterThan or LowerThan currently selected.
                                cbb_Operator.SelectedIndex = 2; // Set operator to "Equals".
                            cbi_GreaterThan.IsEnabled = false;
                            cbi_LowerThan.IsEnabled = false;
                        }
                    }
                }
            }

            SelectionChanged();
        }

        private void btn_StartGroup_Click(object sender, RoutedEventArgs e)
        {
            ++_currentGroup;
            btn_EndGroup.IsEnabled = true;
            tb_CurrentGroupLabelValue.Text = _currentGroup.ToString(CultureInfo.InvariantCulture);
        }

        private void btn_EndGroup_Click(object sender, RoutedEventArgs e)
        {
            --_currentGroup;
            if (_currentGroup == 0)
                btn_EndGroup.IsEnabled = false;
            tb_CurrentGroupLabelValue.Text = _currentGroup.ToString(CultureInfo.InvariantCulture);
        }

        private void UpdateBtnsStates()
        {
            bool hasQueryParts = (_query != null && _query.Parts != null && _query.Parts.Count > 0);
            if (cbb_LogicalOperator.Visibility == Visibility.Collapsed && hasQueryParts)
                cbb_LogicalOperator.SelectedIndex = 0; // Defaults to AND operator.
            cbb_LogicalOperator.Visibility = hasQueryParts ? Visibility.Visible : Visibility.Collapsed;
            btn_RemovePreviouslyAdded.IsEnabled = hasQueryParts;
        }

        public void UpdateBtnsStatesDispatched() => this.DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Normal, () => UpdateBtnsStates());

        private void btn_Add_Click(object sender, RoutedEventArgs e)
        {
            string? cleanPropertyName = Utils.GetComboBoxSelection(cbb_Property, false);
            if (string.IsNullOrEmpty(cleanPropertyName) || !_properties.ContainsKey(cleanPropertyName))
                return;
            string? value = (_operator == SearchOperator.MATCHING || _operator == SearchOperator.NOT_MATCHING) ? cbb_Value.SelectedItem?.ToString() : tb_Value.Text;
            if (string.IsNullOrEmpty(value))
                return;
            if (_query == null)
                return;

            string? logicalOperator = Utils.GetComboBoxSelection(cbb_LogicalOperator, true);
            LogicalOperator lo = (!string.IsNullOrEmpty(logicalOperator) && string.Compare(logicalOperator, ASILang.Get("OperatorOR"), StringComparison.InvariantCulture) == 0) ? LogicalOperator.OR : LogicalOperator.AND;

            SearchQueryPart newPart = new SearchQueryPart()
            {
                Type = _searchType,
                LogicalOperator = lo,
                PropertyName = _properties[cleanPropertyName],
                PropertyCleanName = cleanPropertyName,
                Operator = _operator,
                Value = value,
                Group = _currentGroup
            };
            // Refuse invalid numbers right away.
            if (newPart.UsesNumberValue && !SearchQueryPart.TryParseNumber(value, newPart.NumberType, out _))
            {
                SearchBuilder.ShowToast(newPart.GetInvalidNumberMessage(), BackgroundColor.ERROR);
                return;
            }
            _query.Parts.Add(newPart);

            UpdateBtnsStates();
            ShowQuery();
        }

        public static IEnumerable<object>? DoSearchQuery(SearchType type, bool showToastsInMainWindow)
        {
            if (_query == null || _query.Parts == null || _query.Parts.Count <= 0)
            {
                if (showToastsInMainWindow)
                    MainWindow.ShowToast(ASILang.Get("EmptyFilter"), BackgroundColor.WARNING);
                else
                    SearchBuilder.ShowToast(ASILang.Get("EmptyFilter"), BackgroundColor.WARNING);
                return null;
            }

            string expression = string.Empty;
            List<object?> parameters = new List<object?>();
            IEnumerable<object>? results = null;
            try
            {
                expression = $"x => {_query.ToExpression(parameters)}";
                object?[] args = parameters.ToArray();
                if (type == SearchType.DINOS)
                {
                    if (SettingsPage._dinosData != null)
                        results = SettingsPage._dinosData.AsQueryable().Where(expression, args);
                }
                else if (type == SearchType.STRUCTURES)
                {
                    if (SettingsPage._structuresData != null)
                        results = SettingsPage._structuresData.AsQueryable().Where(expression, args);
                }
                else if (type == SearchType.ITEMS)
                {
                    if (SettingsPage._itemsData != null)
                        results = SettingsPage._itemsData.AsQueryable().Where(expression, args);
                }
                else if (type == SearchType.PLAYERS)
                {
                    if (SettingsPage._playersData != null)
                        results = SettingsPage._playersData.AsQueryable().Where(expression, args);
                }
                else if (type == SearchType.TRIBES)
                {
                    if (SettingsPage._tribesData != null)
                        results = SettingsPage._tribesData.AsQueryable().Where(expression, args);
                }
                else
                {
                    if (SettingsPage._playerPawnsData != null)
                        results = SettingsPage._playerPawnsData.AsQueryable().Where(expression, args);
                }
            }
            catch (SearchQueryValueException ex) when (!string.IsNullOrEmpty(ex.UserMessage))
            {
                Logger.Instance.Log($"{ASILang.Get("FilteringError")} {ex.Message}", Logger.LogLevel.WARNING);
                if (showToastsInMainWindow)
                    MainWindow.ShowToast(ex.UserMessage, BackgroundColor.ERROR);
                else
                    SearchBuilder.ShowToast(ex.UserMessage, BackgroundColor.ERROR);
                results = null;
            }
            catch (Exception ex)
            {
                string parametersStr = string.Join(", ", parameters.Select((v, idx) => $"@{idx.ToString(CultureInfo.InvariantCulture)}=[{Convert.ToString(v, CultureInfo.InvariantCulture)}]"));
                Logger.Instance.Log($"{ASILang.Get("FilteringError")} Expression=[{expression}] Parameters=[{parametersStr}] Exception=[{ex}]", Logger.LogLevel.ERROR);
                if (showToastsInMainWindow)
                    MainWindow.ShowToast($"{ASILang.Get("FilteringError")} {ASILang.Get("SeeLogsForDetails")}", BackgroundColor.ERROR);
                else
                    SearchBuilder.ShowToast($"{ASILang.Get("FilteringError")} {ASILang.Get("SeeLogsForDetails")}", BackgroundColor.ERROR);
                results = null;
            }
            return results;
        }

        private void btn_TryQuery_Click(object sender, RoutedEventArgs e) => DoSearchQuery(_searchType, false);

        private void ShowQuery() => Utils.FormatQuery(ref sp_QueryDisplay, _query, true, true, _searchType, _searchObjType);

        public void ShowQueryDispatched() => this.DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Normal, () => ShowQuery());

        private void ShowNotificationMsg(string msg, BackgroundColor color = BackgroundColor.DEFAULT, int duration = 3000)
        {
            if (!PopupNotification.IsOpen)
            {
                switch (color)
                {
                    case BackgroundColor.DEFAULT:
                        b_innerPopupNotification.Background = Utils._grayNotificationBackground;
                        break;
                    case BackgroundColor.SUCCESS:
                        b_innerPopupNotification.Background = Utils._greenNotificationBackground;
                        break;
                    case BackgroundColor.WARNING:
                        b_innerPopupNotification.Background = Utils._orangeNotificationBackground;
                        break;
                    case BackgroundColor.ERROR:
                        b_innerPopupNotification.Background = Utils._redNotificationBackground;
                        break;
                    default:
                        b_innerPopupNotification.Background = Utils._grayNotificationBackground;
                        break;
                }
                tb_popupNotificationMsg.Text = msg;
                PopupNotification.IsOpen = true;

                FadeInStoryboard.Begin();
                this.DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Normal, async () =>
                {
                    await Task.Delay(duration - 600);
                    try { FadeOutStoryboard.Begin(); }
                    catch (Exception ignoredEx) { Utils.LogIgnoredException("SearchBuilder.ShowNotificationMsg", ignoredEx); }
                    await Task.Delay(600);
                    bool isOpen = false;
                    try { isOpen = PopupNotification.IsOpen; }
                    catch { isOpen = false; }
                    if (isOpen)
                    {
                        try { b_popupNotification.Opacity = 0; }
                        catch (Exception ignoredEx) { Utils.LogIgnoredException("SearchBuilder.ShowNotificationMsg", ignoredEx); }
                        try { PopupNotification.IsOpen = false; }
                        catch (Exception ignoredEx) { Utils.LogIgnoredException("SearchBuilder.ShowNotificationMsg", ignoredEx); }
                    }
                });
            }
        }

        public static Type GetTypeFromSearchType(SearchType type)
        {
            if (type == SearchType.DINOS)
                return typeof(Dino);
            else if (type == SearchType.STRUCTURES)
                return typeof(Structure);
            else if (type == SearchType.ITEMS)
                return typeof(Item);
            else if (type == SearchType.PLAYERS)
                return typeof(Player);
            else if (type == SearchType.TRIBES)
                return typeof(Tribe);
            else
                return typeof(PlayerPawn);
        }

        public static void ShowToast(string msg, BackgroundColor color = BackgroundColor.DEFAULT, int duration = 4000)
        {
            if (duration < 1100)
                duration = 1100;
#pragma warning disable CS1998
            if (SearchBuilder._searchBuilder != null)
                SearchBuilder._searchBuilder.DispatcherQueue.TryEnqueue(Microsoft.UI.Dispatching.DispatcherQueuePriority.Normal, async () =>
                {
                    SearchBuilder._searchBuilder.ShowNotificationMsg(msg, color, duration);
                });
#pragma warning restore CS1998
        }

        private void btn_SaveQuery_Click(object sender, RoutedEventArgs e)
        {
            if (SaveQueryPopup.IsOpen)
                return;
            if (_query == null || _query.Parts == null || _query.Parts.Count <= 0)
            {
                ShowNotificationMsg($"{ASILang.Get("EmptyFilter")} {ASILang.Get("NothingToSave")}", BackgroundColor.WARNING);
                return;
            }

            SaveQueryPopup.IsOpen = true;
        }

        private void btn_CloseQueryBuilder_Click(object sender, RoutedEventArgs e) => this.Close();

        private void btn_LoadQuery_Click(object sender, RoutedEventArgs e)
        {
            string? selected = Utils.GetComboBoxSelection(cbb_ExistingQueries, false);
            if (string.IsNullOrWhiteSpace(selected))
            {
                ShowNotificationMsg(ASILang.Get("NoFilterSelected"), BackgroundColor.WARNING);
                return;
            }
            if (_queries != null && _queries.Queries != null && _queries.Queries.ContainsKey(selected) && _queries.Queries[selected] != null)
            {
                _query = _queries.Queries[selected];
                ShowNotificationMsg(ASILang.Get("FilterLoaded"), BackgroundColor.SUCCESS);
                ShowQuery();
            }
            else
            {
                ShowNotificationMsg(ASILang.Get("FilterNotFound"), BackgroundColor.WARNING);
                return;
            }
        }

        private void tb_SearchQueryName_TextChanged(object sender, TextChangedEventArgs e)
        {
            btn_SaveSearchQuery.IsEnabled = (tb_SearchQueryName.Text.Length > 0);
        }

        private static void UpdateSavedSearchQueriesDropdownInMain(SearchType type)
        {
            if (type == SearchType.PAWNS)
            {
                if (PlayerPawnsPage._page != null)
                    PlayerPawnsPage._page.UpdateSavedSearchQueriesDropdown();
            }
            else if (type == SearchType.DINOS)
            {
                if (DinosPage._page != null)
                    DinosPage._page.UpdateSavedSearchQueriesDropdown();
            }
            else if (type == SearchType.STRUCTURES)
            {
                if (StructuresPage._page != null)
                    StructuresPage._page.UpdateSavedSearchQueriesDropdown();
            }
            else if (type == SearchType.ITEMS)
            {
                if (ItemsPage._page != null)
                    ItemsPage._page.UpdateSavedSearchQueriesDropdown();
            }
            else if (type == SearchType.PLAYERS)
            {
                if (PlayersPage._page != null)
                    PlayersPage._page.UpdateSavedSearchQueriesDropdown();
            }
            else if (type == SearchType.TRIBES)
            {
                if (TribesPage._page != null)
                    TribesPage._page.UpdateSavedSearchQueriesDropdown();
            }
        }

        private void UpdateSavedSearchQueriesDropdownLocal()
        {
            // Update dropdown in SearchBuilder
            cbb_ExistingQueries.Items.Clear();
            if (_queries != null && _queries.Queries != null && _queries.Queries.Count > 0)
                foreach (var q in _queries.Queries)
                    cbb_ExistingQueries.Items.Add(q.Key);
        }

        public static void LoadSearchQueries()
        {
            if (_queries != null)
                _queries.Queries.Clear();
            _queries = null;

            if (!string.IsNullOrWhiteSpace(_savedQueriesFilePath) && File.Exists(_savedQueriesFilePath))
            {
                string? savedQueriesTxt = null;
                try { savedQueriesTxt = File.ReadAllText(_savedQueriesFilePath, Encoding.UTF8); }
                catch (Exception ex) { savedQueriesTxt = null; Logger.Instance.Log($"Failed to read file content at '{_savedQueriesFilePath}'. Exception=[{ex}]", Logger.LogLevel.ERROR); }
                if (!string.IsNullOrWhiteSpace(savedQueriesTxt))
                    _queries = SearchQueries.FromJson(savedQueriesTxt);
                // LEGACY MIGRATION (can be removed in the future, see Utils.MigrateLegacyPropertyName): old property names in saved queries.
                if (_queries?.Queries != null)
                    foreach (SearchQuery query in _queries.Queries.Values)
                        if (query?.Parts != null)
                            foreach (SearchQueryPart part in query.Parts)
                                if (part != null)
                                {
                                    part.PropertyName = Utils.MigrateLegacyPropertyName(part.PropertyName);
                                    part.PropertyCleanName = Utils.MigrateLegacyPropertyName(part.PropertyCleanName);
                                }
            }
        }

        public static bool SaveSearchQueries()
        {
            if (!string.IsNullOrWhiteSpace(_savedQueriesFilePath))
            {
                string? queriesJson = SearchQueries.ToJson(_queries);
                if (queriesJson != null)
                {
                    try { Utils.WriteAllTextAtomic(_savedQueriesFilePath, queriesJson); return true; }
                    catch (Exception ex) { Logger.Instance.Log($"Failed to save search queries to '{_savedQueriesFilePath}'. Exception=[{ex}]", Logger.LogLevel.ERROR); }
                }
            }
            return false;
        }

        private void CloseSaveSearchQueryPopup()
        {
            if (SaveQueryPopup.IsOpen)
            {
                tb_SearchQueryName.Text = string.Empty;
                btn_SaveSearchQuery.IsEnabled = false;
                SaveQueryPopup.IsOpen = false;
            }
        }

        private void SavedSearchQueriesChanged(bool closeSaveSearchQueryPopup)
        {
            UpdateSavedSearchQueriesDropdownLocal();
            UpdateSavedSearchQueriesDropdownInMain(_searchType);
            if (SaveSearchQueries())
            {
                ShowNotificationMsg($"{ASILang.Get("FilterSaved")}", BackgroundColor.SUCCESS);
                if (closeSaveSearchQueryPopup)
                    CloseSaveSearchQueryPopup();
            }
            else
                ShowNotificationMsg($"{ASILang.Get("SaveFilterFailed")} {ASILang.Get("SeeLogsForDetails")}", BackgroundColor.ERROR);
        }

        public void ModifyQuerySearchOperator(int partId, SearchOperator newSearchOperator)
        {
            if (_query == null || _query.Parts == null || partId >= _query.Parts.Count)
                return;

            SearchOperator prevSearchOperator = _query.Parts[partId].Operator;
            bool wasMatchingOperator = (prevSearchOperator == SearchOperator.MATCHING || prevSearchOperator == SearchOperator.NOT_MATCHING);
            bool becomesMatchingOperator = (newSearchOperator == SearchOperator.MATCHING || newSearchOperator == SearchOperator.NOT_MATCHING);

            _query.Parts[partId].Operator = newSearchOperator;

            if ((wasMatchingOperator && !becomesMatchingOperator) || (!wasMatchingOperator && becomesMatchingOperator))
                Utils.FormatQuery(ref sp_QueryDisplay, _query, true, true, _searchType, _searchObjType);

#if DEBUG
            ShowNotificationMsg($"Changed operator for query part {partId}.", BackgroundColor.SUCCESS, 1500);
#endif
        }

        public void ModifyQueryValue(int partId, string newValue)
        {
            if (_query == null || _query.Parts == null || partId >= _query.Parts.Count)
                return;

            _query.Parts[partId].Value = newValue;

#if DEBUG
            ShowNotificationMsg($"Changed value for query part {partId}.", BackgroundColor.SUCCESS, 1500);
#endif
        }

        public void ModifyQueryLogicalOperator(int partId, LogicalOperator newLogicalOperator)
        {
            if (_query == null || _query.Parts == null || partId >= _query.Parts.Count)
                return;

            _query.Parts[partId].LogicalOperator = newLogicalOperator;

#if DEBUG
            ShowNotificationMsg($"Changed logical operator for query part {partId}.", BackgroundColor.SUCCESS, 1500);
#endif
        }

        public void RemoveQueryPart(int partId)
        {
            if (_query == null || _query.Parts == null || partId >= _query.Parts.Count)
                return;

            if (_query.Parts.Count <= 1)
            {
                ShowNotificationMsg(ASILang.Get("FilterRequiresOneCondition"), BackgroundColor.ERROR, 3000);
                return;
            }

            _query.Parts.RemoveAt(partId);
            Utils.FormatQuery(ref sp_QueryDisplay, _query, true, true, _searchType, _searchObjType);

#if DEBUG
            ShowNotificationMsg($"Removed query part {partId}.", BackgroundColor.SUCCESS, 1500);
#endif
        }

        private void btn_SaveSearchQuery_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_SearchQueryName.Text))
            {
                ShowNotificationMsg(ASILang.Get("EmptyFilterNameError"), BackgroundColor.WARNING);
                return;
            }
            if (_queries != null && _queries.Queries != null && _queries.Queries.ContainsKey(tb_SearchQueryName.Text))
            {
                ShowNotificationMsg(ASILang.Get("FilterNameAlreadyExists"), BackgroundColor.WARNING);
                return;
            }
            if (_query == null)
                return;

            if (_queries == null)
                _queries = new SearchQueries();
            if (_queries.Queries == null)
                _queries.Queries = new Dictionary<string, SearchQuery>();
            _queries.Queries.Add(tb_SearchQueryName.Text, _query);
            SavedSearchQueriesChanged(true);
        }

        private void btn_CancelSaveSearchQuery_Click(object sender, RoutedEventArgs e) => CloseSaveSearchQueryPopup();

        private void cbb_ExistingQueries_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string? selected = Utils.GetComboBoxSelection(cbb_ExistingQueries, false);
            if (!string.IsNullOrWhiteSpace(selected) && _queries != null && _queries.Queries != null && _queries.Queries.ContainsKey(selected))
            {
                btn_LoadQuery.IsEnabled = true;
                btn_DeleteQuery.IsEnabled = true;
            }
            else
            {
                btn_LoadQuery.IsEnabled = false;
                btn_DeleteQuery.IsEnabled = false;
            }
        }

        private void btn_DeleteQuery_Click(object sender, RoutedEventArgs e)
        {
            string? selected = Utils.GetComboBoxSelection(cbb_ExistingQueries, false);
            if (!string.IsNullOrWhiteSpace(selected) && _queries != null && _queries.Queries != null && _queries.Queries.ContainsKey(selected))
            {
                _queries.Queries.Remove(selected);
                SavedSearchQueriesChanged(false);
            }
            else
                ShowNotificationMsg(ASILang.Get("FilterNotFound"), BackgroundColor.WARNING);
        }

        private void page_SearchBuilder_Closed(object sender, WindowEventArgs args)
        {
            _query = null;
            _searchBuilder = null;
        }

        private void btn_RemovePreviouslyAdded_Click(object sender, RoutedEventArgs e)
        {
            if (_query == null || _query.Parts == null || _query.Parts.Count <= 0)
            {
                UpdateBtnsStates();
                return;
            }

            _query.Parts.RemoveAt(_query.Parts.Count - 1);

            UpdateBtnsStates();
            ShowQuery();
        }

        private void btn_ApplyQuery_Click(object sender, RoutedEventArgs e)
        {
            if (_query == null || _query.Parts == null || _query.Parts.Count <= 0)
            {
                SearchBuilder.ShowToast(ASILang.Get("EmptyFilter"), BackgroundColor.WARNING);
                return;
            }

            if (_searchType == SearchType.PAWNS)
                PlayerPawnsPage.ApplyCurrentQuery();
            else if (_searchType == SearchType.DINOS)
                DinosPage.ApplyCurrentQuery();
            else if (_searchType == SearchType.STRUCTURES)
                StructuresPage.ApplyCurrentQuery();
            else if (_searchType == SearchType.ITEMS)
                ItemsPage.ApplyCurrentQuery();
            else if (_searchType == SearchType.PLAYERS)
                PlayersPage.ApplyCurrentQuery();
            else if (_searchType == SearchType.TRIBES)
                TribesPage.ApplyCurrentQuery();
            else
            {
                SearchBuilder.ShowToast(ASILang.Get("PageNotFound"), BackgroundColor.WARNING);
                return;
            }
        }
    }
}
