using CommunityToolkit.Mvvm.ComponentModel;

namespace Demo7_LearnEnterpriseWorkbench.Models.ViewModels;

public partial class SystemSettingsViewModel : ObservableObject
{
    [ObservableProperty]
    private string _hintText = "在此配置主题、语言与通知等（示例页面，由 DI 注入 ViewModel）。";
}
