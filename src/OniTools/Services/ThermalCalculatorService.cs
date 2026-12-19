using OniTools.Models;

namespace OniTools.Services;

public sealed record ThermalCalculationResult(
    double TotalDeltaT,
    double TotalResistance,
    double EffectiveConductivity,
    double TotalHeatFlowDtuPerSec,
    int TotalTileCount,
    IReadOnlyList<ThermalBreakdownItem> Breakdown)
{
    public string TotalHeatFlowDisplay => ThermalNodeBase.FormatHeatFlow(TotalHeatFlowDtuPerSec);
    public string TotalResistanceDisplay => ThermalNodeBase.FormatResistance(TotalResistance);
    public string EffectiveConductivityDisplay => $"{EffectiveConductivity:0.####} DTU/(m·s·°C)";

    /// <summary>折合满载液冷机（水，585 kDTU/s）数量参考</summary>
    public double AquatunerWaterEquivalent => TotalHeatFlowDtuPerSec / 585_060.0;

    /// <summary>折合满载蒸汽涡轮（877.6 kDTU/s）数量参考</summary>
    public double SteamTurbineEquivalent => TotalHeatFlowDtuPerSec / 877_590.0;
}

/// <summary>
/// 串并联热阻网络计算引擎。
/// 支持两种模式：
/// 1) 缺氧游戏内热传导模型 (ONI Game Mechanics)：按方块类型的导热倍率与相邻界面几何/最低热导率修正计算 DTU/s；
/// 2) 经典一维热阻模型 (Classic Physics)：每块热阻 R = Count / (k * Area)，严格串并联等效。
/// </summary>
public static class ThermalCalculatorService
{
    private const double MinConductivity = 1e-9;

    public static ThermalCalculationResult Evaluate(
        ThermalGroupNode root,
        double deltaT,
        ThermalCalculationModel model)
    {
        var absDeltaT = Math.Max(0.0, Math.Abs(deltaT));
        var totalResistance = ComputeResistance(root, model);

        var totalHeatFlow = (double.IsPositiveInfinity(totalResistance) || totalResistance <= 0)
            ? 0.0
            : absDeltaT / totalResistance;

        PropagateFlowAndDeltaT(root, absDeltaT, totalHeatFlow, totalResistance);

        var breakdown = new List<ThermalBreakdownItem>();
        var totalTiles = 0;
        CollectBreakdown(root, string.Empty, totalResistance, breakdown, ref totalTiles);

        var effectiveK = (totalResistance > 0 && !double.IsPositiveInfinity(totalResistance) && totalTiles > 0)
            ? 1.0 / totalResistance
            : 0.0;

        return new ThermalCalculationResult(
            TotalDeltaT: absDeltaT,
            TotalResistance: totalResistance,
            EffectiveConductivity: effectiveK,
            TotalHeatFlowDtuPerSec: totalHeatFlow,
            TotalTileCount: totalTiles,
            Breakdown: breakdown);
    }

