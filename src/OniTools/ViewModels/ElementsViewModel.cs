using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OniTools.Models;
using OniTools.Services;

namespace OniTools.ViewModels;

public enum ElementSortField
{
    Name,
    ThermalConductivity,
    SpecificHeatCapacity,
    RadiationAbsorption,
    HighTemp,
    LowTemp,
    OverheatMod,
    DecorMod
}

public sealed partial class ElementsViewModel : ViewModelBase
{
    private readonly ElementCatalogService _catalog;
    private readonly Action<OniElement>? _sendToThermalCallback;
    private readonly bool _initialized;

    public ObservableCollection<OniElement> FilteredElements { get; } = [];
    public ObservableCollection<SelectableTagItem> AvailableTags { get; } = [];
    public ObservableCollection<NumericFilterRule> NumericRules { get; } = [];

    public IReadOnlyList<FieldOption<TagMatchMode>> TagMatchModeOptions { get; } =
    [
        new(TagMatchMode.MatchAll, "满足全部标签 (AND)"),
        new(TagMatchMode.MatchAny, "满足任一标签 (OR)"),
        new(TagMatchMode.Exclude, "排除所选标签 (NOT)")
    ];

    public IReadOnlyList<FieldOption<ElementSortField>> SortFieldOptions { get; } =
    [
        new(ElementSortField.ThermalConductivity, "热导率 (TC)"),
        new(ElementSortField.SpecificHeatCapacity, "比热容 (SHC)"),
        new(ElementSortField.RadiationAbsorption, "辐射吸收率"),
        new(ElementSortField.HighTemp, "熔点 / 沸点"),
        new(ElementSortField.LowTemp, "凝固 / 液化点"),
        new(ElementSortField.OverheatMod, "过热加成"),
        new(ElementSortField.DecorMod, "装饰加成"),
        new(ElementSortField.Name, "名称")
    ];

    public IReadOnlyList<FieldOption<ElementState?>> StateFilterOptions { get; } =
    [
        new(null, "全部物态"),
        new(ElementState.Solid, "固体"),
        new(ElementState.Liquid, "液体"),
        new(ElementState.Gas, "气体")
    ];

    public IReadOnlyList<FieldOption<ElementState>> EditStateOptions { get; } =
    [
        new(ElementState.Solid, "固体"),
        new(ElementState.Liquid, "液体"),
        new(ElementState.Gas, "气体")
    ];

    [ObservableProperty]
    public partial string SearchText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string NewCustomTagText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial FieldOption<ElementState?> SelectedStateOption { get; set; }

    [ObservableProperty]
    public partial FieldOption<TagMatchMode> SelectedTagMatchMode { get; set; }

    [ObservableProperty]
    public partial FieldOption<ElementSortField> SelectedSortField { get; set; }

    [ObservableProperty]
    public partial bool SortDescending { get; set; } = true;

    [ObservableProperty]
    public partial OniElement? SelectedElement { get; set; }

    [ObservableProperty]
    public partial bool IsFilterPanelExpanded { get; set; } = true;

    [ObservableProperty]
    public partial string StatusBanner { get; set; } = string.Empty;

    // ==================== 物质编辑 / 新增表单状态 ====================
    [ObservableProperty]
    public partial bool IsEditingElement { get; set; }

    [ObservableProperty]
    public partial bool IsCreatingNewElement { get; set; }

