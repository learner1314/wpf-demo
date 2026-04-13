using System.Windows;
using Demo4_LearnDependencyInjection.Model;
using Demo4_LearnDependencyInjection.Service;
using Microsoft.Extensions.DependencyInjection;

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
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            var mainWindow = AppHost.GetRequiredService<MainWindow>();
            mainWindow.Show();
            base.OnStartup(e);
        }
    }
}
