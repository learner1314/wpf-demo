using System.Windows.Input;

namespace Demo8_LearnPrism.Commands;

/// <summary>
/// 无参异步命令：实现 <see cref="ICommand"/>，在内部 await 异步委托；
/// 默认执行期间禁止再次执行。
/// </summary>
public sealed class AsyncDelegateCommand : ICommand
{
    private readonly Func<Task> _execute;
    private readonly Func<bool>? _canExecute;
    private readonly bool _allowConcurrentExecution;
    private int _isExecuting;

    public AsyncDelegateCommand(
        Func<Task> execute,
        Func<bool>? canExecute = null,
        bool allowConcurrentExecution = false)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
        _allowConcurrentExecution = allowConcurrentExecution;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        if (!_allowConcurrentExecution && Volatile.Read(ref _isExecuting) != 0)
            return false;

        return _canExecute?.Invoke() ?? true;
    }

    public void Execute(object? parameter) => _ = ExecuteAsync(parameter);

    public async Task ExecuteAsync(object? parameter)
    {
        if (!CanExecute(parameter))
            return;

        if (!_allowConcurrentExecution)
            Interlocked.Exchange(ref _isExecuting, 1);

        RaiseCanExecuteChanged();

        try
        {
            await _execute().ConfigureAwait(true);
        }
        finally
        {
            if (!_allowConcurrentExecution)
                Interlocked.Exchange(ref _isExecuting, 0);
            RaiseCanExecuteChanged();
        }
    }

    public void RaiseCanExecuteChanged() =>
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

/// <summary>
/// 带参异步命令；<see cref="Execute"/> 的 parameter 会传给异步委托。
/// </summary>
public sealed class AsyncDelegateCommand<T> : ICommand
{
    private readonly Func<T?, Task> _execute;
    private readonly Func<T?, bool>? _canExecute;
    private readonly bool _allowConcurrentExecution;
    private int _isExecuting;

    public AsyncDelegateCommand(
        Func<T?, Task> execute,
        Func<T?, bool>? canExecute = null,
        bool allowConcurrentExecution = false)
    {
        _execute = execute ?? throw new ArgumentNullException(nameof(execute));
        _canExecute = canExecute;
        _allowConcurrentExecution = allowConcurrentExecution;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter)
    {
        if (!_allowConcurrentExecution && Volatile.Read(ref _isExecuting) != 0)
            return false;

        if (parameter is not null && parameter is not T)
            return false;

        var arg = parameter is T t ? t : default;
        return _canExecute?.Invoke(arg) ?? true;
    }

    public void Execute(object? parameter) => _ = ExecuteAsync(parameter);

    public async Task ExecuteAsync(object? parameter)
    {
        if (!CanExecute(parameter))
            return;

        if (!_allowConcurrentExecution)
            Interlocked.Exchange(ref _isExecuting, 1);

        RaiseCanExecuteChanged();

        try
        {
            var arg = parameter is T t ? t : default;
            await _execute(arg).ConfigureAwait(true);
        }
        finally
        {
            if (!_allowConcurrentExecution)
                Interlocked.Exchange(ref _isExecuting, 0);
            RaiseCanExecuteChanged();
        }
    }

    public void RaiseCanExecuteChanged() =>
        CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
