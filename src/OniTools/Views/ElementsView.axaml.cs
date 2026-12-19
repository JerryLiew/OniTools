using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;
using OniTools.ViewModels;

namespace OniTools.Views;

public partial class ElementsView : UserControl
{
    public ElementsView()
    {
        InitializeComponent();
    }

    private async void OnImportFilesClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not ElementsViewModel vm)
        {
            return;
        }

        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel?.StorageProvider is not { } storage)
        {
            return;
        }

        var files = await storage.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "选择缺氧游戏 YAML (StreamingAssets/elements/*.yaml) 或 JSON 配置文件",
            AllowMultiple = true,
            FileTypeFilter =
            [
                new FilePickerFileType("缺氧物质数据 (YAML / JSON)")
                {
                    Patterns = ["*.yaml", "*.yml", "*.json"]
                },
                FilePickerFileTypes.All
            ]
        });

        if (files.Count == 0)
        {
            return;
        }

        var paths = files
            .Select(f => f.TryGetLocalPath())
            .Where(p => !string.IsNullOrWhiteSpace(p))
            .Cast<string>()
            .ToList();

        if (paths.Count > 0)
        {
            vm.ImportFiles(paths);
        }
    }
}
