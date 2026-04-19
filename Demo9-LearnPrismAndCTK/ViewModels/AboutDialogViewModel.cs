using System.Collections;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Prism.Dialogs;

namespace Demo9_LearnPrismAndCTK.ViewModels;

/// <summary>
/// 关于弹窗：Prism <see cref="IDialogAware"/> + 绑定校验 <see cref="INotifyDataErrorInfo"/>；
/// 确定/取消命令使用 CTK <see cref="RelayCommand"/>，备注长度变化时通过 <see cref="IRelayCommand.NotifyCanExecuteChanged"/> 与校验联动。
/// </summary>
public sealed partial class AboutDialogViewModel : ObservableObject, IDialogAware, INotifyDataErrorInfo
{
    private const int MaxNoteLength = 10;
    // 定义敏感字符过滤
    private const string SensitiveChars = "@#$%^&*()";  

    private readonly Dictionary<string, List<string>> _errors = new();

    public string Title => "关于 Demo9（Prism + CommunityToolkit.Mvvm）";

    [ObservableProperty]
    private string noteDraft = "";

    partial void OnNoteDraftChanged(string? oldValue, string newValue) => ValidateNoteDraft();

    [ObservableProperty]
    private string noteDraftErrorText = "";

    [ObservableProperty]
    private bool showNoteDraftError;

    [RelayCommand]
    private void Cancel() => RequestClose.Invoke(ButtonResult.Cancel);

    [RelayCommand(CanExecute = nameof(CanConfirm))]
    private void Confirm()
    {
        var p = new DialogParameters { { "AboutNote", NoteDraft.Trim() } };
        RequestClose.Invoke(p, ButtonResult.OK);
    }

    private bool CanConfirm() =>
        !string.IsNullOrEmpty(NoteDraft) &&
        (!_errors.TryGetValue(nameof(NoteDraft), out var list) || list.Count == 0);

    public DialogCloseListener RequestClose { get; set; }

    public bool CanCloseDialog() => true;

    public void OnDialogClosed()
    {
    }

    public void OnDialogOpened(IDialogParameters parameters)
    {
        NoteDraft = parameters.GetValue<string>("AboutNote") ?? "";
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

    private void ValidateNoteDraft()
    {
        const string prop = nameof(NoteDraft);
        var messages = new List<string>();

        if (NoteDraft.Length > MaxNoteLength)
            messages.Add($"备注长度不能超过 {MaxNoteLength} 个字符（当前 {NoteDraft.Length}）");
        // 敏感字符检查
        if (NoteDraft.Any(c => SensitiveChars.Contains(c)))
            messages.Add($"备注不能包含敏感字符：{SensitiveChars}");

        if (messages.Count > 0)
            _errors[prop] = messages;
        else
            _errors.Remove(prop);

        ShowNoteDraftError = messages.Count > 0;
        NoteDraftErrorText = messages.Count > 0 ? string.Join(Environment.NewLine, messages) : string.Empty;

        ErrorsChanged?.Invoke(this, new DataErrorsChangedEventArgs(prop));
        ConfirmCommand.NotifyCanExecuteChanged();
    }
}
