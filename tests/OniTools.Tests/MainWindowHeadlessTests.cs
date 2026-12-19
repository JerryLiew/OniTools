using Avalonia.Controls;
using Avalonia.Headless.XUnit;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OniTools.Models;
using OniTools.Services;
using OniTools.ViewModels;
using OniTools.Views;
using Xunit;

namespace OniTools.Tests;

public class MainWindowHeadlessTests
{
    private static ElementCatalogService CreateIsolatedCatalog()
    {
        var tempFile = Path.Combine(Path.GetTempPath(), $"onitools_test_{Guid.NewGuid():N}.json");
        return new ElementCatalogService(tempFile);
    }

    [AvaloniaFact]
    public void MainWindow_Opens_And_Renders_Both_Pages_Without_Error()
    {
        var catalog = CreateIsolatedCatalog();
        var vm = new MainWindowViewModel(catalog);
        var window = new MainWindow { DataContext = vm };

        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();

        // 1. 初始页面应为物质数据库，且包含 100+ 物质（含粘蛋白/花蜜/液态树脂/汞等液体）
        Assert.Same(vm.ElementsPage, vm.CurrentPage);
        Assert.True(vm.IsElementsPageVisible);
        Assert.False(vm.IsThermalPageVisible);

        var elementsView = window.GetVisualDescendants().OfType<ElementsView>().FirstOrDefault();
        Assert.NotNull(elementsView);
        Assert.True(vm.ElementsPage.FilteredElements.Count >= 100);
        Assert.Contains(vm.ElementsPage.FilteredElements, e => e.Name.Contains("粘蛋白") && e.State == ElementState.Liquid);
        Assert.Contains(vm.ElementsPage.FilteredElements, e => e.Name == "花蜜" && e.State == ElementState.Liquid);
        Assert.Contains(vm.ElementsPage.FilteredElements, e => e.Name == "液态树脂" && e.State == ElementState.Liquid);
        Assert.Contains(vm.ElementsPage.FilteredElements, e => e.Name.Contains("汞") && e.State == ElementState.Liquid);

        // 2. 切换到热量与热阻计算器页面并完整渲染
        vm.SelectedNavigationItem = vm.NavigationItems[1];
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();

        Assert.Same(vm.ThermalPage, vm.CurrentPage);
        Assert.True(vm.IsThermalPageVisible);
        var thermalView = window.GetVisualDescendants().OfType<ThermalCalculatorView>().FirstOrDefault();
        Assert.NotNull(thermalView);
        Assert.Equal(8, vm.ThermalPage.TotalTileCount);

        window.Close();
    }

