using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace OniTools.Models;

public enum ThermalConnectionType
{
    Series,   // 串联
    Parallel  // 并联
}

public enum ThermalCalculationModel
{
    OniGameMechanics, // 缺氧游戏内热传导模型 (DTU/s)
    ClassicPhysics    // 经典一维傅里叶热阻模型 (DTU/s)
}

public enum OniStructureType
{
    MetalTile,      // 金属砖 (高导热、几何平均 × 25 缺氧砖块乘数)
    StandardTile,   // 普通砖 (几何平均)
    InsulatedTile,  // 隔热砖 (取最低导热系数 × 0.01)
    TempshiftPlate, // 热交换板 / 导热介质强化
    NaturalTile,    // 自然方块
    FluidCell       // 液体 / 气体格
}

public abstract partial class ThermalNodeBase : ObservableObject
{
    public Guid Id { get; } = Guid.NewGuid();

    [ObservableProperty]
    public partial string Label { get; set; } = string.Empty;

    /// <summary>计算出的等效热阻 (°C·s / DTU)</summary>
    [ObservableProperty]
    public partial double ComputedResistance { get; set; }

    /// <summary>该节点两端的温降 (°C)</summary>
    [ObservableProperty]
    public partial double ComputedDeltaT { get; set; }

    /// <summary>流经该节点的热流 (DTU/s)</summary>
    [ObservableProperty]
    public partial double ComputedHeatFlow { get; set; }

    /// <summary>热阻或热流占比 (0-100)</summary>
    [ObservableProperty]
    public partial double SharePercent { get; set; }

    public string ResistanceDisplay => FormatResistance(ComputedResistance);
    public string HeatFlowDisplay => FormatHeatFlow(ComputedHeatFlow);
    public string DeltaTDisplay => $"{ComputedDeltaT:0.##} °C";
    public string ShareDisplay => $"{SharePercent:0.#}%";

    partial void OnComputedResistanceChanged(double value) => OnPropertyChanged(nameof(ResistanceDisplay));
    partial void OnComputedHeatFlowChanged(double value) => OnPropertyChanged(nameof(HeatFlowDisplay));
    partial void OnComputedDeltaTChanged(double value) => OnPropertyChanged(nameof(DeltaTDisplay));
    partial void OnSharePercentChanged(double value) => OnPropertyChanged(nameof(ShareDisplay));

    public static string FormatHeatFlow(double dtuPerSec)
    {
        var abs = Math.Abs(dtuPerSec);
        return abs switch
        {
            >= 1_000_000 => $"{dtuPerSec / 1_000_000:0.###} MDTU/s",
            >= 1_000 => $"{dtuPerSec / 1_000:0.##} kDTU/s",
            _ => $"{dtuPerSec:0.##} DTU/s"
        };
    }

    public static string FormatResistance(double r)
    {
        if (double.IsPositiveInfinity(r) || double.IsNaN(r))
        {
            return "∞";
        }

        return r switch
        {
            >= 100 => $"{r:0.##}",
            >= 1 => $"{r:0.###}",
            >= 0.001 => $"{r:0.#####}",
            _ => $"{r:0.##E+0}"
        };
    }
}

public sealed partial class ThermalBlockNode : ThermalNodeBase
{
    private OniElement _lastValidElement;

    public ThermalBlockNode(OniElement element, OniStructureType structureType = OniStructureType.MetalTile, int count = 1, double areaMultiplier = 1.0)
    {
        _lastValidElement = element;
        Element = element;
        StructureType = structureType;
        Count = Math.Max(1, count);
        AreaMultiplier = Math.Max(0.1, areaMultiplier);
        Label = $"{element.Name} ×{Count}";
    }

    [ObservableProperty]
    public partial OniElement? Element { get; set; }

    public OniElement SafeElement => Element ?? _lastValidElement;

    [ObservableProperty]
    public partial OniStructureType StructureType { get; set; }

    [ObservableProperty]
    public partial int Count { get; set; }

    /// <summary>接触面积 / 传导面倍率 (默认为 1 格接触面)</summary>
    [ObservableProperty]
    public partial double AreaMultiplier { get; set; }

    /// <summary>有效热导率 (考虑砖块类型修正后)</summary>
    [ObservableProperty]
    public partial double EffectiveConductivity { get; set; }

    public string StructureDisplay => GetStructureLabel(StructureType);

    public string SummaryLine => $"{SafeElement.Name} · {StructureDisplay} · {Count} 格 (面积 ×{AreaMultiplier:0.#})";

    public string ColorHex => SafeElement.ColorHex;

