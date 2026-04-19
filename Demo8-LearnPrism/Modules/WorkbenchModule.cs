using Demo8_LearnPrism.ViewModels;
using Demo8_LearnPrism.Views;
using Prism.Ioc;
using Prism.Modularity;

namespace Demo8_LearnPrism.Modules;

/// <summary>
/// 工作台功能模块：集中注册区域导航页（体现 Prism 模块化与 RegisterForNavigation）。
/// </summary>
public sealed class WorkbenchModule : IModule
{
    public void RegisterTypes(IContainerRegistry containerRegistry)
    {
        containerRegistry.RegisterForNavigation<UserCenterView, UserCenterViewModel>();
        containerRegistry.RegisterForNavigation<SystemSettingsView, SystemSettingsViewModel>();
        containerRegistry.RegisterForNavigation<OperationDashboardView, OperationDashboardViewModel>();
    }

    public void OnInitialized(IContainerProvider containerProvider)
    {
    }
}
