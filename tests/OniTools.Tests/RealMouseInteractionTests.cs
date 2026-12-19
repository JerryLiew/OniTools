using Avalonia;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Input;
using Avalonia.Logging;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OniTools.Services;
using OniTools.ViewModels;
using OniTools.Views;
using Xunit;

namespace OniTools.Tests;

public class RealMouseInteractionTests
{
    private sealed class CapturingLogSink : ILogSink
    {
        public List<string> Errors { get; } = [];

        public bool IsEnabled(LogEventLevel level, string area) =>
            level >= LogEventLevel.Warning;

        public void Log(LogEventLevel level, string area, object? source, string messageTemplate)
        {
            Errors.Add($"[{level}][{area}] {messageTemplate}");
        }

        public void Log(LogEventLevel level, string area, object? source, string messageTemplate, params object?[] propertyValues)
        {
            Errors.Add($"[{level}][{area}] {messageTemplate} :: {string.Join(", ", propertyValues.Select(v => v?.ToString() ?? "null"))}");
        }
    }

    [AvaloniaFact]
    public void Clicking_SendToThermalButton_SwitchingPages_And_Editing_HasZeroErrorsOrWarnings()
    {
        var sink = new CapturingLogSink();
        var prevSink = Logger.Sink;
        Logger.Sink = sink;

        var firstChance = new List<string>();
        EventHandler<System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs> handler = (_, e) =>
        {
            if (e.Exception is not OperationCanceledException)
            {
                firstChance.Add($"{e.Exception.GetType().Name}: {e.Exception.Message}\n{e.Exception.StackTrace}");
            }
        };
        AppDomain.CurrentDomain.FirstChanceException += handler;

        try
        {
            var tempFile = Path.Combine(Path.GetTempPath(), $"onitools_mouse_{Guid.NewGuid():N}.json");
            var catalog = new ElementCatalogService(tempFile);
            var vm = new MainWindowViewModel(catalog);
            var window = new MainWindow { DataContext = vm };

            window.Show();
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            Assert.NotNull(window.CaptureRenderedFrame());

            // 1. 选中“花蜜”并用真实鼠标点击“加入热量与热阻计算器 →”
            vm.ElementsPage.SelectedElement = vm.ElementsPage.FilteredElements.First(e => e.Name == "花蜜");
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();

            ClickButtonByText(window, "加入热量与热阻计算器 →");
            Assert.Same(vm.ThermalPage, vm.CurrentPage);
            Assert.Equal(9, vm.ThermalPage.TotalTileCount);
            Assert.NotNull(window.CaptureRenderedFrame());

            // 2. 在热阻计算器页面真实点击“+ 材质块”、“+ 并联组”、“预设: 串并联混合桥”
            ClickButtonByText(window, "+ 材质块");
            ClickButtonByText(window, "+ 并联组");
            ClickButtonByText(window, "预设: 串并联混合桥");
            Assert.NotNull(window.CaptureRenderedFrame());

            // 3. 切回物质数据库，再点一次加入热量计算器，往返多次切换确保零异常零绑定警告
            vm.SelectedNavigationItem = vm.NavigationItems[0];
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            Assert.NotNull(window.CaptureRenderedFrame());

            vm.ElementsPage.SelectedElement = vm.ElementsPage.FilteredElements.First(e => e.Name.Contains("粘蛋白"));
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();

            ClickButtonByText(window, "加入热量与热阻计算器 →");
            Assert.Same(vm.ThermalPage, vm.CurrentPage);
            Assert.NotNull(window.CaptureRenderedFrame());

            // 4. 切回物质库，打开编辑表单并取消
            vm.SelectedNavigationItem = vm.NavigationItems[0];
            Dispatcher.UIThread.RunJobs();
            window.UpdateLayout();
            ClickButtonByText(window, "编辑物质数据");
            Assert.True(vm.ElementsPage.IsEditingElement);
            Assert.NotNull(window.CaptureRenderedFrame());
            ClickButtonByText(window, "取消");
            Assert.False(vm.ElementsPage.IsEditingElement);

            window.Close();
            Dispatcher.UIThread.RunJobs();

            Assert.True(sink.Errors.Count == 0, "Avalonia Log Warnings/Errors:\n" + string.Join("\n", sink.Errors));
            Assert.True(firstChance.Count == 0, "First-Chance Exceptions:\n" + string.Join("\n---\n", firstChance.Take(5)));
        }
        finally
        {
            AppDomain.CurrentDomain.FirstChanceException -= handler;
            Logger.Sink = prevSink;
        }
    }

    private static void ClickButtonByText(Window window, string text)
    {
        var btn = window.GetVisualDescendants()
            .OfType<Button>()
            .First(b => b.IsEffectivelyVisible && b.Content is string s && s == text);

        var center = btn.TranslatePoint(new Point(btn.Bounds.Width / 2, btn.Bounds.Height / 2), window);
        Assert.NotNull(center);

        window.MouseMove(center.Value);
        Dispatcher.UIThread.RunJobs();
        window.MouseDown(center.Value, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        window.MouseUp(center.Value, MouseButton.Left);
        Dispatcher.UIThread.RunJobs();
        window.UpdateLayout();
        Dispatcher.UIThread.RunJobs();
    }
}