    [AvaloniaFact]
    public void ElementsPage_DynamicTags_NumericRules_Editing_And_YamlImport_Work()
    {
        var catalog = CreateIsolatedCatalog();
        var vm = new MainWindowViewModel(catalog);
        var window = new MainWindow { DataContext = vm };
        window.Show();
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();

        var page = vm.ElementsPage;
        var initialCount = page.FilteredElements.Count;

        // 1. 标签筛选 + 数值条件 + 排序
        var refinedTag = page.AvailableTags.First(t => t.Name == "精炼金属");
        refinedTag.IsSelected = true;
        window.UpdateLayout();
        Assert.True(page.FilteredElements.Count > 0 && page.FilteredElements.Count < initialCount);
        Assert.All(page.FilteredElements, e => Assert.Contains("精炼金属", e.Tags));

        page.ClearAllFiltersCommand.Execute(null);
        page.AddNumericRuleCommand.Execute(null);
        var rule = Assert.Single(page.NumericRules);
        rule.Field = NumericField.ThermalConductivity;
        rule.Operator = NumericOperator.GreaterOrEqual;
        rule.Threshold = 60.0;
        window.UpdateLayout();
        Assert.All(page.FilteredElements, e => Assert.True(e.ThermalConductivity >= 60.0));

        page.ToggleSortDirectionCommand.Execute(null);
        Assert.True(page.FilteredElements.First().ThermalConductivity <= page.FilteredElements.Last().ThermalConductivity);

        // 2. 界面新增自定义物质并持久化到 JSON，同时热量计算器即时可见
        page.ClearAllFiltersCommand.Execute(null);
        page.BeginAddElementCommand.Execute(null);
        page.EditId = "TestMucinLiquid";
        page.EditName = "测试粘蛋白液";
        page.EditEnglishName = "Test Mucin";
        page.EditSpecificHeatCapacity = 3.2;
        page.EditThermalConductivity = 0.85;
        page.EditTagsText = "液体, 有机材料, 测试标签";
        page.SaveEditedElementCommand.Execute(null);
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();

        Assert.Contains(catalog.Elements, e => e.Id == "TestMucinLiquid");
        Assert.Contains(vm.ThermalPage.AllElements, e => e.Id == "TestMucinLiquid");
        Assert.True(File.Exists(catalog.ConfigFilePath));

        // 验证重新从该 JSON 加载后依然存在
        var reloaded = new ElementCatalogService(catalog.ConfigFilePath);
        Assert.Contains(reloaded.Elements, e => e.Id == "TestMucinLiquid" && e.Name == "测试粘蛋白液");

        // 3. 测试缺氧原生 StreamingAssets/elements/*.yaml 解析导入
        var sampleYaml = """
            elements:
              - elementId: CustomOniLiquid
                state: Liquid
                specificHeatCapacity: 4.5
                thermalConductivity: 1.25
                radiationAbsorptionFactor: 0.82
                lowTemp: 263.15
                highTemp: 403.15
                defaultMass: 1000
                materialCategory: Liquid
                tags:
                  - BuildableAny
            """;
        var parsed = OniYamlElementImporter.ParseYaml(sampleYaml, ElementState.Liquid);
        var imported = Assert.Single(parsed);
        Assert.Equal("CustomOniLiquid", imported.Id);
        Assert.Equal(ElementState.Liquid, imported.State);
        Assert.Equal(4.5, imported.SpecificHeatCapacity);
        Assert.Equal(-10.0, imported.LowTemp);
        Assert.Equal(130.0, imported.HighTemp);

        window.Close();
    }

    [AvaloniaFact]
    public void ThermalCalculatorPage_Series_Parallel_And_Sequence_Work_EndToEnd()
    {
        var catalog = CreateIsolatedCatalog();
        var vm = new MainWindowViewModel(catalog);
        var window = new MainWindow { DataContext = vm };
        window.Show();
        vm.SelectedNavigationItem = vm.NavigationItems[1];
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();

        var page = vm.ThermalPage;
        Assert.Equal(8, page.TotalTileCount);

        page.SequenceInput = "钢x3+铜x2+铝x1";
        page.ApplySequenceCommand.Execute(null);
        window.UpdateLayout();
        Assert.Equal(6, page.TotalTileCount);

        page.LoadSeriesParallelPresetCommand.Execute(null);
        page.SelectedModelOption = page.ModelOptions.First(o => o.Value == ThermalCalculationModel.ClassicPhysics);
        page.DeltaT = 100.0;
        window.UpdateLayout();

        var result = ThermalCalculatorService.Evaluate(page.RootGroup, 100.0, ThermalCalculationModel.ClassicPhysics);
        Assert.Equal(100.0 / result.TotalResistance, result.TotalHeatFlowDtuPerSec, precision: 6);
        Assert.Equal(100.0, page.RootGroup.Children.Sum(c => c.ComputedDeltaT), precision: 4);

        var parallelGroup = Assert.IsType<ThermalGroupNode>(page.RootGroup.Children[1]);
        Assert.Equal(result.TotalHeatFlowDtuPerSec, parallelGroup.Children.Sum(c => c.ComputedHeatFlow), precision: 4);

        window.Close();
    }
}
