using CommunityToolkit.Mvvm.ComponentModel;

namespace Demo9_LearnPrismAndCTK.ViewModels;

public sealed partial class UserCenterViewModel : ObservableObject
{
    [ObservableProperty]
    private string welcomeText = "在此管理个人资料、偏好与账号安全（示例页面，由 Unity 容器解析 ViewModel）。";
}
