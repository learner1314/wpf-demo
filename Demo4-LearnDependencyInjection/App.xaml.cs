using CommunityToolkit.Mvvm.DependencyInjection;
using Demo4_LearnDependencyInjection.Model;
using Demo4_LearnDependencyInjection.Service;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Demo4_LearnDependencyInjection
{
    public partial class App : Application
    {
        public static IServiceProvider AppHost { get; private set; } = null!;

        public App()
        {
            var services = new ServiceCollection();
            services.AddSingleton<IDataService, MyDataService>();
            services.AddTransient<MainViewModel>();
            services.AddSingleton<MainWindow>();
            AppHost = services.BuildServiceProvider();

            // 通过Ioc.Default 与 CommunityToolkit.Mvvm 框架 建立连接
            Ioc.Default.ConfigureServices(AppHost);
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var mainWindow = Ioc.Default.GetRequiredService<MainWindow>();
            mainWindow.Show();
            base.OnStartup(e);
        }
    }
}
