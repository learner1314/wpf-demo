using CommunityToolkit.Mvvm.DependencyInjection;
using Demo7_LearnEnterpriseWorkbench.Models.ViewModels;
using Demo7_LearnEnterpriseWorkbench.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using System.Windows;

namespace Demo7_LearnEnterpriseWorkbench;

public partial class App : Application
{
    public static IServiceProvider AppHost { get; private set; } = null!;

    public App()
    {
        var services = new ServiceCollection();

        services.AddSingleton<INavigationService, NavigationService>();
        services.AddTransient<UserCenterViewModel>();
        services.AddTransient<SystemSettingsViewModel>();
        services.AddTransient<OperationDashboardViewModel>();
        services.AddTransient<MainViewModel>();
        services.AddSingleton<MainWindow>();

        AppHost = services.BuildServiceProvider();

        // 通过Ioc.Default 与 CommunityToolkit.Mvvm 框架 建立连接
        Ioc.Default.ConfigureServices(AppHost);

        var navigation = Ioc.Default.GetRequiredService<INavigationService>();
        navigation.Register<UserCenterViewModel>("user-center");
        navigation.Register<SystemSettingsViewModel>("system-settings");
        navigation.Register<OperationDashboardViewModel>("operation-dashboard");
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        // 方案 A（保留，不启用）：DataTemplate 由 App.xaml 合并字典提供。

        // 方案 B（当前启用）：启动时按命名约定自动注册 ViewModel -> View 的 DataTemplate。
        ViewTemplateRegistrar.RegisterByConvention(Resources, Assembly.GetExecutingAssembly());

        var mainWindow = Ioc.Default.GetRequiredService<MainWindow>();
        mainWindow.Show();
        base.OnStartup(e);
    }
}
