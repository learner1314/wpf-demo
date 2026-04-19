using Demo8_LearnPrism.Dialogs;
using Demo8_LearnPrism.Modules;
using Demo8_LearnPrism.Services;
using Demo8_LearnPrism.ViewModels;
using Demo8_LearnPrism.Views;
using System.Windows;

namespace Demo8_LearnPrism;

public partial class App : PrismApplication
{
    protected override Window CreateShell()
    {
        return Container.Resolve<MainWindow>();
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        // 视图类型在根命名空间或 Views 下，ViewModel 在 ViewModels 下；默认约定找不到时需显式映射。
        ViewModelLocationProvider.Register<MainWindow, MainWindowViewModel>();
        ViewModelLocationProvider.Register<UserCenterView, UserCenterViewModel>();
        ViewModelLocationProvider.Register<SystemSettingsView, SystemSettingsViewModel>();
        ViewModelLocationProvider.Register<OperationDashboardView, OperationDashboardViewModel>();

        containerRegistry.RegisterSingleton<IThemeStateService, ThemeStateService>();
        containerRegistry.RegisterSingleton<MainWindowViewModel>();
        containerRegistry.RegisterDialog<AboutDialog, AboutDialogViewModel>();
    }

    protected override void ConfigureModuleCatalog(IModuleCatalog moduleCatalog)
    {
        moduleCatalog.AddModule<WorkbenchModule>();
    }
}