    private static double ComputeResistance(ThermalNodeBase node, ThermalCalculationModel model)
    {
        switch (node)
        {
            case ThermalBlockNode block:
            {
                var kEff = ComputeEffectiveConductivity(block, model);
                block.EffectiveConductivity = kEff;

                // 单块热阻 R_single = 1 / (kEff * AreaMultiplier)
                // Count 块串联 => R = Count / (kEff * AreaMultiplier)
                var denom = Math.Max(MinConductivity, kEff) * Math.Max(0.01, block.AreaMultiplier);
                var r = block.Count / denom;
                block.ComputedResistance = r;
                return r;
            }

            case ThermalGroupNode group:
            {
                if (group.Children.Count == 0)
                {
                    group.ComputedResistance = double.PositiveInfinity;
                    return double.PositiveInfinity;
                }

                if (group.ConnectionType == ThermalConnectionType.Series)
                {
                    // 串联：各子节点热阻之和；在 ONI 模式下，不同材质相邻界面还会体现几何平均/隔热修正
                    double sumR = 0.0;
                    for (var i = 0; i < group.Children.Count; i++)
                    {
                        var childR = ComputeResistance(group.Children[i], model);
                        if (double.IsPositiveInfinity(childR))
                        {
                            sumR = double.PositiveInfinity;
                        }
                        else if (!double.IsPositiveInfinity(sumR))
                        {
                            sumR += childR;
                        }
                    }

                    // ONI 模式下，串联组中不同方块间的界面热阻修正（当相邻两项都是 Block 且包含隔热砖时，界面受最低热导率制约）
                    if (model == ThermalCalculationModel.OniGameMechanics && !double.IsPositiveInfinity(sumR))
                    {
                        for (var i = 0; i < group.Children.Count - 1; i++)
                        {
                            if (group.Children[i] is ThermalBlockNode left && group.Children[i + 1] is ThermalBlockNode right)
                            {
                                var interfaceExtraR = ComputeInterfaceAdjustment(left, right);
                                sumR += interfaceExtraR;
                            }
                        }
                    }

                    group.ComputedResistance = sumR;
                    return sumR;
                }
                else
                {
                    // 并联：1 / R_total = Σ (1 / R_i)
                    double sumConductance = 0.0;
                    foreach (var child in group.Children)
                    {
                        var childR = ComputeResistance(child, model);
                        if (childR > 0 && !double.IsPositiveInfinity(childR))
                        {
                            sumConductance += 1.0 / childR;
                        }
                    }

                    var totalR = sumConductance > 0 ? 1.0 / sumConductance : double.PositiveInfinity;
                    group.ComputedResistance = totalR;
                    return totalR;
                }
            }

            default:
                return double.PositiveInfinity;
        }
    }

    /// <summary>
    /// 计算每个方块单元在所选物理模型下的等效热导率 (DTU/(s·°C) per tile)。
    /// 在缺氧中：
    /// - 金属砖 / 普通砖之间采用 1000 × k_eff (游戏内 1000 g/kg 标度，实际每 tick = 0.2s，每秒 5 ticks；
    ///   砖块间传热公式 Q = ΔT × k_geom × 1000 × Multiplier，其中普通砖 Multiplier=1，金属砖高导热乘数显著)。
    /// - 隔热砖采用 k_min × 0.01 的极低导热系数。
    /// - 经典物理模式直接采用 1000 × k（将 DTU/(m·s·°C) 按单格 1m 厚度与标准面积映射，方便与 ONI 数值直观对比，也可直接看热阻）。
    /// </summary>
    private static double ComputeEffectiveConductivity(ThermalBlockNode block, ThermalCalculationModel model)
    {
        var k = Math.Max(MinConductivity, block.SafeElement.ThermalConductivity);

        if (model == ThermalCalculationModel.ClassicPhysics)
        {
            // 经典一维导热：直接按材料热导率 k，隔热砖不额外乘 0.01，保持纯物理直观
            return k * 1000.0;
        }

        // ONI 缺氧游戏内机制估算 (DTU/s per °C per interface)
        var structureFactor = block.StructureType switch
        {
            OniStructureType.MetalTile => 25.0,       // 缺氧金属砖/砖块高导热倍率
            OniStructureType.StandardTile => 1.0,     // 普通砖块
            OniStructureType.InsulatedTile => 0.01,   // 隔热砖 1% 导热系数
            OniStructureType.TempshiftPlate => 4.0,   // 热交换板增强
            OniStructureType.NaturalTile => 1.0,      // 自然块
            OniStructureType.FluidCell => 0.25,       // 流体/气体格（非砖块接触倍率较低）
            _ => 1.0
        };

        return k * structureFactor * 1000.0;
    }

