using OniTools.Models;

namespace OniTools.Data;

public static class OniElementRepository
{
    public static IReadOnlyList<OniElement> DefaultElements { get; } =
    [
        // ==================== 精炼金属 (Refined Metal) ====================
        new()
        {
            Id = "Thermium", Name = "导热质", EnglishName = "Thermium", State = ElementState.Solid,
            Category = "精炼金属",
            Tags = ["固体", "精炼金属", "金属", "可建造", "太空材料", "超高导热", "高导热", "高熔点", "过热加成", "装饰加成", "辐射屏蔽"],
            SpecificHeatCapacity = 0.622, ThermalConductivity = 220.0, RadiationAbsorption = 0.85,
            HighTemp = 2676.85, HighTempTransition = "液态铌", OverheatMod = 900, DecorMod = 0.50,
            DefaultMass = 1000, ColorHex = "#4FD1C5"
        },
        new()
        {
            Id = "Aluminum", Name = "铝", EnglishName = "Aluminum", State = ElementState.Solid,
            Category = "精炼金属",
            Tags = ["固体", "精炼金属", "金属", "可建造", "超高导热", "高导热"],
            SpecificHeatCapacity = 0.910, ThermalConductivity = 205.0, RadiationAbsorption = 0.70,
            HighTemp = 660.30, HighTempTransition = "液态铝", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#8EC5FC"
        },
        new()
        {
            Id = "Cobalt", Name = "钴", EnglishName = "Cobalt", State = ElementState.Solid,
            Category = "精炼金属",
            Tags = ["固体", "精炼金属", "金属", "可建造", "高导热", "眼冒金星"],
            SpecificHeatCapacity = 0.420, ThermalConductivity = 100.0, RadiationAbsorption = 0.80,
            HighTemp = 1494.85, HighTempTransition = "液态钴", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#4A78E0"
        },
        new()
        {
            Id = "Iridium", Name = "铱", EnglishName = "Iridium", State = ElementState.Solid,
            Category = "精炼金属",
            Tags = ["固体", "精炼金属", "金属", "可建造", "高导热", "高熔点", "过热加成", "辐射屏蔽"],
            SpecificHeatCapacity = 0.130, ThermalConductivity = 147.0, RadiationAbsorption = 0.90,
            HighTemp = 2445.85, HighTempTransition = "液态铱", OverheatMod = 500, DecorMod = 0.20,
            DefaultMass = 1000, ColorHex = "#9EA3D6"
        },
        new()
        {
            Id = "Copper", Name = "铜", EnglishName = "Copper", State = ElementState.Solid,
            Category = "精炼金属",
            Tags = ["固体", "精炼金属", "金属", "可建造", "高导热", "装饰加成"],
            SpecificHeatCapacity = 0.386, ThermalConductivity = 60.0, RadiationAbsorption = 0.80,
            HighTemp = 1083.85, HighTempTransition = "液态铜", OverheatMod = 0, DecorMod = 0.20,
            DefaultMass = 1000, ColorHex = "#D97B48"
        },
        new()
        {
            Id = "Gold", Name = "金", EnglishName = "Gold", State = ElementState.Solid,
            Category = "精炼金属",
            Tags = ["固体", "精炼金属", "金属", "可建造", "高导热", "过热加成", "装饰加成", "辐射屏蔽"],
            SpecificHeatCapacity = 0.129, ThermalConductivity = 60.0, RadiationAbsorption = 0.82,
            HighTemp = 1063.85, HighTempTransition = "液态金", OverheatMod = 50, DecorMod = 0.50,
            DefaultMass = 1000, ColorHex = "#F6C945"
        },
        new()
        {
            Id = "Tungsten", Name = "钨", EnglishName = "Tungsten", State = ElementState.Solid,
            Category = "精炼金属",
            Tags = ["固体", "精炼金属", "金属", "可建造", "高导热", "高熔点", "辐射屏蔽"],
            SpecificHeatCapacity = 0.134, ThermalConductivity = 60.0, RadiationAbsorption = 0.85,
            HighTemp = 3421.85, HighTempTransition = "液态钨", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#637381"
        },
        new()
        {
            Id = "Iron", Name = "铁", EnglishName = "Iron", State = ElementState.Solid,
            Category = "精炼金属",
            Tags = ["固体", "精炼金属", "金属", "可建造", "高导热", "高熔点"],
            SpecificHeatCapacity = 0.449, ThermalConductivity = 55.0, RadiationAbsorption = 0.80,
            HighTemp = 1534.85, HighTempTransition = "液态铁", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#9EA7B3"
        },
        new()
        {
            Id = "Steel", Name = "钢", EnglishName = "Steel", State = ElementState.Solid,
            Category = "精炼金属",
            Tags = ["固体", "精炼金属", "金属", "可建造", "高熔点", "高导热", "过热加成", "辐射屏蔽"],
            SpecificHeatCapacity = 0.490, ThermalConductivity = 54.0, RadiationAbsorption = 0.85,
            HighTemp = 2426.85, HighTempTransition = "液态钢", OverheatMod = 200, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#7A869A"
        },
        new()
        {
            Id = "Niobium", Name = "铌", EnglishName = "Niobium", State = ElementState.Solid,
            Category = "精炼金属",
            Tags = ["固体", "精炼金属", "金属", "可建造", "太空材料", "高导热", "高熔点", "过热加成", "装饰加成", "辐射屏蔽"],
            SpecificHeatCapacity = 0.265, ThermalConductivity = 54.0, RadiationAbsorption = 0.85,
            HighTemp = 2476.85, HighTempTransition = "液态铌", OverheatMod = 500, DecorMod = 0.50,
            DefaultMass = 1000, ColorHex = "#6B8E9B"
        },
        new()
        {
            Id = "Nickel", Name = "镍", EnglishName = "Nickel", State = ElementState.Solid,
            Category = "精炼金属",
            Tags = ["固体", "精炼金属", "金属", "可建造", "高导热", "高熔点"],
            SpecificHeatCapacity = 0.444, ThermalConductivity = 55.0, RadiationAbsorption = 0.80,
            HighTemp = 1454.85, HighTempTransition = "液态镍", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#A7B5A5"
        },
        new()
        {
            Id = "Lead", Name = "铅", EnglishName = "Lead", State = ElementState.Solid,
            Category = "精炼金属",
            Tags = ["固体", "精炼金属", "金属", "可建造", "高导热", "辐射屏蔽"],
            SpecificHeatCapacity = 0.128, ThermalConductivity = 35.2, RadiationAbsorption = 0.85,
            HighTemp = 327.50, HighTempTransition = "液态铅", OverheatMod = -20, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#5D6472"
        },
        new()
        {
            Id = "DepletedUranium", Name = "贫铀", EnglishName = "Depleted Uranium", State = ElementState.Solid,
            Category = "精炼金属",
            Tags = ["固体", "精炼金属", "金属", "可建造", "辐射屏蔽", "眼冒金星"],
            SpecificHeatCapacity = 1.000, ThermalConductivity = 20.0, RadiationAbsorption = 0.85,
            HighTemp = 132.85, HighTempTransition = "液态铀", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#4C8C5A"
        },
        new()
        {
            Id = "SolidMercury", Name = "固态汞", EnglishName = "Solid Mercury", State = ElementState.Solid,
            Category = "精炼金属",
            Tags = ["固体", "精炼金属", "金属", "寒霜行星包", "辐射屏蔽"],
            SpecificHeatCapacity = 0.140, ThermalConductivity = 8.3, RadiationAbsorption = 0.85,
            HighTemp = -38.85, HighTempTransition = "汞", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#B4C2CF"
        },

        // ==================== 金属矿石 (Metal Ore) ====================
        new()
        {
            Id = "AluminumOre", Name = "铝矿", EnglishName = "Aluminum Ore", State = ElementState.Solid,
            Category = "金属矿石",
            Tags = ["固体", "金属矿石", "金属", "可建造", "高导热"],
            SpecificHeatCapacity = 0.910, ThermalConductivity = 20.5, RadiationAbsorption = 0.70,
            HighTemp = 1083.85, HighTempTransition = "液态铝", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 800, ColorHex = "#7BA8E0"
        },
        new()
        {
            Id = "UraniumOre", Name = "铀矿", EnglishName = "Uranium Ore", State = ElementState.Solid,
            Category = "金属矿石",
            Tags = ["固体", "金属矿石", "金属", "可建造", "放射性", "眼冒金星"],
            SpecificHeatCapacity = 1.000, ThermalConductivity = 20.0, RadiationAbsorption = 0.80,
            HighTemp = 132.85, HighTempTransition = "液态铀", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 800, ColorHex = "#57C76F"
        },
        new()
        {
            Id = "Wolframite", Name = "黑钨矿", EnglishName = "Wolframite", State = ElementState.Solid,
            Category = "金属矿石",
            Tags = ["固体", "金属矿石", "金属", "可建造", "高熔点"],
            SpecificHeatCapacity = 0.134, ThermalConductivity = 15.0, RadiationAbsorption = 0.75,
            HighTemp = 2926.85, HighTempTransition = "液态钨", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 800, ColorHex = "#6B6782"
        },
        new()
        {
            Id = "Cinnabar", Name = "朱砂矿", EnglishName = "Cinnabar Ore", State = ElementState.Solid,
            Category = "金属矿石",
            Tags = ["固体", "金属矿石", "金属", "可建造", "寒霜行星包"],
            SpecificHeatCapacity = 0.140, ThermalConductivity = 4.5, RadiationAbsorption = 0.75,
            HighTemp = 579.85, HighTempTransition = "液态硫", OverheatMod = 0, DecorMod = 0.10,
            DefaultMass = 800, ColorHex = "#C94A4A"
        },
        new()
        {
            Id = "Cuprite", Name = "铜矿", EnglishName = "Copper Ore", State = ElementState.Solid,
            Category = "金属矿石",
            Tags = ["固体", "金属矿石", "金属", "可建造", "装饰加成"],
            SpecificHeatCapacity = 0.386, ThermalConductivity = 4.5, RadiationAbsorption = 0.75,
            HighTemp = 1083.85, HighTempTransition = "液态铜", OverheatMod = 0, DecorMod = 0.10,
            DefaultMass = 800, ColorHex = "#C46D45"
        },
        new()
        {
            Id = "Cobaltite", Name = "钴矿", EnglishName = "Cobalt Ore", State = ElementState.Solid,
            Category = "金属矿石",
            Tags = ["固体", "金属矿石", "金属", "可建造", "眼冒金星"],
            SpecificHeatCapacity = 0.420, ThermalConductivity = 4.0, RadiationAbsorption = 0.75,
            HighTemp = 1494.85, HighTempTransition = "液态钴", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 800, ColorHex = "#4769A8"
        },
        new()
        {
            Id = "IronOre", Name = "铁矿", EnglishName = "Iron Ore", State = ElementState.Solid,
            Category = "金属矿石",
            Tags = ["固体", "金属矿石", "金属", "可建造", "高熔点"],
            SpecificHeatCapacity = 0.449, ThermalConductivity = 4.0, RadiationAbsorption = 0.75,
            HighTemp = 1534.85, HighTempTransition = "液态铁", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 800, ColorHex = "#8C6F65"
        },
        new()
        {
            Id = "FoolsGold", Name = "黄铁矿", EnglishName = "Pyrite", State = ElementState.Solid,
            Category = "金属矿石",
            Tags = ["固体", "金属矿石", "金属", "可建造", "装饰加成"],
            SpecificHeatCapacity = 0.449, ThermalConductivity = 4.0, RadiationAbsorption = 0.75,
            HighTemp = 1083.85, HighTempTransition = "液态铁", OverheatMod = 0, DecorMod = 0.10,
            DefaultMass = 800, ColorHex = "#C9B063"
        },
        new()
        {
            Id = "NickelOre", Name = "镍矿", EnglishName = "Nickel Ore", State = ElementState.Solid,
            Category = "金属矿石",
            Tags = ["固体", "金属矿石", "金属", "可建造"],
            SpecificHeatCapacity = 0.444, ThermalConductivity = 4.0, RadiationAbsorption = 0.75,
            HighTemp = 1454.85, HighTempTransition = "液态镍", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 800, ColorHex = "#829980"
        },
        new()
        {
            Id = "GoldAmalgam", Name = "金汞齐", EnglishName = "Gold Amalgam", State = ElementState.Solid,
            Category = "金属矿石",
            Tags = ["固体", "金属矿石", "金属", "可建造", "过热加成", "装饰加成"],
            SpecificHeatCapacity = 0.150, ThermalConductivity = 2.0, RadiationAbsorption = 0.75,
            HighTemp = 1063.85, HighTempTransition = "液态金", OverheatMod = 50, DecorMod = 0.10,
            DefaultMass = 800, ColorHex = "#D9B44A"
        },

        // ==================== 原始矿物与建筑材料 (Raw Mineral & Manufactured) ====================
        new()
        {
            Id = "Diamond", Name = "钻石", EnglishName = "Diamond", State = ElementState.Solid,
            Category = "特殊固体",
            Tags = ["固体", "透明材料", "可建造", "高导热", "高熔点", "装饰加成"],
            SpecificHeatCapacity = 0.516, ThermalConductivity = 80.0, RadiationAbsorption = 0.75,
            HighTemp = 3926.85, HighTempTransition = "液态碳", OverheatMod = 0, DecorMod = 0.20,
            DefaultMass = 1000, ColorHex = "#7CE8FF"
        },
        new()
        {
            Id = "SuperInsulator", Name = "隔热质", EnglishName = "Insulation", State = ElementState.Solid,
            Category = "人造材料",
            Tags = ["固体", "人造材料", "隔热材料", "太空材料", "可建造", "高熔点", "高比热"],
            SpecificHeatCapacity = 5.570, ThermalConductivity = 0.00001, RadiationAbsorption = 0.65,
            HighTemp = 3621.85, HighTempTransition = "岩浆", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 400, ColorHex = "#9B72CF"
        },
        new()
        {
            Id = "Abyssalite", Name = "深渊晶石", EnglishName = "Abyssalite", State = ElementState.Solid,
            Category = "特殊固体",
            Tags = ["固体", "隔热材料", "高熔点", "高比热", "辐射屏蔽"],
            SpecificHeatCapacity = 4.000, ThermalConductivity = 0.00001, RadiationAbsorption = 0.80,
            HighTemp = 3421.85, HighTempTransition = "液态钨", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 500, ColorHex = "#5E4B73"
        },
        new()
        {
            Id = "Ceramic", Name = "陶瓷", EnglishName = "Ceramic", State = ElementState.Solid,
            Category = "人造材料",
            Tags = ["固体", "人造材料", "隔热材料", "可建造", "高熔点", "过热加成"],
            SpecificHeatCapacity = 0.840, ThermalConductivity = 0.62, RadiationAbsorption = 0.65,
            HighTemp = 1849.85, HighTempTransition = "岩浆", OverheatMod = 200, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#E8E4DC"
        },
        new()
        {
            Id = "Plastic", Name = "塑料", EnglishName = "Plastic", State = ElementState.Solid,
            Category = "人造材料",
            Tags = ["固体", "人造材料", "隔热材料", "可建造", "辐射屏蔽"],
            SpecificHeatCapacity = 1.920, ThermalConductivity = 0.15, RadiationAbsorption = 0.80,
            HighTemp = 159.85, HighTempTransition = "石脑油", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 500, ColorHex = "#D9668A"
        },
        new()
        {
            Id = "HardPolypropylene", Name = "塑木", EnglishName = "Plastium", State = ElementState.Solid,
            Category = "人造材料",
            Tags = ["固体", "人造材料", "隔热材料", "可建造", "高熔点", "辐射屏蔽"],
            SpecificHeatCapacity = 1.920, ThermalConductivity = 0.15, RadiationAbsorption = 0.80,
            HighTemp = 1826.85, HighTempTransition = "石脑油", OverheatMod = 200, DecorMod = 0.20,
            DefaultMass = 500, ColorHex = "#C25E9B"
        },
        new()
        {
            Id = "Glass", Name = "玻璃", EnglishName = "Glass", State = ElementState.Solid,
            Category = "人造材料",
            Tags = ["固体", "人造材料", "透明材料", "可建造"],
            SpecificHeatCapacity = 0.840, ThermalConductivity = 1.11, RadiationAbsorption = 0.65,
            HighTemp = 1126.85, HighTempTransition = "熔融玻璃", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#A7D8DE"
        },
        new()
        {
            Id = "Granite", Name = "花岗岩", EnglishName = "Granite", State = ElementState.Solid,
            Category = "原始矿物",
            Tags = ["固体", "原始矿物", "可建造", "装饰加成"],
            SpecificHeatCapacity = 0.790, ThermalConductivity = 3.39, RadiationAbsorption = 0.75,
            HighTemp = 668.85, HighTempTransition = "岩浆", OverheatMod = 15, DecorMod = 0.20,
            DefaultMass = 1840, ColorHex = "#8F7C7C"
        },
        new()
        {
            Id = "SandStone", Name = "砂岩", EnglishName = "Sandstone", State = ElementState.Solid,
            Category = "原始矿物",
            Tags = ["固体", "原始矿物", "可建造", "装饰加成"],
            SpecificHeatCapacity = 0.800, ThermalConductivity = 2.9, RadiationAbsorption = 0.75,
            HighTemp = 926.85, HighTempTransition = "岩浆", OverheatMod = 0, DecorMod = 0.10,
            DefaultMass = 1840, ColorHex = "#C7A66B"
        },
        new()
        {
            Id = "IgneousRock", Name = "火成岩", EnglishName = "Igneous Rock", State = ElementState.Solid,
            Category = "原始矿物",
            Tags = ["固体", "原始矿物", "隔热材料", "可建造"],
            SpecificHeatCapacity = 1.000, ThermalConductivity = 2.0, RadiationAbsorption = 0.75,
            HighTemp = 1409.85, HighTempTransition = "岩浆", OverheatMod = 15, DecorMod = 0.0,
            DefaultMass = 1840, ColorHex = "#8C5858"
        },
        new()
        {
            Id = "Obsidian", Name = "黑曜石", EnglishName = "Obsidian", State = ElementState.Solid,
            Category = "原始矿物",
            Tags = ["固体", "原始矿物", "可建造", "高熔点"],
            SpecificHeatCapacity = 0.200, ThermalConductivity = 2.0, RadiationAbsorption = 0.75,
            HighTemp = 2726.85, HighTempTransition = "岩浆", OverheatMod = 15, DecorMod = 0.0,
            DefaultMass = 1840, ColorHex = "#483E52"
        },
        new()
        {
            Id = "SedimentaryRock", Name = "沉积岩", EnglishName = "Sedimentary Rock", State = ElementState.Solid,
            Category = "原始矿物",
            Tags = ["固体", "原始矿物", "可建造"],
            SpecificHeatCapacity = 0.200, ThermalConductivity = 2.0, RadiationAbsorption = 0.75,
            HighTemp = 926.85, HighTempTransition = "岩浆", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1840, ColorHex = "#8B816F"
        },
        new()
        {
            Id = "MaficRock", Name = "镁铁质岩", EnglishName = "Mafic Rock", State = ElementState.Solid,
            Category = "原始矿物",
            Tags = ["固体", "原始矿物", "隔热材料", "可建造"],
            SpecificHeatCapacity = 0.200, ThermalConductivity = 1.0, RadiationAbsorption = 0.75,
            HighTemp = 1409.85, HighTempTransition = "岩浆", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1840, ColorHex = "#636B61"
        },
        new()
        {
            Id = "Fossil", Name = "化石", EnglishName = "Fossil", State = ElementState.Solid,
            Category = "原始矿物",
            Tags = ["固体", "原始矿物", "可建造"],
            SpecificHeatCapacity = 0.910, ThermalConductivity = 2.0, RadiationAbsorption = 0.75,
            HighTemp = 1338.85, HighTempTransition = "岩浆", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#B3AC9B"
        },
        new()
        {
            Id = "Shale", Name = "页岩", EnglishName = "Shale", State = ElementState.Solid,
            Category = "原始矿物",
            Tags = ["固体", "原始矿物", "可建造"],
            SpecificHeatCapacity = 0.900, ThermalConductivity = 2.0, RadiationAbsorption = 0.75,
            HighTemp = 1409.85, HighTempTransition = "岩浆", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1840, ColorHex = "#6D7378"
        },
        new()
        {
            Id = "WoodLog", Name = "木材", EnglishName = "Wood", State = ElementState.Solid,
            Category = "有机材料",
            Tags = ["固体", "有机材料", "可建造", "隔热材料", "寒霜行星包"],
            SpecificHeatCapacity = 2.300, ThermalConductivity = 0.22, RadiationAbsorption = 0.65,
            HighTemp = 476.85, HighTempTransition = "精炼碳", OverheatMod = 0, DecorMod = 0.10,
            DefaultMass = 500, ColorHex = "#9E6B43"
        },
        new()
        {
            Id = "Amber", Name = "琥珀", EnglishName = "Amber", State = ElementState.Solid,
            Category = "有机材料",
            Tags = ["固体", "有机材料", "透明材料"],
            SpecificHeatCapacity = 1.600, ThermalConductivity = 0.20, RadiationAbsorption = 0.70,
            HighTemp = 125.00, HighTempTransition = "液态树脂", OverheatMod = 0, DecorMod = 0.20,
            DefaultMass = 600, ColorHex = "#E59824"
        },

        // ==================== 消耗性矿石、工业与冰类固体 ====================
        new()
        {
            Id = "RefinedCarbon", Name = "精炼碳", EnglishName = "Refined Carbon", State = ElementState.Solid,
            Category = "工业原料",
            Tags = ["固体", "工业原料", "高熔点"],
            SpecificHeatCapacity = 1.740, ThermalConductivity = 3.12, RadiationAbsorption = 0.75,
            HighTemp = 4326.85, HighTempTransition = "液态碳", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#3E434D"
        },
        new()
        {
            Id = "Carbon", Name = "煤炭", EnglishName = "Coal", State = ElementState.Solid,
            Category = "消耗性矿石",
            Tags = ["固体", "消耗性矿石", "燃料"],
            SpecificHeatCapacity = 0.710, ThermalConductivity = 1.25, RadiationAbsorption = 0.75,
            HighTemp = 276.85, HighTempTransition = "精炼碳", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 600, ColorHex = "#353942"
        },
        new()
        {
            Id = "Peat", Name = "泥炭", EnglishName = "Peat", State = ElementState.Solid,
            Category = "消耗性矿石",
            Tags = ["固体", "消耗性矿石", "燃料", "有机材料"],
            SpecificHeatCapacity = 1.800, ThermalConductivity = 0.40, RadiationAbsorption = 0.65,
            HighTemp = 276.85, HighTempTransition = "泥土", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 600, ColorHex = "#5E4836"
        },
        new()
        {
            Id = "SlimeMold", Name = "菌泥 / 粘液", EnglishName = "Slime", State = ElementState.Solid,
            Category = "有机材料",
            Tags = ["固体", "有机材料", "粘稠物质"],
            SpecificHeatCapacity = 0.200, ThermalConductivity = 2.0, RadiationAbsorption = 0.65,
            HighTemp = 125.00, HighTempTransition = "泥土", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#7FA650"
        },
        new()
        {
            Id = "Algae", Name = "藻类", EnglishName = "Algae", State = ElementState.Solid,
            Category = "有机材料",
            Tags = ["固体", "有机材料"],
            SpecificHeatCapacity = 0.200, ThermalConductivity = 2.0, RadiationAbsorption = 0.65,
            HighTemp = 125.00, HighTempTransition = "泥土", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 200, ColorHex = "#3D8F52"
        },
        new()
        {
            Id = "Dirt", Name = "泥土", EnglishName = "Dirt", State = ElementState.Solid,
            Category = "耕作材料",
            Tags = ["固体", "耕作材料"],
            SpecificHeatCapacity = 1.480, ThermalConductivity = 2.0, RadiationAbsorption = 0.65,
            HighTemp = 326.85, HighTempTransition = "沙子", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1840, ColorHex = "#7A5A3E"
        },
        new()
        {
            Id = "ToxicSand", Name = "污染土", EnglishName = "Polluted Dirt", State = ElementState.Solid,
            Category = "耕作材料",
            Tags = ["固体", "耕作材料"],
            SpecificHeatCapacity = 0.830, ThermalConductivity = 2.0, RadiationAbsorption = 0.65,
            HighTemp = 1712.85, HighTempTransition = "熔融玻璃", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#6E6642"
        },
        new()
        {
            Id = "Mud", Name = "泥浆", EnglishName = "Mud", State = ElementState.Solid,
            Category = "耕作材料",
            Tags = ["固体", "耕作材料", "眼冒金星", "粘稠物质"],
            SpecificHeatCapacity = 1.480, ThermalConductivity = 2.0, RadiationAbsorption = 0.65,
            HighTemp = 105.00, HighTempTransition = "泥土", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#6E5846"
        },
        new()
        {
            Id = "ToxicMud", Name = "污染泥", EnglishName = "Polluted Mud", State = ElementState.Solid,
            Category = "耕作材料",
            Tags = ["固体", "耕作材料", "眼冒金星", "粘稠物质"],
            SpecificHeatCapacity = 1.480, ThermalConductivity = 2.0, RadiationAbsorption = 0.65,
            HighTemp = 125.00, HighTempTransition = "污染土", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#5A6B3F"
        },
        new()
        {
            Id = "Sand", Name = "沙子", EnglishName = "Sand", State = ElementState.Solid,
            Category = "过滤介质",
            Tags = ["固体", "过滤介质"],
            SpecificHeatCapacity = 0.830, ThermalConductivity = 2.5, RadiationAbsorption = 0.65,
            HighTemp = 1712.85, HighTempTransition = "熔融玻璃", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#D6C287"
        },
        new()
        {
            Id = "Clay", Name = "粘土", EnglishName = "Clay", State = ElementState.Solid,
            Category = "耕作材料",
            Tags = ["固体", "耕作材料"],
            SpecificHeatCapacity = 0.920, ThermalConductivity = 2.0, RadiationAbsorption = 0.65,
            HighTemp = 926.85, HighTempTransition = "陶瓷", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#A88875"
        },
        new()
        {
            Id = "Salt", Name = "盐", EnglishName = "Salt", State = ElementState.Solid,
            Category = "消耗性矿石",
            Tags = ["固体", "消耗性矿石"],
            SpecificHeatCapacity = 0.700, ThermalConductivity = 0.444, RadiationAbsorption = 0.65,
            HighTemp = 799.85, HighTempTransition = "液态盐", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 500, ColorHex = "#E6EDF2"
        },
        new()
        {
            Id = "BleachStone", Name = "漂白石", EnglishName = "Bleach Stone", State = ElementState.Solid,
            Category = "消耗性矿石",
            Tags = ["固体", "消耗性矿石"],
            SpecificHeatCapacity = 0.500, ThermalConductivity = 4.0, RadiationAbsorption = 0.65,
            HighTemp = 668.85, HighTempTransition = "氯气", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 500, ColorHex = "#C2D980"
        },
        new()
        {
            Id = "OxyRock", Name = "氧石", EnglishName = "Oxylite", State = ElementState.Solid,
            Category = "消耗性矿石",
            Tags = ["固体", "消耗性矿石"],
            SpecificHeatCapacity = 1.000, ThermalConductivity = 2.0, RadiationAbsorption = 0.65,
            HighTemp = 1409.85, HighTempTransition = "岩浆", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 600, ColorHex = "#80E0E8"
        },
        new()
        {
            Id = "Sulfur", Name = "硫", EnglishName = "Sulfur", State = ElementState.Solid,
            Category = "消耗性矿石",
            Tags = ["固体", "消耗性矿石", "眼冒金星"],
            SpecificHeatCapacity = 0.700, ThermalConductivity = 0.20, RadiationAbsorption = 0.65,
            HighTemp = 115.20, HighTempTransition = "液态硫", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 800, ColorHex = "#E8D44D"
        },
        new()
        {
            Id = "Phosphorite", Name = "磷矿", EnglishName = "Phosphorite", State = ElementState.Solid,
            Category = "耕作材料",
            Tags = ["固体", "耕作材料"],
            SpecificHeatCapacity = 0.150, ThermalConductivity = 2.0, RadiationAbsorption = 0.65,
            HighTemp = 243.85, HighTempTransition = "液态磷", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 600, ColorHex = "#9E6CB8"
        },
        new()
        {
            Id = "Phosphorus", Name = "精炼磷", EnglishName = "Refined Phosphorus", State = ElementState.Solid,
            Category = "工业原料",
            Tags = ["固体", "工业原料"],
            SpecificHeatCapacity = 0.770, ThermalConductivity = 0.236, RadiationAbsorption = 0.65,
            HighTemp = 44.15, HighTempTransition = "液态磷", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 500, ColorHex = "#C48EE0"
        },
        new()
        {
            Id = "Fertilizer", Name = "肥料", EnglishName = "Fertilizer", State = ElementState.Solid,
            Category = "耕作材料",
            Tags = ["固体", "耕作材料"],
            SpecificHeatCapacity = 0.830, ThermalConductivity = 2.0, RadiationAbsorption = 0.65,
            HighTemp = 125.00, HighTempTransition = "泥土", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 500, ColorHex = "#A37E52"
        },
        new()
        {
            Id = "MilkFat", Name = "咸乳蜡", EnglishName = "Brackwax", State = ElementState.Solid,
            Category = "有机材料",
            Tags = ["固体", "有机材料", "隔热材料"],
            SpecificHeatCapacity = 3.500, ThermalConductivity = 0.25, RadiationAbsorption = 0.65,
            HighTemp = 79.85, HighTempTransition = "液态石脑油", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 500, ColorHex = "#E8DFC8"
        },
        new()
        {
            Id = "Isoresin", Name = "异构树脂", EnglishName = "Isoresin", State = ElementState.Solid,
            Category = "太空材料",
            Tags = ["固体", "太空材料", "隔热材料"],
            SpecificHeatCapacity = 1.300, ThermalConductivity = 0.17, RadiationAbsorption = 0.65,
            HighTemp = 200.00, HighTempTransition = "石脑油", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 100, ColorHex = "#D49B42"
        },
        new()
        {
            Id = "Fullerene", Name = "富勒烯", EnglishName = "Fullerene", State = ElementState.Solid,
            Category = "太空材料",
            Tags = ["固体", "太空材料", "高熔点"],
            SpecificHeatCapacity = 0.710, ThermalConductivity = 4.0, RadiationAbsorption = 0.75,
            HighTemp = 4326.85, HighTempTransition = "液态碳", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 100, ColorHex = "#4B5668"
        },
        new()
        {
            Id = "Graphite", Name = "石墨", EnglishName = "Graphite", State = ElementState.Solid,
            Category = "工业原料",
            Tags = ["固体", "工业原料", "眼冒金星", "高熔点"],
            SpecificHeatCapacity = 0.710, ThermalConductivity = 1.25, RadiationAbsorption = 0.75,
            HighTemp = 4326.85, HighTempTransition = "液态碳", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 500, ColorHex = "#515863"
        },
        new()
        {
            Id = "Regolith", Name = "浮土", EnglishName = "Regolith", State = ElementState.Solid,
            Category = "过滤介质",
            Tags = ["固体", "太空材料", "过滤介质"],
            SpecificHeatCapacity = 0.200, ThermalConductivity = 1.0, RadiationAbsorption = 0.65,
            HighTemp = 1409.85, HighTempTransition = "岩浆", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#7F7D85"
        },
        new()
        {
            Id = "EnrichedUranium", Name = "浓缩铀", EnglishName = "Enriched Uranium", State = ElementState.Solid,
            Category = "核燃料",
            Tags = ["固体", "放射性", "眼冒金星"],
            SpecificHeatCapacity = 1.000, ThermalConductivity = 20.0, RadiationAbsorption = 0.85,
            HighTemp = 132.85, HighTempTransition = "液态铀", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 100, ColorHex = "#39E575"
        },
        new()
        {
            Id = "Ice", Name = "冰", EnglishName = "Ice", State = ElementState.Solid,
            Category = "可液化固体",
            Tags = ["固体", "可建造", "高比热"],
            SpecificHeatCapacity = 2.050, ThermalConductivity = 2.18, RadiationAbsorption = 0.65,
            HighTemp = -0.65, HighTempTransition = "水", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#9BE1FF"
        },
        new()
        {
            Id = "DirtyIce", Name = "污染冰", EnglishName = "Polluted Ice", State = ElementState.Solid,
            Category = "可液化固体",
            Tags = ["固体", "高比热"],
            SpecificHeatCapacity = 3.050, ThermalConductivity = 2.18, RadiationAbsorption = 0.65,
            HighTemp = -20.65, HighTempTransition = "污染水", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#95B870"
        },
        new()
        {
            Id = "BrineIce", Name = "浓盐冰", EnglishName = "Brine Ice", State = ElementState.Solid,
            Category = "可液化固体",
            Tags = ["固体", "高比热"],
            SpecificHeatCapacity = 3.400, ThermalConductivity = 2.18, RadiationAbsorption = 0.65,
            HighTemp = -16.50, HighTempTransition = "浓盐水", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#A2D4E0"
        },
        new()
        {
            Id = "Snow", Name = "雪", EnglishName = "Snow", State = ElementState.Solid,
            Category = "可液化固体",
            Tags = ["固体", "可建造", "高比热", "寒霜行星包"],
            SpecificHeatCapacity = 2.050, ThermalConductivity = 2.18, RadiationAbsorption = 0.65,
            HighTemp = -0.65, HighTempTransition = "水", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 500, ColorHex = "#EBF7FF"
        },
        new()
        {
            Id = "SolidCarbonDioxide", Name = "固态二氧化碳 (干冰)", EnglishName = "Solid Carbon Dioxide", State = ElementState.Solid,
            Category = "低温固体",
            Tags = ["固体", "低温材料"],
            SpecificHeatCapacity = 0.846, ThermalConductivity = 1.46, RadiationAbsorption = 0.65,
            HighTemp = -56.55, HighTempTransition = "液态二氧化碳", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#8E94A0"
        },
        new()
        {
            Id = "SolidResin", Name = "固态树脂", EnglishName = "Solid Resin", State = ElementState.Solid,
            Category = "有机材料",
            Tags = ["固体", "有机材料", "眼冒金星"],
            SpecificHeatCapacity = 1.100, ThermalConductivity = 0.17, RadiationAbsorption = 0.65,
            HighTemp = 20.00, HighTempTransition = "液态树脂", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 500, ColorHex = "#C28634"
        },
        new()
        {
            Id = "SolidNectar", Name = "固态花蜜", EnglishName = "Solid Nectar", State = ElementState.Solid,
            Category = "有机材料",
            Tags = ["固体", "有机材料", "寒霜行星包"],
            SpecificHeatCapacity = 4.100, ThermalConductivity = 0.60, RadiationAbsorption = 0.65,
            HighTemp = -82.50, HighTempTransition = "花蜜", OverheatMod = 0, DecorMod = 0.0,
            DefaultMass = 1000, ColorHex = "#F0BA46"
        },

        // ==================== 液体全集 (Liquids) ====================
        new()
        {
            Id = "SuperCoolant", Name = "超级冷却剂", EnglishName = "Super Coolant", State = ElementState.Liquid,
            Category = "太空液体",
            Tags = ["液体", "太空材料", "高比热", "高导热", "冷却剂"],
            SpecificHeatCapacity = 8.440, ThermalConductivity = 9.46, RadiationAbsorption = 0.80,
            LowTemp = -271.15, LowTempTransition = "固态超级冷却剂",
            HighTemp = 436.85, HighTempTransition = "气态超级冷却剂",
            DefaultMass = 1000, ColorHex = "#E667AF"
        },
        new()
        {
            Id = "NuclearWaste", Name = "核废料", EnglishName = "Nuclear Waste", State = ElementState.Liquid,
            Category = "特殊液体",
            Tags = ["液体", "高比热", "放射性", "眼冒金星", "冷却剂"],
            SpecificHeatCapacity = 7.440, ThermalConductivity = 6.0, RadiationAbsorption = 0.80,
            LowTemp = 26.85, LowTempTransition = "固态核废料",
            HighTemp = 526.85, HighTempTransition = "核尘埃",
            DefaultMass = 1000, ColorHex = "#8EE000"
        },
        new()
        {
            Id = "Water", Name = "水", EnglishName = "Water", State = ElementState.Liquid,
            Category = "常见液体",
            Tags = ["液体", "高比热", "冷却剂"],
            SpecificHeatCapacity = 4.179, ThermalConductivity = 0.609, RadiationAbsorption = 0.80,
            LowTemp = -0.65, LowTempTransition = "冰",
            HighTemp = 99.35, HighTempTransition = "蒸汽",
            DefaultMass = 1000, ColorHex = "#3AA0FF"
        },
        new()
        {
            Id = "DirtyWater", Name = "污染水", EnglishName = "Polluted Water", State = ElementState.Liquid,
            Category = "常见液体",
            Tags = ["液体", "高比热", "冷却剂"],
            SpecificHeatCapacity = 4.179, ThermalConductivity = 0.58, RadiationAbsorption = 0.80,
            LowTemp = -20.65, LowTempTransition = "污染冰",
            HighTemp = 119.35, HighTempTransition = "蒸汽",
            DefaultMass = 1000, ColorHex = "#7A9E35"
        },
        new()
        {
            Id = "SaltWater", Name = "盐水", EnglishName = "Salt Water", State = ElementState.Liquid,
            Category = "常见液体",
            Tags = ["液体", "高比热", "冷却剂"],
            SpecificHeatCapacity = 4.100, ThermalConductivity = 0.609, RadiationAbsorption = 0.80,
            LowTemp = -7.50, LowTempTransition = "浓盐冰",
            HighTemp = 99.69, HighTempTransition = "蒸汽",
            DefaultMass = 1100, ColorHex = "#63B8E8"
        },
        new()
        {
            Id = "Brine", Name = "浓盐水", EnglishName = "Brine", State = ElementState.Liquid,
            Category = "常见液体",
            Tags = ["液体", "高比热", "冷却剂"],
            SpecificHeatCapacity = 3.400, ThermalConductivity = 0.609, RadiationAbsorption = 0.80,
            LowTemp = -22.50, LowTempTransition = "浓盐冰",
            HighTemp = 102.75, HighTempTransition = "蒸汽",
            DefaultMass = 1200, ColorHex = "#8EC9D9"
        },
        new()
        {
            Id = "SugarWater", Name = "花蜜", EnglishName = "Nectar", State = ElementState.Liquid,
            Category = "有机液体",
            Tags = ["液体", "有机材料", "高比热", "冷却剂", "寒霜行星包", "粘稠物质"],
            SpecificHeatCapacity = 4.100, ThermalConductivity = 0.609, RadiationAbsorption = 0.80,
            LowTemp = -82.50, LowTempTransition = "固态花蜜",
            HighTemp = 160.00, HighTempTransition = "蒸汽",
            DefaultMass = 1000, ColorHex = "#F5C242"
        },
        new()
        {
            Id = "Milk", Name = "咸乳", EnglishName = "Brackene", State = ElementState.Liquid,
            Category = "有机液体",
            Tags = ["液体", "有机材料", "高比热", "粘稠物质"],
            SpecificHeatCapacity = 3.500, ThermalConductivity = 0.60, RadiationAbsorption = 0.80,
            LowTemp = -10.15, LowTempTransition = "固态咸乳",
            HighTemp = 79.85, HighTempTransition = "咸乳蜡",
            DefaultMass = 1000, ColorHex = "#F2EFE4"
        },
        new()
        {
            Id = "Resin", Name = "液态树脂", EnglishName = "Liquid Resin", State = ElementState.Liquid,
            Category = "有机液体",
            Tags = ["液体", "有机材料", "眼冒金星", "粘稠物质"],
            SpecificHeatCapacity = 1.100, ThermalConductivity = 0.17, RadiationAbsorption = 0.80,
            LowTemp = 20.00, LowTempTransition = "固态树脂",
            HighTemp = 125.00, HighTempTransition = "蒸汽 / 异构树脂",
            DefaultMass = 500, ColorHex = "#D98E2B"
        },
        new()
        {
            Id = "PhytoOil", Name = "植物油", EnglishName = "Phyto Oil", State = ElementState.Liquid,
            Category = "有机液体",
            Tags = ["液体", "有机材料", "粘稠物质", "高温流体"],
            SpecificHeatCapacity = 1.760, ThermalConductivity = 2.0, RadiationAbsorption = 0.80,
            LowTemp = -10.15, LowTempTransition = "泥土",
            HighTemp = 300.00, HighTempTransition = "液态石脑油",
            DefaultMass = 870, ColorHex = "#B3B842"
        },
        new()
        {
            Id = "RefinedLipid", Name = "生物柴油", EnglishName = "Biodiesel", State = ElementState.Liquid,
            Category = "工业液体",
            Tags = ["液体", "有机材料", "燃料", "高温流体"],
            SpecificHeatCapacity = 1.760, ThermalConductivity = 2.0, RadiationAbsorption = 0.80,
            LowTemp = -40.15, LowTempTransition = "固态油脂",
            HighTemp = 480.00, HighTempTransition = "酸气",
            DefaultMass = 800, ColorHex = "#D4A838"
        },
        new()
        {
            Id = "NaturalResin", Name = "液态粘蛋白 / 粘液树脂", EnglishName = "Sap / Mucin", State = ElementState.Liquid,
            Category = "有机液体",
            Tags = ["液体", "有机材料", "粘稠物质"],
            SpecificHeatCapacity = 1.300, ThermalConductivity = 0.17, RadiationAbsorption = 0.80,
            LowTemp = 15.00, LowTempTransition = "固态树脂",
            HighTemp = 125.00, HighTempTransition = "蒸汽",
            DefaultMass = 500, ColorHex = "#C97E36"
        },
        new()
        {
            Id = "Ethanol", Name = "乙醇", EnglishName = "Ethanol", State = ElementState.Liquid,
            Category = "工业液体",
            Tags = ["液体", "冷却剂", "低温流体"],
            SpecificHeatCapacity = 2.460, ThermalConductivity = 0.171, RadiationAbsorption = 0.80,
            LowTemp = -114.05, LowTempTransition = "固态乙醇",
            HighTemp = 78.35, HighTempTransition = "气态乙醇",
            DefaultMass = 789, ColorHex = "#50C8B8"
        },
        new()
        {
            Id = "CrudeOil", Name = "原油", EnglishName = "Crude Oil", State = ElementState.Liquid,
            Category = "工业液体",
            Tags = ["液体", "冷却剂", "高温流体"],
            SpecificHeatCapacity = 1.690, ThermalConductivity = 2.0, RadiationAbsorption = 0.80,
            LowTemp = -40.15, LowTempTransition = "固态原油",
            HighTemp = 399.85, HighTempTransition = "石油",
            DefaultMass = 870, ColorHex = "#3A363B"
        },
        new()
        {
            Id = "Petroleum", Name = "石油", EnglishName = "Petroleum", State = ElementState.Liquid,
            Category = "工业液体",
            Tags = ["液体", "冷却剂", "高温流体"],
            SpecificHeatCapacity = 1.760, ThermalConductivity = 2.0, RadiationAbsorption = 0.80,
            LowTemp = -57.15, LowTempTransition = "固态石油",
            HighTemp = 538.85, HighTempTransition = "酸气",
            DefaultMass = 740, ColorHex = "#C9963B"
        },
        new()
        {
            Id = "Naphtha", Name = "石脑油", EnglishName = "Naphtha", State = ElementState.Liquid,
            Category = "工业液体",
            Tags = ["液体", "高温流体", "粘稠物质", "隔热材料"],
            SpecificHeatCapacity = 2.191, ThermalConductivity = 0.20, RadiationAbsorption = 0.80,
            LowTemp = -50.15, LowTempTransition = "塑料",
            HighTemp = 538.85, HighTempTransition = "酸气",
            DefaultMass = 740, ColorHex = "#8A4F9E"
        },
        new()
        {
            Id = "ViscoGel", Name = "粘性凝胶", EnglishName = "Visco-Gel", State = ElementState.Liquid,
            Category = "太空液体",
            Tags = ["液体", "太空材料", "隔热材料", "粘稠物质"],
            SpecificHeatCapacity = 1.550, ThermalConductivity = 0.45, RadiationAbsorption = 0.80,
            LowTemp = -30.65, LowTempTransition = "固态粘性凝胶",
            HighTemp = 479.85, HighTempTransition = "石脑油",
            DefaultMass = 100, ColorHex = "#9E82FF"
        },
        new()
        {
            Id = "Mercury", Name = "汞 (水银)", EnglishName = "Mercury", State = ElementState.Liquid,
            Category = "液态金属",
            Tags = ["液体", "金属", "高导热", "寒霜行星包", "辐射屏蔽"],
            SpecificHeatCapacity = 0.140, ThermalConductivity = 8.3, RadiationAbsorption = 0.85,
            LowTemp = -38.85, LowTempTransition = "固态汞",
            HighTemp = 356.75, HighTempTransition = "气态汞",
            DefaultMass = 1000, ColorHex = "#C4D1DE"
        },
        new()
        {
            Id = "LiquidSulfur", Name = "液态硫", EnglishName = "Liquid Sulfur", State = ElementState.Liquid,
            Category = "工业液体",
            Tags = ["液体", "高温流体", "眼冒金星"],
            SpecificHeatCapacity = 0.700, ThermalConductivity = 0.20, RadiationAbsorption = 0.80,
            LowTemp = 115.20, LowTempTransition = "硫",
            HighTemp = 336.85, HighTempTransition = "气态硫",
            DefaultMass = 1000, ColorHex = "#D9BD36"
        },
        new()
        {
            Id = "LiquidPhosphorus", Name = "液态磷", EnglishName = "Liquid Phosphorus", State = ElementState.Liquid,
            Category = "工业液体",
            Tags = ["液体", "高温流体"],
            SpecificHeatCapacity = 0.770, ThermalConductivity = 0.236, RadiationAbsorption = 0.80,
            LowTemp = 44.15, LowTempTransition = "精炼磷",
            HighTemp = 280.45, HighTempTransition = "气态磷",
            DefaultMass = 1000, ColorHex = "#B068D6"
        },
        new()
        {
            Id = "MoltenSalt", Name = "液态盐", EnglishName = "Molten Salt", State = ElementState.Liquid,
            Category = "高温液体",
            Tags = ["液体", "高温流体"],
            SpecificHeatCapacity = 0.700, ThermalConductivity = 0.444, RadiationAbsorption = 0.80,
            LowTemp = 799.85, LowTempTransition = "盐",
            HighTemp = 1464.85, HighTempTransition = "气态盐",
            DefaultMass = 1000, ColorHex = "#F5E4D0"
        },
        new()
        {
            Id = "MoltenGlass", Name = "熔融玻璃", EnglishName = "Molten Glass", State = ElementState.Liquid,
            Category = "高温液体",
            Tags = ["液体", "高温流体"],
            SpecificHeatCapacity = 0.200, ThermalConductivity = 1.11, RadiationAbsorption = 0.80,
            LowTemp = 1126.85, LowTempTransition = "玻璃",
            HighTemp = 2356.85, HighTempTransition = "气态岩石",
            DefaultMass = 1000, ColorHex = "#FF8F40"
        },
        new()
        {
            Id = "Magma", Name = "岩浆", EnglishName = "Magma", State = ElementState.Liquid,
            Category = "高温液体",
            Tags = ["液体", "高温流体"],
            SpecificHeatCapacity = 1.000, ThermalConductivity = 1.0, RadiationAbsorption = 0.80,
            LowTemp = 1409.85, LowTempTransition = "火成岩",
            HighTemp = 2356.85, HighTempTransition = "气态岩石",
            DefaultMass = 1840, ColorHex = "#FF5722"
        },
        new()
        {
            Id = "MoltenLead", Name = "液态铅", EnglishName = "Liquid Lead", State = ElementState.Liquid,
            Category = "液态金属",
            Tags = ["液体", "金属", "高导热", "高温流体"],
            SpecificHeatCapacity = 0.128, ThermalConductivity = 35.2, RadiationAbsorption = 0.85,
            LowTemp = 327.50, LowTempTransition = "铅",
            HighTemp = 1748.85, HighTempTransition = "气态铅",
            DefaultMass = 1000, ColorHex = "#7A8191"
        },
        new()
        {
            Id = "MoltenUranium", Name = "液态铀", EnglishName = "Liquid Uranium", State = ElementState.Liquid,
            Category = "液态金属",
            Tags = ["液体", "金属", "高导热", "高温流体", "眼冒金星"],
            SpecificHeatCapacity = 1.000, ThermalConductivity = 20.0, RadiationAbsorption = 0.85,
            LowTemp = 132.85, LowTempTransition = "贫铀",
            HighTemp = 4131.85, HighTempTransition = "气态铀",
            DefaultMass = 1000, ColorHex = "#4BB56E"
        },
        new()
        {
            Id = "MoltenAluminum", Name = "液态铝", EnglishName = "Liquid Aluminum", State = ElementState.Liquid,
            Category = "液态金属",
            Tags = ["液体", "金属", "超高导热", "高导热", "高温流体"],
            SpecificHeatCapacity = 0.910, ThermalConductivity = 205.0, RadiationAbsorption = 0.75,
            LowTemp = 660.30, LowTempTransition = "铝",
            HighTemp = 2470.00, HighTempTransition = "气态铝",
            DefaultMass = 1000, ColorHex = "#A3D2FF"
        },
        new()
        {
            Id = "MoltenCopper", Name = "液态铜", EnglishName = "Liquid Copper", State = ElementState.Liquid,
            Category = "液态金属",
            Tags = ["液体", "金属", "高导热", "高温流体"],
            SpecificHeatCapacity = 0.386, ThermalConductivity = 60.0, RadiationAbsorption = 0.80,
            LowTemp = 1083.85, LowTempTransition = "铜",
            HighTemp = 2561.85, HighTempTransition = "气态铜",
            DefaultMass = 1000, ColorHex = "#F08C4B"
        },
        new()
        {
            Id = "MoltenGold", Name = "液态金", EnglishName = "Liquid Gold", State = ElementState.Liquid,
            Category = "液态金属",
            Tags = ["液体", "金属", "高导热", "高温流体"],
            SpecificHeatCapacity = 0.129, ThermalConductivity = 60.0, RadiationAbsorption = 0.82,
            LowTemp = 1063.85, LowTempTransition = "金",
            HighTemp = 2855.85, HighTempTransition = "气态金",
            DefaultMass = 1000, ColorHex = "#FFD859"
        },
        new()
        {
            Id = "MoltenIron", Name = "液态铁", EnglishName = "Liquid Iron", State = ElementState.Liquid,
            Category = "液态金属",
            Tags = ["液体", "金属", "高导热", "高温流体"],
            SpecificHeatCapacity = 0.449, ThermalConductivity = 55.0, RadiationAbsorption = 0.80,
            LowTemp = 1534.85, LowTempTransition = "铁",
            HighTemp = 2750.00, HighTempTransition = "气态铁",
            DefaultMass = 1000, ColorHex = "#D96B4A"
        },
        new()
        {
            Id = "MoltenSteel", Name = "液态钢", EnglishName = "Liquid Steel", State = ElementState.Liquid,
            Category = "液态金属",
            Tags = ["液体", "金属", "高导热", "高温流体"],
            SpecificHeatCapacity = 0.386, ThermalConductivity = 54.0, RadiationAbsorption = 0.85,
            LowTemp = 2426.85, LowTempTransition = "钢",
            HighTemp = 3826.85, HighTempTransition = "气态钢",
            DefaultMass = 1000, ColorHex = "#E67E45"
        },
        new()
        {
            Id = "MoltenCobalt", Name = "液态钴", EnglishName = "Liquid Cobalt", State = ElementState.Liquid,
            Category = "液态金属",
            Tags = ["液体", "金属", "高导热", "高温流体", "眼冒金星"],
            SpecificHeatCapacity = 0.420, ThermalConductivity = 100.0, RadiationAbsorption = 0.80,
            LowTemp = 1494.85, LowTempTransition = "钴",
            HighTemp = 2926.85, HighTempTransition = "气态钴",
            DefaultMass = 1000, ColorHex = "#5A8BFF"
        },
        new()
        {
            Id = "MoltenTungsten", Name = "液态钨", EnglishName = "Liquid Tungsten", State = ElementState.Liquid,
            Category = "液态金属",
            Tags = ["液体", "金属", "高导热", "高温流体"],
            SpecificHeatCapacity = 0.134, ThermalConductivity = 60.0, RadiationAbsorption = 0.85,
            LowTemp = 3421.85, LowTempTransition = "钨",
            HighTemp = 5929.85, HighTempTransition = "气态钨",
            DefaultMass = 1000, ColorHex = "#8A9BAE"
        },
        new()
        {
            Id = "MoltenNiobium", Name = "液态铌", EnglishName = "Liquid Niobium", State = ElementState.Liquid,
            Category = "液态金属",
            Tags = ["液体", "金属", "高导热", "高温流体", "太空材料"],
            SpecificHeatCapacity = 0.265, ThermalConductivity = 54.0, RadiationAbsorption = 0.85,
            LowTemp = 2476.85, LowTempTransition = "铌",
            HighTemp = 4743.85, HighTempTransition = "气态铌",
            DefaultMass = 1000, ColorHex = "#7FAAB8"
        },
        new()
        {
            Id = "LiquidChlorine", Name = "液态氯", EnglishName = "Liquid Chlorine", State = ElementState.Liquid,
            Category = "低温液体",
            Tags = ["液体", "低温流体"],
            SpecificHeatCapacity = 0.480, ThermalConductivity = 0.081, RadiationAbsorption = 0.80,
            LowTemp = -100.98, LowTempTransition = "固态氯",
            HighTemp = -34.60, HighTempTransition = "氯气",
            DefaultMass = 1000, ColorHex = "#C2E65C"
        },
        new()
        {
            Id = "LiquidCarbonDioxide", Name = "液态二氧化碳", EnglishName = "Liquid Carbon Dioxide", State = ElementState.Liquid,
            Category = "低温液体",
            Tags = ["液体", "低温流体"],
            SpecificHeatCapacity = 0.846, ThermalConductivity = 1.46, RadiationAbsorption = 0.80,
            LowTemp = -56.55, LowTempTransition = "固态二氧化碳 (干冰)",
            HighTemp = -48.15, HighTempTransition = "二氧化碳",
            DefaultMass = 1000, ColorHex = "#7A8291"
        },
        new()
        {
            Id = "LiquidMethane", Name = "液态甲烷", EnglishName = "Liquid Methane", State = ElementState.Liquid,
            Category = "低温液体",
            Tags = ["液体", "低温流体"],
            SpecificHeatCapacity = 2.191, ThermalConductivity = 0.35, RadiationAbsorption = 0.80,
            LowTemp = -182.60, LowTempTransition = "固态甲烷",
            HighTemp = -161.50, HighTempTransition = "天然气",
            DefaultMass = 1000, ColorHex = "#E69553"
        },
        new()
        {
            Id = "LiquidOxygen", Name = "液态氧", EnglishName = "Liquid Oxygen", State = ElementState.Liquid,
            Category = "低温液体",
            Tags = ["液体", "太空材料", "低温流体"],
            SpecificHeatCapacity = 1.010, ThermalConductivity = 0.152, RadiationAbsorption = 0.80,
            LowTemp = -218.79, LowTempTransition = "固态氧",
            HighTemp = -182.96, HighTempTransition = "氧气",
            DefaultMass = 1000, ColorHex = "#4FC3F7"
        },
        new()
        {
            Id = "LiquidHydrogen", Name = "液态氢", EnglishName = "Liquid Hydrogen", State = ElementState.Liquid,
            Category = "低温液体",
            Tags = ["液体", "太空材料", "低温流体"],
            SpecificHeatCapacity = 2.400, ThermalConductivity = 0.168, RadiationAbsorption = 0.80,
            LowTemp = -259.15, LowTempTransition = "固态氢",
            HighTemp = -252.15, HighTempTransition = "氢气",
            DefaultMass = 100, ColorHex = "#D966FF"
        },

        // ==================== 常见与工业气体 (Gases) ====================
        new()
        {
            Id = "Steam", Name = "蒸汽", EnglishName = "Steam", State = ElementState.Gas,
            Category = "常见气体",
            Tags = ["气体", "高比热", "导热气体"],
            SpecificHeatCapacity = 4.179, ThermalConductivity = 0.184, RadiationAbsorption = 0.08,
            LowTemp = 99.35, LowTempTransition = "水",
            DefaultMass = 1, ColorHex = "#DCE8F2"
        },
        new()
        {
            Id = "Hydrogen", Name = "氢气", EnglishName = "Hydrogen Gas", State = ElementState.Gas,
            Category = "常见气体",
            Tags = ["气体", "高比热", "导热气体"],
            SpecificHeatCapacity = 2.400, ThermalConductivity = 0.168, RadiationAbsorption = 0.06,
            LowTemp = -252.15, LowTempTransition = "液态氢",
            DefaultMass = 1, ColorHex = "#E080FF"
        },
        new()
        {
            Id = "Oxygen", Name = "氧气", EnglishName = "Oxygen", State = ElementState.Gas,
            Category = "常见气体",
            Tags = ["气体", "可呼吸气体"],
            SpecificHeatCapacity = 1.005, ThermalConductivity = 0.024, RadiationAbsorption = 0.06,
            LowTemp = -182.96, LowTempTransition = "液态氧",
            DefaultMass = 1, ColorHex = "#78C8FF"
        },
        new()
        {
            Id = "ContaminatedOxygen", Name = "污染氧", EnglishName = "Polluted Oxygen", State = ElementState.Gas,
            Category = "常见气体",
            Tags = ["气体", "可呼吸气体"],
            SpecificHeatCapacity = 1.010, ThermalConductivity = 0.024, RadiationAbsorption = 0.06,
            LowTemp = -182.96, LowTempTransition = "液态氧",
            DefaultMass = 1, ColorHex = "#A3C26B"
        },
        new()
        {
            Id = "Methane", Name = "天然气", EnglishName = "Natural Gas", State = ElementState.Gas,
            Category = "工业气体",
            Tags = ["气体", "燃料"],
            SpecificHeatCapacity = 2.191, ThermalConductivity = 0.035, RadiationAbsorption = 0.06,
            LowTemp = -161.50, LowTempTransition = "液态甲烷",
            DefaultMass = 1, ColorHex = "#D98A4E"
        },
        new()
        {
            Id = "SourGas", Name = "酸气", EnglishName = "Sour Gas", State = ElementState.Gas,
            Category = "工业气体",
            Tags = ["气体"],
            SpecificHeatCapacity = 1.898, ThermalConductivity = 0.020, RadiationAbsorption = 0.07,
            LowTemp = -161.50, LowTempTransition = "液态甲烷",
            DefaultMass = 1, ColorHex = "#C29E38"
        },
        new()
        {
            Id = "CarbonDioxide", Name = "二氧化碳", EnglishName = "Carbon Dioxide", State = ElementState.Gas,
            Category = "常见气体",
            Tags = ["气体", "隔热材料"],
            SpecificHeatCapacity = 0.846, ThermalConductivity = 0.0146, RadiationAbsorption = 0.08,
            LowTemp = -48.15, LowTempTransition = "液态二氧化碳",
            DefaultMass = 1, ColorHex = "#6E737D"
        },
        new()
        {
            Id = "ChlorineGas", Name = "氯气", EnglishName = "Chlorine Gas", State = ElementState.Gas,
            Category = "工业气体",
            Tags = ["气体", "隔热材料"],
            SpecificHeatCapacity = 0.480, ThermalConductivity = 0.0081, RadiationAbsorption = 0.08,
            LowTemp = -34.60, LowTempTransition = "液态氯",
            DefaultMass = 1, ColorHex = "#B8D957"
        },
        new()
        {
            Id = "EthanolGas", Name = "气态乙醇", EnglishName = "Ethanol Gas", State = ElementState.Gas,
            Category = "工业气体",
            Tags = ["气体"],
            SpecificHeatCapacity = 2.460, ThermalConductivity = 0.0171, RadiationAbsorption = 0.06,
            LowTemp = 78.35, LowTempTransition = "乙醇",
            DefaultMass = 1, ColorHex = "#6BE0D0"
        },
        new()
        {
            Id = "MercuryGas", Name = "气态汞", EnglishName = "Mercury Gas", State = ElementState.Gas,
            Category = "工业气体",
            Tags = ["气体", "寒霜行星包"],
            SpecificHeatCapacity = 0.140, ThermalConductivity = 0.83, RadiationAbsorption = 0.15,
            LowTemp = 356.75, LowTempTransition = "汞 (水银)",
            DefaultMass = 1, ColorHex = "#D2DCE6"
        },
        new()
        {
            Id = "SulfurGas", Name = "气态硫", EnglishName = "Sulfur Gas", State = ElementState.Gas,
            Category = "工业气体",
            Tags = ["气体", "眼冒金星"],
            SpecificHeatCapacity = 0.700, ThermalConductivity = 0.20, RadiationAbsorption = 0.08,
            LowTemp = 336.85, LowTempTransition = "液态硫",
            DefaultMass = 1, ColorHex = "#F0DF60"
        },
        new()
        {
            Id = "PhosphorusGas", Name = "气态磷", EnglishName = "Phosphorus Gas", State = ElementState.Gas,
            Category = "工业气体",
            Tags = ["气体"],
            SpecificHeatCapacity = 0.770, ThermalConductivity = 0.236, RadiationAbsorption = 0.08,
            LowTemp = 280.45, LowTempTransition = "液态磷",
            DefaultMass = 1, ColorHex = "#CA8CE8"
        },
        new()
        {
            Id = "Fallout", Name = "核尘埃", EnglishName = "Nuclear Fallout", State = ElementState.Gas,
            Category = "特殊气体",
            Tags = ["气体", "放射性", "眼冒金星"],
            SpecificHeatCapacity = 0.265, ThermalConductivity = 0.014, RadiationAbsorption = 0.25,
            LowTemp = 66.85, LowTempTransition = "核废料",
            DefaultMass = 1, ColorHex = "#78E84B"
        },
        new()
        {
            Id = "SuperCoolantGas", Name = "气态超级冷却剂", EnglishName = "Super Coolant Gas", State = ElementState.Gas,
            Category = "太空气体",
            Tags = ["气体", "太空材料", "高比热", "导热气体"],
            SpecificHeatCapacity = 8.440, ThermalConductivity = 0.946, RadiationAbsorption = 0.10,
            LowTemp = 436.85, LowTempTransition = "超级冷却剂",
            DefaultMass = 1, ColorHex = "#F28EC8"
        },
        new()
        {
            Id = "RockGas", Name = "气态岩石", EnglishName = "Rock Gas", State = ElementState.Gas,
            Category = "高温气体",
            Tags = ["气体"],
            SpecificHeatCapacity = 1.000, ThermalConductivity = 1.0, RadiationAbsorption = 0.10,
            LowTemp = 2356.85, LowTempTransition = "岩浆",
            DefaultMass = 1, ColorHex = "#FF7A45"
        }
    ];

    public static IReadOnlyDictionary<string, OniElement> DefaultById { get; } =
        DefaultElements.ToDictionary(e => e.Id, StringComparer.OrdinalIgnoreCase);
}
