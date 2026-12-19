namespace OniTools.Models;

public enum ElementState
{
    Solid,
    Liquid,
    Gas
}

public sealed record OniElement
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string EnglishName { get; init; }
    public required ElementState State { get; init; }
    public required string Category { get; init; }
    public required IReadOnlyList<string> Tags { get; init; }

    /// <summary>比热容 (SHC), 单位: DTU/(g·°C)</summary>
    public required double SpecificHeatCapacity { get; init; }

    /// <summary>热导率 (TC), 单位: DTU/(m·s·°C)</summary>
    public required double ThermalConductivity { get; init; }

    /// <summary>辐射吸收率 (0.0 - 1.0)</summary>
    public required double RadiationAbsorption { get; init; }

    /// <summary>低温相变点 (凝固/液化温度, °C)</summary>
    public double? LowTemp { get; init; }
    public string? LowTempTransition { get; init; }

    /// <summary>高温相变点 (熔点/沸点, °C)</summary>
    public double? HighTemp { get; init; }
    public string? HighTempTransition { get; init; }

    /// <summary>过热温度加成 (°C)</summary>
    public double OverheatMod { get; init; }

    /// <summary>装饰度加成 (例如 0.2 表示 +20%)</summary>
    public double DecorMod { get; init; }

    /// <summary>单格默认质量 (kg)</summary>
    public double DefaultMass { get; init; }

    /// <summary>物质代表色 (Hex)</summary>
    public required string ColorHex { get; init; }

    public string StateDisplay => State switch
    {
        ElementState.Solid => "固体",
        ElementState.Liquid => "液体",
        ElementState.Gas => "气体",
        _ => "未知"
    };

    public double RadiationAbsorptionPercent => RadiationAbsorption * 100.0;

    public string LowTempDisplay => LowTemp is { } t ? $"{t:0.##} °C" : "—";
    public string HighTempDisplay => HighTemp is { } t ? $"{t:0.##} °C" : "—";
    public string OverheatModDisplay => OverheatMod == 0 ? "—" : $"{OverheatMod:+0;-0} °C";
    public string DecorModDisplay => DecorMod == 0 ? "—" : $"{DecorMod:+0%;-0%}";
    public string TagsDisplay => string.Join(" · ", Tags);
    public double SortLowTemp => LowTemp ?? double.MinValue;
    public double SortHighTemp => HighTemp ?? double.MaxValue;
}
