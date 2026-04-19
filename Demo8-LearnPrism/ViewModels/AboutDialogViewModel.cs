using System.Collections;
using System.ComponentModel;
using System.Linq;
using Prism.Commands;
using Prism.Dialogs;
using Prism.Mvvm;

namespace Demo8_LearnPrism.ViewModels;

/// <summary>
/// 关于弹窗：备注校验使用 <see cref="INotifyDataErrorInfo"/>，由绑定 ValidatesOnNotifyDataErrors 驱动文本框错误装饰。
/// </summary>
public sealed class AboutDialogViewModel : BindableBase, IDialogAware, INotifyDataErrorInfo
{
    private const int MaxNoteLength = 10;

    private readonly Dictionary<string, List<string>> _errors = new();

    private string _noteDraft = "";
    private string _noteDraftErrorText = "";
    private bool _showNoteDraftError;

    public AboutDialogViewModel()
    {
        ConfirmCommand = new DelegateCommand(Confirm, CanConfirm).ObservesProperty(() => NoteDraft);
        CancelCommand = new DelegateCommand(() => RequestClose.Invoke(ButtonResult.Cancel));
    }

    public string Title => "关于 Demo8（Prism.Unity）";

    /// <summary>弹窗内编辑的备注草稿（确定后回传给系统设置页）。</summary>
    public string NoteDraft
    {
        get => _noteDraft;
        set
        {
            if (SetProperty(ref _noteDraft, value))
                ValidateNoteDraft();
        }
    }

    /// <summary>与 INotifyDataErrorInfo 同步的说明文案，用于排进布局的 TextBlock（避免默认 Adorner 重叠）。</summary>
    public string NoteDraftErrorText
    {
        get => _noteDraftErrorText;
        private set => SetProperty(ref _noteDraftErrorText, value);
    }

    public bool ShowNoteDraftError
    {
        get => _showNoteDraftError;
        private set => SetProperty(ref _showNoteDraftError, value);
    }

    public DelegateCommand ConfirmCommand { get; }

    public DelegateCommand CancelCommand { get; }

    public DialogCloseListener RequestClose { get; set; }

    public bool CanCloseDialog() => true;

    public void OnDialogClosed()
    {
    }

    public void OnDialogOpened(IDialogParameters parameters)
    {
        NoteDraft = parameters.GetValue<string>("AboutNote") ?? "";
        // 与当前草稿相同时 SetProperty 不会触发校验，仍需刷新错误状态与「确定」可用性
        ValidateNoteDraft();
    }

    public bool HasErrors => _errors.Values.Any(static e => e.Count > 0);

    public event EventHandler<DataErrorsChangedEventArgs>? ErrorsChanged;

    public IEnumerable GetErrors(string? propertyName)
    {
        if (string.IsNullOrEmpty(propertyName) ||
            !_errors.TryGetValue(propertyName, out var list) ||
            list.Count == 0)
            return Array.Empty<string>();

        return list;
    }

    private void Confirm()
    {
        var p = new DialogParameters { { "AboutNote", NoteDraft.Trim() } };
        RequestClose.Invoke(p, ButtonResult.OK);
    }

    private bool CanConfirm() =>
       !string.IsNullOrEmpty(NoteDraft) && (!_errors.TryGetValue(nameof(NoteDraft), out var list) || list.Count == 0);

    private void ValidateNoteDraft()
    {
        const string prop = nameof(NoteDraft);
        var messages = new List<string>();

        if (NoteDraft.Length > MaxNoteLength)
            messages.Add($"备注长度不能超过 {MaxNoteLength} 个字符（当前 {NoteDraft.Length}）。");

        if (messages.Count > 0)
            _errors[prop] = messages;
        else
            _errors.Remove(prop);

        ShowNoteDraftError = messages.Count > 0;
        NoteDraftErrorText = messages.Count > 0 ? string.Join(" ", messages) : string.Empty;

        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(prop));
        ConfirmCommand.RaiseCanExecuteChanged();
    }
}