    public IReadOnlyList<TileTokenItem> TileTokens
    {
        get
        {
            var shortName = SafeElement.Name.Length > 2 ? SafeElement.Name[..2] : SafeElement.Name;
            var color = SafeElement.ColorHex;
            return Enumerable.Repeat(new TileTokenItem(shortName, color), Math.Min(Count, 12)).ToList();
        }
    }

    public bool HasOverflowTiles => Count > 12;
    public string OverflowText => $"+{Count - 12}";

    partial void OnElementChanged(OniElement? value)
    {
        if (value is null)
        {
            return;
        }

        _lastValidElement = value;
        Label = $"{value.Name} ×{Count}";
        OnPropertyChanged(nameof(SafeElement));
        OnPropertyChanged(nameof(SummaryLine));
        OnPropertyChanged(nameof(ColorHex));
        OnPropertyChanged(nameof(TileTokens));
    }

    partial void OnStructureTypeChanged(OniStructureType value)
    {
        OnPropertyChanged(nameof(StructureDisplay));
        OnPropertyChanged(nameof(SummaryLine));
    }

    partial void OnCountChanged(int value)
    {
        if (value < 1)
        {
            Count = 1;
            return;
        }
        Label = $"{SafeElement.Name} ×{value}";
        OnPropertyChanged(nameof(SummaryLine));
        OnPropertyChanged(nameof(TileTokens));
        OnPropertyChanged(nameof(HasOverflowTiles));
        OnPropertyChanged(nameof(OverflowText));
    }

    partial void OnAreaMultiplierChanged(double value)
    {
        OnPropertyChanged(nameof(SummaryLine));
    }

    public static string GetStructureLabel(OniStructureType type) => type switch
    {
        OniStructureType.MetalTile => "金属砖",
        OniStructureType.StandardTile => "普通砖",
        OniStructureType.InsulatedTile => "隔热砖",
        OniStructureType.TempshiftPlate => "热交换板",
        OniStructureType.NaturalTile => "自然块",
        OniStructureType.FluidCell => "流体/气体格",
        _ => "砖块"
    };

    public static IReadOnlyList<FieldOption<OniStructureType>> StructureOptions { get; } =
    [
        new(OniStructureType.MetalTile, "金属砖 (高导热)"),
        new(OniStructureType.StandardTile, "普通砖 (标准)"),
        new(OniStructureType.InsulatedTile, "隔热砖 (极低导热)"),
        new(OniStructureType.TempshiftPlate, "热交换板 (增强)"),
        new(OniStructureType.NaturalTile, "自然方块"),
        new(OniStructureType.FluidCell, "液体/气体格")
    ];
}

public sealed partial class ThermalGroupNode : ThermalNodeBase
{
    public ThermalGroupNode(ThermalConnectionType connectionType, string? label = null)
    {
        ConnectionType = connectionType;
        Label = label ?? (connectionType == ThermalConnectionType.Series ? "串联组" : "并联组");
    }

    [ObservableProperty]
    public partial ThermalConnectionType ConnectionType { get; set; }

    public ObservableCollection<ThermalNodeBase> Children { get; } = [];

    public bool IsSeries => ConnectionType == ThermalConnectionType.Series;
    public bool IsParallel => ConnectionType == ThermalConnectionType.Parallel;

    public string ConnectionBadge => ConnectionType == ThermalConnectionType.Series ? "串联 (Series)" : "并联 (Parallel)";
    public string ConnectionHint => ConnectionType == ThermalConnectionType.Series
        ? "热阻相加 R = ΣRᵢ，热流相同"
        : "热导相加 1/R = Σ(1/Rᵢ)，温差相同";

    partial void OnConnectionTypeChanged(ThermalConnectionType value)
    {
        OnPropertyChanged(nameof(IsSeries));
        OnPropertyChanged(nameof(IsParallel));
        OnPropertyChanged(nameof(ConnectionBadge));
        OnPropertyChanged(nameof(ConnectionHint));
    }
}

public sealed record TileTokenItem(string Label, string ColorHex);

public sealed record ThermalBreakdownItem(
    string PathLabel,
    string ElementName,
    string ColorHex,
    string StructureName,
    int Count,
    double Resistance,
    double DeltaT,
    double HeatFlow,
    double ResistanceSharePercent)
{
    public string ResistanceDisplay => ThermalNodeBase.FormatResistance(Resistance);
    public string DeltaTDisplay => $"{DeltaT:0.##} °C";
    public string HeatFlowDisplay => ThermalNodeBase.FormatHeatFlow(HeatFlow);
    public string ShareDisplay => $"{ResistanceSharePercent:0.#}%";
}