    private static double ComputeInterfaceAdjustment(ThermalBlockNode left, ThermalBlockNode right)
    {
        // 如果相邻两块中有一块是隔热砖，ONI 中隔热界面以 min(k1, k2) * 0.01 主导，额外计入微弱界面阻抗
        if (left.StructureType == OniStructureType.InsulatedTile || right.StructureType == OniStructureType.InsulatedTile)
        {
            var kMin = Math.Min(left.SafeElement.ThermalConductivity, right.SafeElement.ThermalConductivity);
            var kInterface = Math.Max(MinConductivity, kMin * 0.01 * 1000.0);
            var avgArea = (left.AreaMultiplier + right.AreaMultiplier) / 2.0;
            return 0.5 / (kInterface * Math.Max(0.01, avgArea));
        }

        return 0.0;
    }

    private static void PropagateFlowAndDeltaT(
        ThermalNodeBase node,
        double nodeDeltaT,
        double nodeHeatFlow,
        double rootTotalResistance)
    {
        node.ComputedDeltaT = nodeDeltaT;
        node.ComputedHeatFlow = nodeHeatFlow;
        node.SharePercent = (rootTotalResistance > 0 && !double.IsPositiveInfinity(rootTotalResistance) && !double.IsPositiveInfinity(node.ComputedResistance))
            ? Math.Clamp((node.ComputedResistance / rootTotalResistance) * 100.0, 0.0, 100.0)
            : 0.0;

        if (node is not ThermalGroupNode group || group.Children.Count == 0)
        {
            return;
        }

        if (group.ConnectionType == ThermalConnectionType.Series)
        {
            // 串联：热流相同，各节点按热阻分摊温降
            foreach (var child in group.Children)
            {
                var childDeltaT = (double.IsPositiveInfinity(child.ComputedResistance) || group.ComputedResistance <= 0)
                    ? 0.0
                    : nodeHeatFlow * child.ComputedResistance;
                PropagateFlowAndDeltaT(child, childDeltaT, nodeHeatFlow, rootTotalResistance);
            }
        }
        else
        {
            // 并联：温降相同，各支路按热导 (1/R) 分摊热流
            foreach (var child in group.Children)
            {
                var childFlow = (child.ComputedResistance > 0 && !double.IsPositiveInfinity(child.ComputedResistance))
                    ? nodeDeltaT / child.ComputedResistance
                    : 0.0;
                PropagateFlowAndDeltaT(child, nodeDeltaT, childFlow, rootTotalResistance);

                // 并联节点中，SharePercent 改为显示该支路承担的热流占比更有意义
                child.SharePercent = nodeHeatFlow > 0
                    ? Math.Clamp((childFlow / nodeHeatFlow) * 100.0, 0.0, 100.0)
                    : 0.0;
            }
        }
    }

    private static void CollectBreakdown(
        ThermalNodeBase node,
        string prefix,
        double rootResistance,
        List<ThermalBreakdownItem> list,
        ref int totalTiles)
    {
        switch (node)
        {
            case ThermalBlockNode block:
                totalTiles += block.Count;
                var path = string.IsNullOrEmpty(prefix) ? block.Label : $"{prefix} / {block.Label}";
                list.Add(new ThermalBreakdownItem(
                    PathLabel: path,
                    ElementName: block.SafeElement.Name,
                    ColorHex: block.SafeElement.ColorHex,
                    StructureName: block.StructureDisplay,
                    Count: block.Count,
                    Resistance: block.ComputedResistance,
                    DeltaT: block.ComputedDeltaT,
                    HeatFlow: block.ComputedHeatFlow,
                    ResistanceSharePercent: block.SharePercent));
                break;

            case ThermalGroupNode group:
                var nextPrefix = string.IsNullOrEmpty(prefix)
                    ? group.Label
                    : $"{prefix} › {group.Label}";
                foreach (var child in group.Children)
                {
                    CollectBreakdown(child, nextPrefix, rootResistance, list, ref totalTiles);
                }
                break;
        }
    }
}
