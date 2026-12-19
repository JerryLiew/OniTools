using System.Globalization;
using System.Text.RegularExpressions;
using OniTools.Data;
using OniTools.Models;

namespace OniTools.Services;

/// <summary>
/// 零外部依赖的《缺氧》游戏原生 StreamingAssets/elements/*.yaml 解析器。
/// 支持导入官方 solid.yaml / liquid.yaml / gas.yaml，以及玩家自己安装的 DLC/MOD 物质表。
/// </summary>
public static partial class OniYamlElementImporter
{
    public static IReadOnlyList<OniElement> ParseYaml(string yamlContent, ElementState? fallbackState = null)
    {
        var results = new List<OniElement>();
        var lines = yamlContent.Replace("\r\n", "\n").Split('\n');

        Dictionary<string, string>? current = null;
        List<string>? currentTags = null;

        void FlushCurrent()
        {
            if (current is null)
            {
                return;
            }

            if (TryBuildElement(current, currentTags ?? [], fallbackState, out var element))
            {
                results.Add(element);
            }

            current = null;
            currentTags = null;
        }

        foreach (var rawLine in lines)
        {
            var commentIdx = rawLine.IndexOf('#');
            var line = commentIdx >= 0 ? rawLine[..commentIdx] : rawLine;
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            // 检测列表新元素项，例如 "  - elementId: Steel"
            var itemMatch = ListItemRegex().Match(line);
            if (itemMatch.Success)
            {
                var key = itemMatch.Groups["key"].Value.Trim();
                var val = itemMatch.Groups["val"].Value.Trim().Trim('"', '\'');

                if (key.Equals("elementId", StringComparison.OrdinalIgnoreCase))
                {
                    FlushCurrent();
                    current = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                    {
                        [key] = val
                    };
                    currentTags = [];
                    continue;
                }
            }

            if (current is null)
            {
                continue;
            }

            // 检查 tags 子列表或普通 key: value
            var kvMatch = KeyValueRegex().Match(line);
            if (kvMatch.Success)
            {
                var key = kvMatch.Groups["key"].Value.Trim();
                var val = kvMatch.Groups["val"].Value.Trim().Trim('"', '\'');
                if (key.Equals("tags", StringComparison.OrdinalIgnoreCase))
                {
                    if (val.StartsWith('[') && val.EndsWith(']'))
                    {
                        var inline = val[1..^1].Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                        currentTags!.AddRange(inline.Select(t => t.Trim('"', '\'')));
                    }
                }
                else
                {
                    current[key] = val;
                }
            }
            else if (line.TrimStart().StartsWith("- ", StringComparison.Ordinal) && currentTags is not null)
            {
                var tagVal = line.TrimStart()[2..].Trim().Trim('"', '\'');
                if (!string.IsNullOrEmpty(tagVal) && !tagVal.Contains(':'))
                {
                    currentTags.Add(tagVal);
                }
            }
        }

        FlushCurrent();
        return results;
    }

