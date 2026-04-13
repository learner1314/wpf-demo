using CommunityToolkit.Mvvm.ComponentModel;
using Demo7_LearnEnterpriseWorkbench.Models;
using Demo7_LearnEnterpriseWorkbench.Services;
using System.Collections.ObjectModel;
using System.Linq;

namespace Demo7_LearnEnterpriseWorkbench.Models.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;

    public MainViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
        _navigationService.CurrentViewModelChanged += (_, _) => CurrentChildView = _navigationService.CurrentViewModel;

        Menus = new ObservableCollection<NavMenuItem>
        {
            new() { Title = "用户中心", PageKey = "user-center" },
            new() { Title = "系统设置", PageKey = "system-settings" },
            new() { Title = "运营看板", PageKey = "operation-dashboard" }
        };

        SelectedMenu = Menus.FirstOrDefault();
    }

    public ObservableCollection<NavMenuItem> Menus { get; }

    [ObservableProperty]
    private ObservableObject? _currentChildView;

    [ObservableProperty]
    private NavMenuItem? _selectedMenu;

    partial void OnSelectedMenuChanged(NavMenuItem? value)
    {
        if (value is null || !_navigationService.CanNavigate(value.PageKey))
            return;

        _navigationService.Navigate(value.PageKey);
    }
}
