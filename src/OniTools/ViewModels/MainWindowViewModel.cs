using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using OniTools.Services;

namespace OniTools.ViewModels;

public sealed record NavigationItem(
    string Key,
    string Title,
    string Subtitle,
    string IconGlyph,
    ViewModelBase Page);

public sealed partial class MainWindowViewModel : ViewModelBase
{
    public ElementCatalogService Catalog { get; }
    public ElementsViewModel ElementsPage { get; }
    public ThermalCalculatorViewModel ThermalPage { get; }

    public ObservableCollection<NavigationItem> NavigationItems { get; }

    [ObservableProperty]
    public partial NavigationItem? SelectedNavigationItem { get; set; }

    public ViewModelBase? CurrentPage => SelectedNavigationItem?.Page;

    public bool IsElementsPageVisible => SelectedNavigationItem?.Key == "elements";
    public bool IsThermalPageVisible => SelectedNavigationItem?.Key == "thermal";

    public MainWindowViewModel(ElementCatalogService? catalog = null)
    {
        Catalog = catalog ?? ElementCatalogService.Instance;
        ThermalPage = new ThermalCalculatorViewModel(Catalog);
        ElementsPage = new ElementsViewModel(Catalog, element =>
        {
            ThermalPage.AppendBlockFromElement(element);
            if (NavigationItems is { Count: > 1 })
            {
                SelectedNavigationItem = NavigationItems[1];
            }
        });

        NavigationItems =
        [
            new NavigationItem(
                Key: "elements",
                Title: "物质数据库",
                Subtitle: "可配置 · 导入游戏数据 · 排序筛选",
                IconGlyph: "⚛",
                Page: ElementsPage),
            new NavigationItem(
                Key: "thermal",
                Title: "热量与热阻计算",
                Subtitle: "串并联热阻 · 传导面 · 传热率",
                IconGlyph: "🔥",
                Page: ThermalPage)
        ];

        SelectedNavigationItem = NavigationItems[0];
    }

    partial void OnSelectedNavigationItemChanged(NavigationItem? value)
    {
        OnPropertyChanged(nameof(CurrentPage));
        OnPropertyChanged(nameof(IsElementsPageVisible));
        OnPropertyChanged(nameof(IsThermalPageVisible));
    }
}
