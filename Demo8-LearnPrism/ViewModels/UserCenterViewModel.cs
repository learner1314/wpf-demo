using Prism.Mvvm;

namespace Demo8_LearnPrism.ViewModels;

public sealed class UserCenterViewModel : BindableBase
{
    private string _welcomeText = "在此管理个人资料、偏好与账号安全（示例页面，由 Unity 容器解析 ViewModel）。";

    public string WelcomeText
    {
        get => _welcomeText;
        set => SetProperty(ref _welcomeText, value);
    }
}
