using Demo9_LearnPrismAndCTK.Dialogs;
using Demo9_LearnPrismAndCTK.Modules;
using Demo9_LearnPrismAndCTK.Services;
using Demo9_LearnPrismAndCTK.ViewModels;
using Demo9_LearnPrismAndCTK.Views;
using System.Windows;

namespace Demo9_LearnPrismAndCTK;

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
