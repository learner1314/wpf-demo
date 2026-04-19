using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Demo9_LearnPrismAndCTK.Dialogs;
using Demo9_LearnPrismAndCTK.Events;
using Demo9_LearnPrismAndCTK.Services;
using Prism.Dialogs;
using Prism.Events;

namespace Demo9_LearnPrismAndCTK.ViewModels;

/// <summary>
/// 设置页：对话框与事件聚合仍走 Prism；属性与命令用 CTK 源生成，CanExecute 随 <see cref="AccentLabel"/> 自动刷新。
/// </summary>
public sealed partial class SystemSettingsViewModel : ObservableObject
{
    private readonly IEventAggregator _eventAggregator;
    private readonly IThemeStateService _themeState;
    private readonly IDialogService _dialogService;

    public SystemSettingsViewModel(
        IEventAggregator eventAggregator,
        IThemeStateService themeState,
        IDialogService dialogService)
    {
        _eventAggregator = eventAggregator;
        _themeState = themeState;
        _dialogService = dialogService;
    }

    [ObservableProperty]
    private string hintText =
        "在此配置主题、语言与通知等（示例页面）。本 Demo 在 Prism 容器与导航之上，使用 CommunityToolkit.Mvvm 的 [ObservableProperty] / [RelayCommand] 简化绑定代码。"
        + "先点「广播主题变更」切到含「清新蓝」的主题后，「关于」按钮才会启用。"
        + "关于弹窗内完成备注校验；此处仅展示最近一次确定提交的内容。";

    [ObservableProperty]
    private string accentLabel = "当前主题提示：默认";

    [ObservableProperty]
    private string aboutNote = "";

    partial void OnAccentLabelChanged(string? oldValue, string newValue) =>
        ShowAboutCommand.NotifyCanExecuteChanged();

    [RelayCommand]
    private void PublishTheme()
    {
        var next = AccentLabel.Contains("紫", StringComparison.Ordinal) ? "主题：清新蓝" : "主题：企业紫";
        AccentLabel = next;
        _themeState.SetLastTheme(next);
        _eventAggregator.GetEvent<ThemeChangedEvent>().Publish(next);
    }

    [RelayCommand(CanExecute = nameof(CanShowAbout))]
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

    private bool CanShowAbout() =>
        AccentLabel.Contains("清新蓝", StringComparison.Ordinal);
}
