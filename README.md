# OniTools — 缺氧 (Oxygen Not Included) 辅助工具箱

<p align="center">
  <strong>一款基于 Avalonia 12 + .NET 11 (C# Latest) 开发的跨平台《缺氧》游戏数据分析与热力学计算桌面工具</strong>
</p>

<p align="center">
  <img alt=".NET 11" src="https://img.shields.io/badge/.NET-11.0-512BD4?logo=dotnet&logoColor=white" />
  <img alt="Avalonia 12" src="https://img.shields.io/badge/Avalonia-12.2.2-0EA5E9" />
  <img alt="C# Latest" src="https://img.shields.io/badge/C%23-Latest-239120?logo=csharp&logoColor=white" />
  <img alt="Tests" src="https://img.shields.io/badge/Avalonia.Headless-xUnit%20v3-10B981" />
</p>

---

## 界面预览

![OniTools 物质数据库界面预览](./Snipaste_2026-12-19_21-01-25.png)

---

## 核心特性

### 1. 缺氧物质数据库（可配置 · 支持导入游戏原生 YAML）
- **多维度数据视图**：集中展示物质的比热容（SHC）、热导率（TC）、辐射吸收率、熔点/沸点、凝固/液化点、过热温度加成、装饰度加成与默认质量。
- **任意列升降序排序**：支持点击表格表头或顶部排序栏按任意属性从大到小 / 从小到大排序。
- **自由配置的动态筛选体系**：
  - **动态标签筛选**：自动从当前物质库聚合全部标签，支持选择 `0` 个、`1` 个或多个标签，并可切换 **满足全部 (AND)** / **满足任一 (OR)** / **排除所选 (NOT)**，支持用户自定义添加/移除筛选标签。
  - **动态数值条件**：支持自由增减多条数值过滤条件（如 `热导率 ≥ 50` 且 `熔点 ≥ 1000`），实时生效。
  - **关键词与物态筛选**：支持中英文名、ID、分类、标签混合搜索与固体/液体/气体快速切换。
- **本地 JSON 持久化与游戏原生数据导入**：
  - 所有物质数据保存在可手动编辑的 `data/elements.json` 中，界面内可直接 **新增 / 编辑 / 删除** 任意物质（含自定义或 MOD 物质）。
  - 内置零依赖 YAML 解析器，支持 **一键扫描本机 Steam《缺氧》目录** 或 **手动导入 `StreamingAssets/elements/*.yaml` / `.json`**，完整同步本体及全 DLC 物质数据（自动将开尔文温度换算为 °C）。
- **页面联动**：选中任意物质后可一键 **「加入热量与热阻计算器」**。

### 2. 热量与热阻计算器（串并联网络 · 传导面建模）
- **温差设定**：支持输入热端温度 $T_1$ 与冷端温度 $T_2$ 自动计算温差，或直接调节 $\Delta T$。
- **双物理计算模型**：
  - **缺氧 (ONI) 砖块热传导模型**：考虑金属砖、普通砖、隔热砖、热交换板、自然块、流体格等方块类型的导热修正系数与隔热界面制约。
  - **经典一维傅里叶热阻模型**：标准串并联等效热阻模型（串联 $R_{\text{total}} = \sum R_i$，并联 $1/R_{\text{total}} = \sum (1/R_i)$，$Q = \Delta T / R_{\text{total}}$）。
- **快捷传导面序列生成**：支持直接输入如 `钢-钢-钢-铜-铜-钢-钢-铜` 或 `钢x3+铜x2+铝x1` 一键生成可视化传导面砖块条。
- **任意层级串并联嵌套**：支持在节点树中自由添加材质块、串联子组、并联分支组，并一键切换任意组的串联 / 并联模式。
- **实时仪表盘与瓶颈分析**：
  - 实时计算总传热率 $Q$（DTU/s · kDTU/s · MDTU/s）、总热阻 $R$、等效导热率 $1/R$，并折合满载液冷机与蒸汽涡轮数量参考。
  - 提供带进度条的逐段热阻、温降 $\Delta T_i$ 与热流 $Q_i$ 分布明细，一眼定位导热瓶颈。

---

## 技术栈

| 维度 | 选型 |
| --- | --- |
| 运行时与语言 | .NET 11.0 / C# `latest` |
| UI 框架 | Avalonia 12.2.2 (`FluentTheme` + `Avalonia.Controls.DataGrid 12.1.2`) |
| MVVM | CommunityToolkit.Mvvm 8.4.2 (`[ObservableProperty]` partial properties) |
| 自动化测试 | `Avalonia.Headless.XUnit 12.2.2` + `xUnit v3` + Skia 帧渲染校验 |

---

## 项目结构

```text
OniTools/
├── OniTools.slnx                              # .NET 解决方案文件
├── src/
│   └── OniTools/
│       ├── Data/
│       │   └── OniElementRepository.cs        # 内置 108+ 种缺氧默认物质数据
│       ├── Models/
│       │   ├── OniElement.cs                  # 物质属性数据模型
│       │   ├── FilterModels.cs                # 动态标签与数值条件模型
│       │   └── ThermalModels.cs               # 串并联热阻网络节点模型
│       ├── Services/
│       │   ├── ElementCatalogService.cs       # JSON 持久化与共享物质目录服务
│       │   ├── OniYamlElementImporter.cs      # 《缺氧》原生 StreamingAssets YAML 解析器
│       │   └── ThermalCalculatorService.cs    # 串并联热阻递归计算引擎
│       ├── ViewModels/                        # MainWindow / Elements / ThermalCalculator VM
│       ├── Views/                             # Avalonia XAML 视图与文件导入交互
│       ├── Converters/                        # 颜色、状态与进度条值转换器
│       └── Styles/
│           └── OniTheme.axaml                 # 深空工业暗色主题样式
└── tests/
    └── OniTools.Tests/
        ├── TestAppBuilder.cs                  # Avalonia Headless + Skia 测试宿主
        ├── MainWindowHeadlessTests.cs         # 核心页面、筛选、编辑与 YAML 导入测试
        └── RealMouseInteractionTests.cs       # 真实鼠标点击、零绑定警告与零异常测试
```

---

## 快速开始

### 环境要求
- [.NET 11 SDK](https://dotnet.microsoft.com/)（或兼容的 .NET SDK）

### 克隆与运行
```bash
git clone https://github.com/JerryLiew/OniTools.git
cd OniTools

# 编译运行
dotnet run --project src/OniTools/OniTools.csproj
```

### 运行自动化测试
```bash
dotnet test OniTools.slnx
```

---

## 自定义物质与导入游戏数据

1. **导入游戏原生数据**：
   - 点击物质数据库右上角 **「扫描本机游戏」**，自动检测 Steam 常见路径下的 `OxygenNotIncluded_Data/StreamingAssets/elements/*.yaml`；
   - 或点击 **「导入 YAML / JSON」** 手动多选游戏目录中的 `solid.yaml`、`liquid.yaml`、`gas.yaml` 文件。
2. **手动编辑配置**：
   - 点击 **「打开配置目录」** 即可直接编辑 `data/elements.json`，重启或使用界面内编辑器保存后即可生效。

---

## 规划中的扩展模块

`OniTools` 采用模块化左侧导航架构，后续计划逐步加入：
- 间歇泉 / 火山平均产出与驯化热量评估
- 蒸汽室与液冷机热平衡配比计算
- 食物 / 氧气 / 电力消耗配比计算器

欢迎提交 Issue 或 Pull Request！
