using CommunityToolkit.Mvvm.ComponentModel;

namespace OniTools.Models;

public enum TagMatchMode
{
    MatchAll, // 满足全部所选标签 (AND)
    MatchAny, // 满足任一所选标签 (OR)
    Exclude   // 排除所选标签 (NOT)
}

public enum NumericField
{
    SpecificHeatCapacity,
    ThermalConductivity,
    RadiationAbsorptionPercent,
    HighTemp,
    LowTemp,
    OverheatMod,
    DecorModPercent
}

public enum NumericOperator
{
    GreaterOrEqual,
    LessOrEqual,
    GreaterThan,
    LessThan
}

public sealed partial class SelectableTagItem(string name, int count, bool isCustom = false) : ObservableObject
{
    public string Name { get; } = name;
    public int Count { get; } = count;
    public bool IsCustom { get; } = isCustom;

    [ObservableProperty]
    public partial bool IsSelected { get; set; }

    public string DisplayLabel => Count >= 0 ? $"{Name} ({Count})" : Name;
}

public sealed partial class NumericFilterRule : ObservableObject
{
    public Guid Id { get; } = Guid.NewGuid();

    [ObservableProperty]
    public partial NumericField Field { get; set; } = NumericField.ThermalConductivity;

    [ObservableProperty]
    public partial NumericOperator Operator { get; set; } = NumericOperator.GreaterOrEqual;

    [ObservableProperty]
    public partial double Threshold { get; set; } = 10.0;

    [ObservableProperty]
    public partial bool IsEnabled { get; set; } = true;

    public bool Matches(OniElement element)
    {
        if (!IsEnabled)
        {
            return true;
        }

        double? value = Field switch
        {
            NumericField.SpecificHeatCapacity => element.SpecificHeatCapacity,
            NumericField.ThermalConductivity => element.ThermalConductivity,
            NumericField.RadiationAbsorptionPercent => element.RadiationAbsorptionPercent,
            NumericField.HighTemp => element.HighTemp,
            NumericField.LowTemp => element.LowTemp,
            NumericField.OverheatMod => element.OverheatMod,
            NumericField.DecorModPercent => element.DecorMod * 100.0,
            _ => null
        };

        if (value is not { } v)
        {
            return false;
        }

        return Operator switch
        {
            NumericOperator.GreaterOrEqual => v >= Threshold,
            NumericOperator.LessOrEqual => v <= Threshold,
            NumericOperator.GreaterThan => v > Threshold,
            NumericOperator.LessThan => v < Threshold,
            _ => true
        };
    }

    public static IReadOnlyList<FieldOption<NumericField>> FieldOptions { get; } =
    [
        new(NumericField.ThermalConductivity, "热导率 (TC)"),
        new(NumericField.SpecificHeatCapacity, "比热容 (SHC)"),
        new(NumericField.RadiationAbsorptionPercent, "辐射吸收率 (%)"),
        new(NumericField.HighTemp, "熔点 / 沸点 (°C)"),
        new(NumericField.LowTemp, "凝固 / 液化点 (°C)"),
        new(NumericField.OverheatMod, "过热加成 (°C)"),
        new(NumericField.DecorModPercent, "装饰加成 (%)")
    ];

    public static IReadOnlyList<FieldOption<NumericOperator>> OperatorOptions { get; } =
    [
        new(NumericOperator.GreaterOrEqual, "≥"),
        new(NumericOperator.LessOrEqual, "≤"),
        new(NumericOperator.GreaterThan, ">"),
        new(NumericOperator.LessThan, "<")
    ];
}

public sealed record FieldOption<T>(T Value, string Label)
{
    public override string ToString() => Label;
}
