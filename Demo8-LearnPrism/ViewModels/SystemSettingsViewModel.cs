using Demo8_LearnPrism.Dialogs;
using Demo8_LearnPrism.Events;
using Demo8_LearnPrism.Services;
using Prism.Commands;
using Prism.Dialogs;
using Prism.Events;
using Prism.Mvvm;

namespace Demo8_LearnPrism.ViewModels;

public sealed class SystemSettingsViewModel : BindableBase
{
    private readonly IEventAggregator _eventAggregator;
    private readonly IThemeStateService _themeState;
    private readonly IDialogService _dialogService;

    private string _hintText =
        "在此配置主题、语言与通知等（示例页面，由 Unity 容器解析 ViewModel）。"
        + "演示 ObservesProperty：先点「广播主题变更」切到含「清新蓝」的主题后，「关于」按钮才会启用。"
        + "关于弹窗内完成备注校验；此处仅展示最近一次确定提交的内容。";

    private string _accentLabel = "当前主题提示：默认";

    private string _aboutNote = "";

    public SystemSettingsViewModel(
        IEventAggregator eventAggregator,
        IThemeStateService themeState,
        IDialogService dialogService)
    {
        _eventAggregator = eventAggregator;
        _themeState = themeState;
        _dialogService = dialogService;
        PublishThemeCommand = new DelegateCommand(PublishDemoTheme);
        ShowAboutCommand = new DelegateCommand(ShowAbout, CanShowAbout)
            .ObservesProperty(() => AccentLabel);
    }

    public string HintText
    {
        get => _hintText;
        set => SetProperty(ref _hintText, value);
    }

    public string AccentLabel
    {
        get => _accentLabel;
        set => SetProperty(ref _accentLabel, value);
    }

    /// <summary>关于弹窗确定后回传的备注（不做校验，仅展示）。</summary>
    public string AboutNote
    {
        get => _aboutNote;
        set => SetProperty(ref _aboutNote, value);
    }

    public DelegateCommand PublishThemeCommand { get; }

    public DelegateCommand ShowAboutCommand { get; }

    private bool CanShowAbout() =>
        AccentLabel.Contains("清新蓝", StringComparison.Ordinal);

    private void PublishDemoTheme()
    {
        var next = AccentLabel.Contains("紫", StringComparison.Ordinal) ? "主题：清新蓝" : "主题：企业紫";
        AccentLabel = next;
        _themeState.SetLastTheme(next);
        _eventAggregator.GetEvent<ThemeChangedEvent>().Publish(next);
    }

    private void ShowAbout()
    {
        var parameters = new DialogParameters { { "AboutNote", AboutNote } };
        _dialogService.ShowDialog(
            nameof(AboutDialog),
            parameters,
            r =>
            {
                if (r.Result != ButtonResult.OK)
                    return;
                AboutNote = r.Parameters.GetValue<string>("AboutNote") ?? "";
            });
    }
}
