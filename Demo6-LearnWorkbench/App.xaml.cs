using Demo6_LearnWorkbench.Model;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Demo6_LearnWorkbench
{
    public partial class App : Application
    {
        public static IServiceProvider AppHost { get; private set; } = null!;

        public App()
        {
            var services = new ServiceCollection();
            services.AddTransient<UserCenterViewModel>();
            services.AddTransient<SystemSettingsViewModel>();
            services.AddTransient<MainViewModel>();
            services.AddSingleton<MainWindow>();
            AppHost = services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var mainWindow = AppHost.GetRequiredService<MainWindow>();
            mainWindow.Show();
            base.OnStartup(e);
        }
    }
}
