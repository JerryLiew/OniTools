using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text.RegularExpressions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OniTools.Models;
using OniTools.Services;

namespace OniTools.ViewModels;

public sealed partial class ThermalCalculatorViewModel : ViewModelBase
{
    private readonly ElementCatalogService _catalog;
    private bool _syncingTemperatures;
    private readonly bool _initialized;

    public ObservableCollection<OniElement> AllElements => _catalog.Elements;

    public IReadOnlyList<FieldOption<ThermalCalculationModel>> ModelOptions { get; } =
    [
        new(ThermalCalculationModel.OniGameMechanics, "缺氧 (ONI) 砖块热传导模型"),
        new(ThermalCalculationModel.ClassicPhysics, "经典一维傅里叶热阻模型")
    ];

    [ObservableProperty]
    public partial double HotTemperature { get; set; } = 200.0;

    [ObservableProperty]
    public partial double ColdTemperature { get; set; } = 100.0;

    [ObservableProperty]
    public partial double DeltaT { get; set; } = 100.0;

    [ObservableProperty]
    public partial FieldOption<ThermalCalculationModel> SelectedModelOption { get; set; }

    [ObservableProperty]
    public partial string SequenceInput { get; set; } = "钢-钢-钢-铜-铜-钢-钢-铜";

    [ObservableProperty]
    public partial string SequenceStatusMessage { get; set; } = "支持格式：钢-钢-钢-铜-铜 或 钢x3+铜x2+铝x1";

    public ThermalGroupNode RootGroup { get; } = new(ThermalConnectionType.Series, "主传导网络 (根节点)");

    public ObservableCollection<ThermalBreakdownItem> BreakdownItems { get; } = [];

    [ObservableProperty]
    public partial string TotalHeatFlowDisplay { get; set; } = "0 DTU/s";

    [ObservableProperty]
    public partial string TotalResistanceDisplay { get; set; } = "∞";

    [ObservableProperty]
    public partial string EffectiveConductivityDisplay { get; set; } = "0 DTU/(m·s·°C)";

    [ObservableProperty]
    public partial int TotalTileCount { get; set; }

    [ObservableProperty]
    public partial string EquipmentReferenceText { get; set; } = "—";

    public ThermalCalculatorViewModel(ElementCatalogService? catalog = null)
    {
        _catalog = catalog ?? ElementCatalogService.Instance;
        SelectedModelOption = ModelOptions[0];
        SubscribeNode(RootGroup);
        _initialized = true;
        LoadUserExamplePreset();
    }

    partial void OnHotTemperatureChanged(double value)
    {
        if (_syncingTemperatures)
        {
            return;
        }

        _syncingTemperatures = true;
        DeltaT = Math.Abs(HotTemperature - ColdTemperature);
        _syncingTemperatures = false;
        Recalculate();
    }

    partial void OnColdTemperatureChanged(double value)
    {
        if (_syncingTemperatures)
        {
            return;
        }

        _syncingTemperatures = true;
        DeltaT = Math.Abs(HotTemperature - ColdTemperature);
        _syncingTemperatures = false;
        Recalculate();
    }

    partial void OnDeltaTChanged(double value)
    {
        if (_syncingTemperatures)
        {
            return;
        }

        _syncingTemperatures = true;
        var safeDelta = Math.Max(0, value);
        HotTemperature = ColdTemperature + safeDelta;
        _syncingTemperatures = false;
        Recalculate();
    }

    partial void OnSelectedModelOptionChanged(FieldOption<ThermalCalculationModel> value) => Recalculate();

    public void AppendBlockFromElement(OniElement element)
    {
        var defaultStructure = element.State switch
        {
            ElementState.Solid when element.Tags.Contains("隔热材料") => OniStructureType.InsulatedTile,
            ElementState.Solid when element.Tags.Contains("精炼金属") => OniStructureType.MetalTile,
            ElementState.Solid => OniStructureType.StandardTile,
            _ => OniStructureType.FluidCell
        };

        var block = new ThermalBlockNode(element, defaultStructure, count: 1);
        AddChildToGroup(RootGroup, block);
        Recalculate();
    }

    [RelayCommand]
    private void ToggleGroupConnection(ThermalGroupNode? group)
    {
        if (group is null)
        {
            return;
        }

        group.ConnectionType = group.ConnectionType == ThermalConnectionType.Series
            ? ThermalConnectionType.Parallel
            : ThermalConnectionType.Series;
        Recalculate();
    }

    [RelayCommand]
    private void AddBlockToGroup(ThermalGroupNode? group)
    {
        var target = group ?? RootGroup;
        var block = new ThermalBlockNode(_catalog.GetByIdOrFirst("Steel"), OniStructureType.MetalTile, count: 1);
        AddChildToGroup(target, block);
        Recalculate();
    }

