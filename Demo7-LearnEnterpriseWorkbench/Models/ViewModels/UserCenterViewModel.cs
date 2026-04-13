using CommunityToolkit.Mvvm.ComponentModel;

namespace Demo7_LearnEnterpriseWorkbench.Models.ViewModels;

public partial class UserCenterViewModel : ObservableObject
{
    [ObservableProperty]
    private string _welcomeText = "在此管理个人资料、偏好与账号安全（示例页面，由 DI 注入 ViewModel）。";
}