    [ObservableProperty]
    public partial string EditId { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string EditName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string EditEnglishName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial FieldOption<ElementState> EditStateOption { get; set; }

    [ObservableProperty]
    public partial string EditCategory { get; set; } = "自定义";

    [ObservableProperty]
    public partial string EditTagsText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial double EditSpecificHeatCapacity { get; set; } = 1.0;

    [ObservableProperty]
    public partial double EditThermalConductivity { get; set; } = 1.0;

    [ObservableProperty]
    public partial double EditRadiationAbsorptionPercent { get; set; } = 75.0;

    [ObservableProperty]
    public partial string EditLowTempText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string EditHighTempText { get; set; } = string.Empty;

    [ObservableProperty]
    public partial double EditOverheatMod { get; set; }

    [ObservableProperty]
    public partial double EditDecorModPercent { get; set; }

    [ObservableProperty]
    public partial double EditDefaultMass { get; set; } = 1000.0;

    [ObservableProperty]
    public partial string EditColorHex { get; set; } = "#38BDF8";

    public string ConfigFilePath => _catalog.ConfigFilePath;
    public int TotalCount => _catalog.Elements.Count;
    public int FilteredCount => FilteredElements.Count;
    public int ActiveTagCount => AvailableTags.Count(t => t.IsSelected);
    public int ActiveNumericRuleCount => NumericRules.Count(r => r.IsEnabled);
    public bool HasSelectedElement => SelectedElement is not null;
    public bool ShowDetailView => HasSelectedElement && !IsEditingElement;
    public string EditorTitle => IsCreatingNewElement ? "新增自定义物质" : $"编辑物质：{EditName}";
    public string SortDirectionLabel => SortDescending ? "↓ 从大到小" : "↑ 从小到大";

    public string FilterSummaryText => $"当前显示 {FilteredCount} / {TotalCount} 种物质" +
        (ActiveTagCount > 0 ? $" · 已选 {ActiveTagCount} 个标签" : string.Empty) +
        (ActiveNumericRuleCount > 0 ? $" · {ActiveNumericRuleCount} 条数值条件" : string.Empty) +
        $" · 配置文件：{Path.GetFileName(ConfigFilePath)}";

    public ElementsViewModel(ElementCatalogService catalog, Action<OniElement>? sendToThermalCallback = null)
    {
        _catalog = catalog;
        _sendToThermalCallback = sendToThermalCallback;
        SelectedStateOption = StateFilterOptions[0];
        SelectedTagMatchMode = TagMatchModeOptions[0];
        SelectedSortField = SortFieldOptions[0];
        EditStateOption = EditStateOptions[0];

        _catalog.CatalogChanged += OnCatalogChanged;
        RebuildTagsPreservingSelection();

        _initialized = true;
        ApplyFiltersAndSort();
        SelectedElement = FilteredElements.FirstOrDefault();
        StatusBanner = $"已从本地可配置数据加载 {TotalCount} 种物质（支持直接编辑、新增或导入缺氧原生 YAML）";
    }

    partial void OnSearchTextChanged(string value) => ApplyFiltersAndSort();
    partial void OnSelectedStateOptionChanged(FieldOption<ElementState?> value) => ApplyFiltersAndSort();
    partial void OnSelectedTagMatchModeChanged(FieldOption<TagMatchMode> value) => ApplyFiltersAndSort();
    partial void OnSelectedSortFieldChanged(FieldOption<ElementSortField> value) => ApplyFiltersAndSort();
    partial void OnSortDescendingChanged(bool value)
    {
        OnPropertyChanged(nameof(SortDirectionLabel));
        ApplyFiltersAndSort();
    }

    partial void OnSelectedElementChanged(OniElement? value)
    {
        OnPropertyChanged(nameof(HasSelectedElement));
        OnPropertyChanged(nameof(ShowDetailView));
    }

    partial void OnIsEditingElementChanged(bool value)
    {
        OnPropertyChanged(nameof(ShowDetailView));
        OnPropertyChanged(nameof(EditorTitle));
    }

    partial void OnIsCreatingNewElementChanged(bool value) => OnPropertyChanged(nameof(EditorTitle));

    private void OnCatalogChanged(object? sender, EventArgs e)
    {
        if (!_initialized)
        {
            return;
        }

        RebuildTagsPreservingSelection();
        ApplyFiltersAndSort();
    }

    private void RebuildTagsPreservingSelection()
    {
        var previouslySelected = AvailableTags
            .Where(t => t.IsSelected)
            .Select(t => t.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var customTags = AvailableTags
            .Where(t => t.IsCustom)
            .ToList();

        foreach (var item in AvailableTags)
        {
            item.PropertyChanged -= OnTagItemPropertyChanged;
        }
        AvailableTags.Clear();

        foreach (var custom in customTags)
        {
            var matchCount = _catalog.Elements.Count(e => ElementMatchesTag(e, custom.Name));
            var recreated = new SelectableTagItem(custom.Name, matchCount, isCustom: true)
            {
                IsSelected = previouslySelected.Contains(custom.Name)
            };
            recreated.PropertyChanged += OnTagItemPropertyChanged;
            AvailableTags.Add(recreated);
        }

        foreach (var (tag, count) in _catalog.GetAllTagCounts())
        {
            if (AvailableTags.Any(t => string.Equals(t.Name, tag, StringComparison.OrdinalIgnoreCase)))
            {
                continue;
            }

            var item = new SelectableTagItem(tag, count)
            {
                IsSelected = previouslySelected.Contains(tag)
            };
            item.PropertyChanged += OnTagItemPropertyChanged;
            AvailableTags.Add(item);
        }
    }

    private void OnTagItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(SelectableTagItem.IsSelected))
        {
            ApplyFiltersAndSort();
        }
    }