    [RelayCommand]
    private void AddSeriesSubGroup(ThermalGroupNode? group)
    {
        var target = group ?? RootGroup;
        var sub = new ThermalGroupNode(ThermalConnectionType.Series, "串联子组");
        AddChildToGroup(sub, new ThermalBlockNode(_catalog.GetByIdOrFirst("Steel"), OniStructureType.MetalTile, 2));
        AddChildToGroup(target, sub);
        Recalculate();
    }

    [RelayCommand]
    private void AddParallelSubGroup(ThermalGroupNode? group)
    {
        var target = group ?? RootGroup;
        var sub = new ThermalGroupNode(ThermalConnectionType.Parallel, "并联分支组");
        AddChildToGroup(sub, new ThermalBlockNode(_catalog.GetByIdOrFirst("Steel"), OniStructureType.MetalTile, 2));
        AddChildToGroup(sub, new ThermalBlockNode(_catalog.GetByIdOrFirst("Copper"), OniStructureType.MetalTile, 2));
        AddChildToGroup(target, sub);
        Recalculate();
    }

    [RelayCommand]
    private void RemoveNode(ThermalNodeBase? node)
    {
        if (node is null || ReferenceEquals(node, RootGroup))
        {
            return;
        }

        if (RemoveNodeRecursive(RootGroup, node))
        {
            UnsubscribeNode(node);
            Recalculate();
        }
    }

    [RelayCommand]
    private void ClearNetwork()
    {
        ClearGroupChildren(RootGroup);
        Recalculate();
    }

    [RelayCommand]
    private void ApplySequence()
    {
        var raw = (SequenceInput ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(raw))
        {
            SequenceStatusMessage = "请输入传导面序列，例如：钢-钢-钢-铜-铜-钢-钢-铜";
            return;
        }

        var parts = Regex.Split(raw, @"[\-\+,，、→>\s]+")
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToList();

        var parsedRuns = new List<(OniElement Element, int Count)>();
        var unknownTokens = new List<string>();

        foreach (var part in parts)
        {
            var match = Regex.Match(part, @"^(?<name>.+?)[xX\*×](?<count>\d+)$");
            string nameToken;
            int count;

            if (match.Success)
            {
                nameToken = match.Groups["name"].Value.Trim();
                count = Math.Max(1, int.Parse(match.Groups["count"].Value));
            }
            else
            {
                nameToken = part.Trim();
                count = 1;
            }

            var element = _catalog.FindByNameOrId(nameToken);
            if (element is null)
            {
                unknownTokens.Add(nameToken);
                continue;
            }

            if (parsedRuns.Count > 0 && parsedRuns[^1].Element.Id == element.Id)
            {
                parsedRuns[^1] = (element, parsedRuns[^1].Count + count);
            }
            else
            {
                parsedRuns.Add((element, count));
            }
        }

        if (parsedRuns.Count == 0)
        {
            SequenceStatusMessage = $"未能识别任何材质：{string.Join("、", unknownTokens)}";
            return;
        }

        ClearGroupChildren(RootGroup);
        RootGroup.ConnectionType = ThermalConnectionType.Series;

        foreach (var (element, count) in parsedRuns)
        {
            var structure = element.State switch
            {
                ElementState.Solid when element.Tags.Contains("隔热材料") => OniStructureType.InsulatedTile,
                ElementState.Solid when element.Tags.Contains("精炼金属") => OniStructureType.MetalTile,
                ElementState.Solid => OniStructureType.StandardTile,
                _ => OniStructureType.FluidCell
            };

            AddChildToGroup(RootGroup, new ThermalBlockNode(element, structure, count));
        }

        SequenceStatusMessage = unknownTokens.Count > 0
            ? $"已生成 {parsedRuns.Count} 段串联路径（未识别：{string.Join("、", unknownTokens)}）"
            : $"已按序列生成 {parsedRuns.Count} 段串联路径，共 {parsedRuns.Sum(x => x.Count)} 格！";

        Recalculate();
    }

    [RelayCommand]
    private void LoadUserExamplePreset()
    {
        SequenceInput = "钢-钢-钢-铜-铜-钢-钢-铜";
        ClearGroupChildren(RootGroup);
        RootGroup.ConnectionType = ThermalConnectionType.Series;

        var steel = _catalog.GetByIdOrFirst("Steel");
        var copper = _catalog.GetByIdOrFirst("Copper");

        AddChildToGroup(RootGroup, new ThermalBlockNode(steel, OniStructureType.MetalTile, 3));
        AddChildToGroup(RootGroup, new ThermalBlockNode(copper, OniStructureType.MetalTile, 2));
        AddChildToGroup(RootGroup, new ThermalBlockNode(steel, OniStructureType.MetalTile, 2));
        AddChildToGroup(RootGroup, new ThermalBlockNode(copper, OniStructureType.MetalTile, 1));

        SequenceStatusMessage = "已加载示例：钢×3 → 铜×2 → 钢×2 → 铜×1 串联导热链";
        Recalculate();
    }

