using Demo8_LearnPrism.Models;
using Demo8_LearnPrism.Regions;
using Demo8_LearnPrism.Views;
using System.Collections.ObjectModel;
using System.Windows;

namespace Demo8_LearnPrism.ViewModels;

public sealed class MainWindowViewModel : BindableBase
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

        // 延迟：DispatcherPriority.Loaded 确保页面加载好 (这是这里使用的唯一目的)
        // 回归UI线程：Application.Current.Dispatcher 强制切换到 UI 线程
        // 异步执行：BeginInvoke 不阻塞当前线程，及不等待UI线程执行完，相对应的是 Invoke 会阻塞当前线程直到UI线程执行完。
        Application.Current.Dispatcher.BeginInvoke(
            () => SelectedMenu = Menus.FirstOrDefault(),
            System.Windows.Threading.DispatcherPriority.Loaded);
    }

    public ObservableCollection<NavMenuItem> Menus { get; }

    private NavMenuItem? _selectedMenu;

    public NavMenuItem? SelectedMenu
    {
        get => _selectedMenu;
        set => SetProperty(ref _selectedMenu, value, OnSelectedMenuChanged);
    }

    private void OnSelectedMenuChanged()
    {
        if (SelectedMenu is null)
            return;

        NavigateTo(SelectedMenu.PageKey);
    }

    private void NavigateTo(string pageKey)
    {
        _regionManager.RequestNavigate(RegionNames.MainRegion, pageKey);
    }
}