    private static bool TryBuildElement(
        Dictionary<string, string> map,
        List<string> rawTags,
        ElementState? fallbackState,
        out OniElement element)
    {
        element = null!;

        if (!map.TryGetValue("elementId", out var id) || string.IsNullOrWhiteSpace(id))
        {
            return false;
        }

        // 跳过禁用项或特殊不可用占位项（Vacuum/Void 等）
        if (map.TryGetValue("isDisabled", out var disabled) && disabled.Equals("true", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (id.Equals("Vacuum", StringComparison.OrdinalIgnoreCase) || id.Equals("Void", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        var existing = OniElementRepository.DefaultById.GetValueOrDefault(id);

        var state = ParseState(map.GetValueOrDefault("state"), fallbackState ?? existing?.State ?? ElementState.Solid);
        var shc = ParseDouble(map.GetValueOrDefault("specificHeatCapacity"), existing?.SpecificHeatCapacity ?? 0.5);
        var tc = ParseDouble(map.GetValueOrDefault("thermalConductivity"), existing?.ThermalConductivity ?? 1.0);
        var rad = ParseDouble(map.GetValueOrDefault("radiationAbsorptionFactor"), existing?.RadiationAbsorption ?? 0.5);
        var defaultMass = ParseDouble(map.GetValueOrDefault("defaultMass"), existing?.DefaultMass ?? (state == ElementState.Gas ? 1 : 1000));

        // 缺氧 YAML 中温度单位为开尔文 (K)，转换为 °C
        double? lowTemp = TryParseKelvinToCelsius(map.GetValueOrDefault("lowTemp")) ?? existing?.LowTemp;
        double? highTemp = TryParseKelvinToCelsius(map.GetValueOrDefault("highTemp")) ?? existing?.HighTemp;

        var category = TranslateCategory(map.GetValueOrDefault("materialCategory"), state, existing?.Category);
        var tags = BuildTags(state, category, rawTags, tc, shc, rad, highTemp, existing);

        var colorHex = existing?.ColorHex ?? state switch
        {
            ElementState.Solid => "#7E8FA6",
            ElementState.Liquid => "#3AA0FF",
            ElementState.Gas => "#A78BFA",
            _ => "#64748B"
        };

        element = new OniElement
        {
            Id = id,
            Name = existing?.Name ?? id,
            EnglishName = existing?.EnglishName ?? SplitPascalCase(id),
            State = state,
            Category = category,
            Tags = tags,
            SpecificHeatCapacity = shc,
            ThermalConductivity = tc,
            RadiationAbsorption = Math.Clamp(rad, 0.0, 1.0),
            LowTemp = lowTemp,
            LowTempTransition = map.GetValueOrDefault("lowTempTransitionTarget") ?? existing?.LowTempTransition,
            HighTemp = highTemp,
            HighTempTransition = map.GetValueOrDefault("highTempTransitionTarget") ?? existing?.HighTempTransition,
            OverheatMod = existing?.OverheatMod ?? 0,
            DecorMod = existing?.DecorMod ?? 0,
            DefaultMass = defaultMass,
            ColorHex = colorHex
        };

        return true;
    }

    private static ElementState ParseState(string? raw, ElementState fallback) =>
        raw?.Trim().ToLowerInvariant() switch
        {
            "solid" => ElementState.Solid,
            "liquid" => ElementState.Liquid,
            "gas" => ElementState.Gas,
            _ => fallback
        };

    private static double ParseDouble(string? raw, double fallback) =>
        double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : fallback;

    private static double? TryParseKelvinToCelsius(string? raw)
    {
        if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var k) && k > 0 && k < 9900)
        {
            return Math.Round(k - 273.15, 2);
        }
        return null;
    }

    private static string TranslateCategory(string? raw, ElementState state, string? existingCategory)
    {
        if (!string.IsNullOrWhiteSpace(existingCategory))
        {
            return existingCategory;
        }

        return raw?.Trim() switch
        {
            "RefinedMetal" => "精炼金属",
            "Metal" => "金属矿石",
            "BuildableRaw" => "原始矿物",
            "ManufacturedMaterial" => "人造材料",
            "ConsumableOre" => "消耗性矿石",
            "Agriculture" => "耕作材料",
            "Organics" => "有机材料",
            "Liquid" => "液体",
            "Breathable" => "可呼吸气体",
            "Unbreathable" => "气体",
            "Liquifiable" => "可液化固体",
            "Filter" => "过滤介质",
            _ => state switch
            {
                ElementState.Solid => "其他固体",
                ElementState.Liquid => "其他液体",
                ElementState.Gas => "其他气体",
                _ => "其他"
            }
        };
    }

    private static IReadOnlyList<string> BuildTags(
        ElementState state,
        string category,
        List<string> rawTags,
        double tc,
        double shc,
        double rad,
        double? highTemp,
        OniElement? existing)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (existing is not null)
        {
            foreach (var t in existing.Tags)
            {
                set.Add(t);
            }
        }

        set.Add(state switch
        {
            ElementState.Solid => "固体",
            ElementState.Liquid => "液体",
            ElementState.Gas => "气体",
            _ => "其他"
        });

        if (!string.IsNullOrWhiteSpace(category))
        {
            set.Add(category);
        }

        foreach (var raw in rawTags)
        {
            var mapped = raw switch
            {
                "RefinedMetal" => "精炼金属",
                "Metal" => "金属",
                "BuildableAny" or "BuildableRaw" => "可建造",
                "Insulator" => "隔热材料",
                "Transparent" => "透明材料",
                "RadiationShielding" => "辐射屏蔽",
                "CombustibleSolid" or "CombustibleLiquid" or "CombustibleGas" => "燃料",
                _ => raw
            };
            if (!string.IsNullOrWhiteSpace(mapped))
            {
                set.Add(mapped);
            }
        }

        if (tc >= 20)
        {
            set.Add("高导热");
        }
        if (shc >= 2.0)
        {
            set.Add("高比热");
        }
        if (rad >= 0.80)
        {
            set.Add("辐射屏蔽");
        }
        if (highTemp >= 1400)
        {
            set.Add("高熔点");
        }

        set.Add("游戏导入");
        return set.ToList();
    }

    private static string SplitPascalCase(string id) =>
        PascalSplitRegex().Replace(id, "$1 $2");

    /// <summary>尝试在本机常见 Steam 目录查找缺氧 StreamingAssets/elements 目录</summary>
    public static string? TryFindLocalOniElementsDirectory()
    {
        string[] candidates =
        [
            @"C:\Program Files (x86)\Steam\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\StreamingAssets\elements",
            @"D:\SteamLibrary\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\StreamingAssets\elements",
            @"E:\SteamLibrary\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\StreamingAssets\elements",
            @"F:\SteamLibrary\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\StreamingAssets\elements",
            @"D:\Steam\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\StreamingAssets\elements",
            @"E:\Steam\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\StreamingAssets\elements"
        ];

        return candidates.FirstOrDefault(Directory.Exists);
    }

    [GeneratedRegex(@"^\s*-\s*(?<key>[A-Za-z0-9_]+)\s*:\s*(?<val>.*)$")]
    private static partial Regex ListItemRegex();

    [GeneratedRegex(@"^\s*(?<key>[A-Za-z0-9_]+)\s*:\s*(?<val>.*)$")]
    private static partial Regex KeyValueRegex();

    [GeneratedRegex(@"([a-z])([A-Z])")]
    private static partial Regex PascalSplitRegex();
}