    [RelayCommand]
    private void LoadSeriesParallelPreset()
    {
        ClearGroupChildren(RootGroup);
        RootGroup.ConnectionType = ThermalConnectionType.Series;

        var steel = _catalog.GetByIdOrFirst("Steel");
        var copper = _catalog.GetByIdOrFirst("Copper");
        var aluminum = _catalog.GetByIdOrFirst("Aluminum");
        var diamond = _catalog.GetByIdOrFirst("Diamond");

        AddChildToGroup(RootGroup, new ThermalBlockNode(steel, OniStructureType.MetalTile, 2));

        var parallelBranch = new ThermalGroupNode(ThermalConnectionType.Parallel, "并联导热桥 (铜 ∥ 铝)");
        AddChildToGroup(parallelBranch, new ThermalBlockNode(copper, OniStructureType.MetalTile, 2));
        AddChildToGroup(parallelBranch, new ThermalBlockNode(aluminum, OniStructureType.MetalTile, 2));
        AddChildToGroup(RootGroup, parallelBranch);

        AddChildToGroup(RootGroup, new ThermalBlockNode(diamond, OniStructureType.StandardTile, 1));

        SequenceStatusMessage = "已加载串并联混合示例：钢×2 → (铜×2 ∥ 铝×2) → 钻石×1";
        Recalculate();
    }

    [RelayCommand]
    private void LoadInsulationWallPreset()
    {
        ClearGroupChildren(RootGroup);
        RootGroup.ConnectionType = ThermalConnectionType.Series;

        AddChildToGroup(RootGroup, new ThermalBlockNode(_catalog.GetByIdOrFirst("Steel"), OniStructureType.MetalTile, 1));
        AddChildToGroup(RootGroup, new ThermalBlockNode(_catalog.GetByIdOrFirst("Ceramic"), OniStructureType.InsulatedTile, 1));
        AddChildToGroup(RootGroup, new ThermalBlockNode(_catalog.GetByIdOrFirst("IgneousRock"), OniStructureType.InsulatedTile, 1));

        SequenceStatusMessage = "已加载隔热墙示例：钢金属砖 + 陶瓷隔热砖 + 火成岩隔热砖";
        Recalculate();
    }

    private void AddChildToGroup(ThermalGroupNode group, ThermalNodeBase child)
    {
        SubscribeNode(child);
        group.Children.Add(child);
    }

    private void ClearGroupChildren(ThermalGroupNode group)
    {
        foreach (var child in group.Children.ToList())
        {
            UnsubscribeNode(child);
        }
        group.Children.Clear();
    }

    private bool RemoveNodeRecursive(ThermalGroupNode parent, ThermalNodeBase target)
    {
        if (parent.Children.Remove(target))
        {
            return true;
        }

        foreach (var child in parent.Children.OfType<ThermalGroupNode>())
        {
            if (RemoveNodeRecursive(child, target))
            {
                return true;
            }
        }

        return false;
    }

    private void SubscribeNode(ThermalNodeBase node)
    {
        node.PropertyChanged += OnThermalNodePropertyChanged;
        if (node is ThermalGroupNode group)
        {
            foreach (var child in group.Children)
            {
                SubscribeNode(child);
            }
        }
    }

    private void UnsubscribeNode(ThermalNodeBase node)
    {
        node.PropertyChanged -= OnThermalNodePropertyChanged;
        if (node is ThermalGroupNode group)
        {
            foreach (var child in group.Children)
            {
                UnsubscribeNode(child);
            }
        }
    }

    private void OnThermalNodePropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(ThermalNodeBase.ComputedResistance)
            or nameof(ThermalNodeBase.ComputedDeltaT)
            or nameof(ThermalNodeBase.ComputedHeatFlow)
            or nameof(ThermalNodeBase.SharePercent)
            or nameof(ThermalNodeBase.ResistanceDisplay)
            or nameof(ThermalNodeBase.HeatFlowDisplay)
            or nameof(ThermalNodeBase.DeltaTDisplay)
            or nameof(ThermalNodeBase.ShareDisplay)
            or nameof(ThermalBlockNode.EffectiveConductivity))
        {
            return;
        }

        Recalculate();
    }

    private void Recalculate()
    {
        if (!_initialized)
        {
            return;
        }

        var model = SelectedModelOption?.Value ?? ThermalCalculationModel.OniGameMechanics;
        var result = ThermalCalculatorService.Evaluate(RootGroup, DeltaT, model);

        TotalHeatFlowDisplay = result.TotalHeatFlowDisplay;
        TotalResistanceDisplay = result.TotalResistanceDisplay;
        EffectiveConductivityDisplay = result.EffectiveConductivityDisplay;
        TotalTileCount = result.TotalTileCount;
        EquipmentReferenceText = $"≈ {result.AquatunerWaterEquivalent:0.##} 台水液冷机 · {result.SteamTurbineEquivalent:0.##} 台蒸汽涡轮";

        BreakdownItems.Clear();
        foreach (var item in result.Breakdown)
        {
            BreakdownItems.Add(item);
        }
    }
}
