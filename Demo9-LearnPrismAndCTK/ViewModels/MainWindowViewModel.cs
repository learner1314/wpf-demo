using CommunityToolkit.Mvvm.ComponentModel;
using Demo9_LearnPrismAndCTK.Models;
using Demo9_LearnPrismAndCTK.Regions;
using Demo9_LearnPrismAndCTK.Views;
using Prism.Navigation.Regions;
using System.Collections.ObjectModel;
using System.Windows;

namespace Demo9_LearnPrismAndCTK.ViewModels;

/// <summary>
/// 主窗体：区域导航由 Prism <see cref="IRegionManager"/> 负责；菜单与选中项用 CTK 源生成属性减少样板代码。
/// </summary>
public sealed partial class MainWindowViewModel : ObservableObject
{
    private readonly IRegionManager _regionManager;

    public MainWindowViewModel(IRegionManager regionManager)
    {
        _regionManager = regionManager;

        Menus = new ObservableCollection<NavMenuItem>
        {
            new() { Title = "用户中心", PageKey = nameof(UserCenterView) },
            new() { Title = "系统设置", PageKey = nameof(SystemSettingsView) },
            new() { Title = "运营看板", PageKey = nameof(OperationDashboardView) }
        };

        Application.Current.Dispatcher.BeginInvoke(
            () => SelectedMenu = Menus.FirstOrDefault(),
            System.Windows.Threading.DispatcherPriority.Loaded);
    }

    public ObservableCollection<NavMenuItem> Menus { get; }

    [ObservableProperty]
    private NavMenuItem? selectedMenu;

    partial void OnSelectedMenuChanged(NavMenuItem? oldValue, NavMenuItem? newValue)
    {
        if (newValue is null)
            return;

        _regionManager.RequestNavigate(RegionNames.MainRegion, newValue.PageKey);
    }
}