    private void OnNumericRulePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        ApplyFiltersAndSort();
    }

    [RelayCommand]
    private void ToggleSortDirection() => SortDescending = !SortDescending;

    [RelayCommand]
    private void AddCustomTag()
    {
        var text = NewCustomTagText.Trim();
        if (string.IsNullOrEmpty(text))
        {
            return;
        }

        var existing = AvailableTags.FirstOrDefault(t => string.Equals(t.Name, text, StringComparison.OrdinalIgnoreCase));
        if (existing is not null)
        {
            existing.IsSelected = true;
            NewCustomTagText = string.Empty;
            return;
        }

        var matchCount = _catalog.Elements.Count(e => ElementMatchesTag(e, text));
        var item = new SelectableTagItem(text, matchCount, isCustom: true) { IsSelected = true };
        item.PropertyChanged += OnTagItemPropertyChanged;
        AvailableTags.Insert(0, item);
        NewCustomTagText = string.Empty;
        ApplyFiltersAndSort();
    }

    [RelayCommand]
    private void RemoveCustomTag(SelectableTagItem? item)
    {
        if (item is null || !item.IsCustom)
        {
            return;
        }

        item.PropertyChanged -= OnTagItemPropertyChanged;
        AvailableTags.Remove(item);
        ApplyFiltersAndSort();
    }

    [RelayCommand]
    private void AddNumericRule()
    {
        var rule = new NumericFilterRule();
        rule.PropertyChanged += OnNumericRulePropertyChanged;
        NumericRules.Add(rule);
        ApplyFiltersAndSort();
    }

    [RelayCommand]
    private void RemoveNumericRule(NumericFilterRule? rule)
    {
        if (rule is null)
        {
            return;
        }

        rule.PropertyChanged -= OnNumericRulePropertyChanged;
        NumericRules.Remove(rule);
        ApplyFiltersAndSort();
    }

    [RelayCommand]
    private void ClearAllFilters()
    {
        SearchText = string.Empty;
        SelectedStateOption = StateFilterOptions[0];
        SelectedTagMatchMode = TagMatchModeOptions[0];

        foreach (var tag in AvailableTags)
        {
            tag.IsSelected = false;
        }

        foreach (var rule in NumericRules)
        {
            rule.PropertyChanged -= OnNumericRulePropertyChanged;
        }
        NumericRules.Clear();

        ApplyFiltersAndSort();
    }

    [RelayCommand]
    private void SendSelectedToThermalCalculator()
    {
        if (SelectedElement is not null)
        {
            _sendToThermalCallback?.Invoke(SelectedElement);
        }
    }

    // ==================== 物质配置与编辑命令 ====================

    [RelayCommand]
    private void BeginAddElement()
    {
        IsCreatingNewElement = true;
        EditId = $"Custom_{DateTime.Now:HHmmss}";
        EditName = "自定义物质";
        EditEnglishName = "Custom Element";
        EditStateOption = EditStateOptions[1]; // 默认液体方便添加
        EditCategory = "自定义液体";
        EditTagsText = "液体, 自定义";
        EditSpecificHeatCapacity = 1.5;
        EditThermalConductivity = 1.0;
        EditRadiationAbsorptionPercent = 80;
        EditLowTempText = "0";
        EditHighTempText = "100";
        EditOverheatMod = 0;
        EditDecorModPercent = 0;
        EditDefaultMass = 1000;
        EditColorHex = "#38BDF8";
        IsEditingElement = true;
    }

    [RelayCommand]
    private void BeginEditSelectedElement()
    {
        if (SelectedElement is not { } e)
        {
            return;
        }

        IsCreatingNewElement = false;
        EditId = e.Id;
        EditName = e.Name;
        EditEnglishName = e.EnglishName;
        EditStateOption = EditStateOptions.First(o => o.Value == e.State);
        EditCategory = e.Category;
        EditTagsText = string.Join(", ", e.Tags);
        EditSpecificHeatCapacity = e.SpecificHeatCapacity;
        EditThermalConductivity = e.ThermalConductivity;
        EditRadiationAbsorptionPercent = e.RadiationAbsorptionPercent;
        EditLowTempText = e.LowTemp is { } lt ? lt.ToString("0.##", CultureInfo.InvariantCulture) : string.Empty;
        EditHighTempText = e.HighTemp is { } ht ? ht.ToString("0.##", CultureInfo.InvariantCulture) : string.Empty;
        EditOverheatMod = e.OverheatMod;
        EditDecorModPercent = e.DecorMod * 100.0;
        EditDefaultMass = e.DefaultMass;
        EditColorHex = e.ColorHex;
        IsEditingElement = true;
    }

    [RelayCommand]
    private void SaveEditedElement()
    {
        var id = EditId.Trim();
        var name = EditName.Trim();
        if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name))
        {
            StatusBanner = "保存失败：物质 ID 和中文名称不能为空。";
            return;
        }

        var tags = EditTagsText
            .Split([',', '，', ';', '；', ' '], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        var stateLabel = EditStateOption.Value switch
        {
            ElementState.Solid => "固体",
            ElementState.Liquid => "液体",
            ElementState.Gas => "气体",
            _ => "其他"
        };
        if (!tags.Contains(stateLabel))
        {
            tags.Insert(0, stateLabel);
        }

        double? lowTemp = double.TryParse(EditLowTempText.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var lt) ? lt : null;
        double? highTemp = double.TryParse(EditHighTempText.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var ht) ? ht : null;

        var element = new OniElement
        {
            Id = id,
            Name = name,
            EnglishName = string.IsNullOrWhiteSpace(EditEnglishName) ? id : EditEnglishName.Trim(),
            State = EditStateOption.Value,
            Category = string.IsNullOrWhiteSpace(EditCategory) ? "自定义" : EditCategory.Trim(),
            Tags = tags,
            SpecificHeatCapacity = Math.Max(0.0001, EditSpecificHeatCapacity),
            ThermalConductivity = Math.Max(0.000001, EditThermalConductivity),
            RadiationAbsorption = Math.Clamp(EditRadiationAbsorptionPercent / 100.0, 0.0, 1.0),
            LowTemp = lowTemp,
            HighTemp = highTemp,
            OverheatMod = EditOverheatMod,
            DecorMod = EditDecorModPercent / 100.0,
            DefaultMass = Math.Max(0.01, EditDefaultMass),
            ColorHex = string.IsNullOrWhiteSpace(EditColorHex) ? "#38BDF8" : EditColorHex.Trim()
        };

        _catalog.UpsertElement(element);
        IsEditingElement = false;
        SelectedElement = _catalog.Elements.FirstOrDefault(x => x.Id == element.Id);
        StatusBanner = $"已保存物质「{element.Name}」到配置文件：{ConfigFilePath}";
    }

    [RelayCommand]
    private void CancelEditElement()
    {
        IsEditingElement = false;
    }

    [RelayCommand]
    private void DeleteSelectedElement()
    {
        if (SelectedElement is not { } e)
        {
            return;
        }

        var name = e.Name;
        if (_catalog.DeleteElement(e.Id))
        {
            IsEditingElement = false;
            StatusBanner = $"已删除物质「{name}」并同步更新本地配置文件。";
        }
    }

    public void ImportFiles(IEnumerable<string> paths)
    {
        var count = _catalog.ImportFromFiles(paths);
        StatusBanner = count > 0
            ? $"成功导入 / 合并 {count} 种物质，并已保存到 {ConfigFilePath}"
            : "未在所选文件中解析到有效的缺氧物质数据。";
    }

    [RelayCommand]
    private void AutoImportFromLocalSteamOni()
    {
        var dir = OniYamlElementImporter.TryFindLocalOniElementsDirectory();
        if (dir is null)
        {
            StatusBanner = "未在常见 Steam 路径自动找到《缺氧》安装目录，请点击「导入 YAML/JSON」手动选择游戏目录下的 StreamingAssets/elements/*.yaml。";
            return;
        }

        var yamlFiles = Directory.GetFiles(dir, "*.yaml");
        ImportFiles(yamlFiles);
    }

    [RelayCommand]
    private void OpenConfigDirectory()
    {
        try
        {
            var dir = Path.GetDirectoryName(ConfigFilePath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
                Process.Start(new ProcessStartInfo
                {
                    FileName = dir,
                    UseShellExecute = true
                });
                StatusBanner = $"已打开配置目录：{dir}（可直接编辑 elements.json）";
            }
        }
        catch (Exception ex)
        {
            StatusBanner = $"无法打开目录：{ex.Message}";
        }
    }

    [RelayCommand]
    private void ResetDefaultCatalog()
    {
        _catalog.ResetToDefaults();
        IsEditingElement = false;
        StatusBanner = $"已恢复内置完整默认物质库（共 {TotalCount} 种物质）。";
    }

    private void ApplyFiltersAndSort()
    {
        if (!_initialized)
        {
            return;
        }

        IEnumerable<OniElement> query = _catalog.Elements;

        if (SelectedStateOption?.Value is { } stateFilter)
        {
            query = query.Where(e => e.State == stateFilter);
        }

        var keyword = (SearchText ?? string.Empty).Trim();
        if (!string.IsNullOrEmpty(keyword))
        {
            query = query.Where(e =>
                e.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                e.EnglishName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                e.Id.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                e.Category.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                e.Tags.Any(t => t.Contains(keyword, StringComparison.OrdinalIgnoreCase)));
        }

        var selectedTags = AvailableTags.Where(t => t.IsSelected).Select(t => t.Name).ToList();
        var matchMode = SelectedTagMatchMode?.Value ?? TagMatchMode.MatchAll;
        if (selectedTags.Count > 0)
        {
            query = matchMode switch
            {
                TagMatchMode.MatchAll => query.Where(e => selectedTags.All(tag => ElementMatchesTag(e, tag))),
                TagMatchMode.MatchAny => query.Where(e => selectedTags.Any(tag => ElementMatchesTag(e, tag))),
                TagMatchMode.Exclude => query.Where(e => selectedTags.All(tag => !ElementMatchesTag(e, tag))),
                _ => query
            };
        }

        if (NumericRules.Count > 0)
        {
            query = query.Where(e => NumericRules.All(r => r.Matches(e)));
        }

        var sortField = SelectedSortField?.Value ?? ElementSortField.ThermalConductivity;
        query = (sortField, SortDescending) switch
        {
            (ElementSortField.ThermalConductivity, true) => query.OrderByDescending(e => e.ThermalConductivity),
            (ElementSortField.ThermalConductivity, false) => query.OrderBy(e => e.ThermalConductivity),
            (ElementSortField.SpecificHeatCapacity, true) => query.OrderByDescending(e => e.SpecificHeatCapacity),
            (ElementSortField.SpecificHeatCapacity, false) => query.OrderBy(e => e.SpecificHeatCapacity),
            (ElementSortField.RadiationAbsorption, true) => query.OrderByDescending(e => e.RadiationAbsorption),
            (ElementSortField.RadiationAbsorption, false) => query.OrderBy(e => e.RadiationAbsorption),
            (ElementSortField.HighTemp, true) => query.OrderByDescending(e => e.HighTemp ?? double.MinValue),
            (ElementSortField.HighTemp, false) => query.OrderBy(e => e.HighTemp ?? double.MaxValue),
            (ElementSortField.LowTemp, true) => query.OrderByDescending(e => e.LowTemp ?? double.MinValue),
            (ElementSortField.LowTemp, false) => query.OrderBy(e => e.LowTemp ?? double.MaxValue),
            (ElementSortField.OverheatMod, true) => query.OrderByDescending(e => e.OverheatMod),
            (ElementSortField.OverheatMod, false) => query.OrderBy(e => e.OverheatMod),
            (ElementSortField.DecorMod, true) => query.OrderByDescending(e => e.DecorMod),
            (ElementSortField.DecorMod, false) => query.OrderBy(e => e.DecorMod),
            (ElementSortField.Name, true) => query.OrderByDescending(e => e.Name, StringComparer.CurrentCulture),
            _ => query.OrderBy(e => e.Name, StringComparer.CurrentCulture)
        };

        var previousSelectedId = SelectedElement?.Id;
        var results = query.ToList();

        FilteredElements.Clear();
        foreach (var item in results)
        {
            FilteredElements.Add(item);
        }

        SelectedElement = results.FirstOrDefault(e => e.Id == previousSelectedId) ?? results.FirstOrDefault();

        OnPropertyChanged(nameof(TotalCount));
        OnPropertyChanged(nameof(FilteredCount));
        OnPropertyChanged(nameof(ActiveTagCount));
        OnPropertyChanged(nameof(ActiveNumericRuleCount));
        OnPropertyChanged(nameof(FilterSummaryText));
    }

    private static bool ElementMatchesTag(OniElement element, string tag) =>
        element.Tags.Any(t => string.Equals(t, tag, StringComparison.OrdinalIgnoreCase)) ||
        string.Equals(element.Category, tag, StringComparison.OrdinalIgnoreCase) ||
        string.Equals(element.StateDisplay, tag, StringComparison.OrdinalIgnoreCase) ||
        element.Name.Contains(tag, StringComparison.OrdinalIgnoreCase);
}
