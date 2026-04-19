using System;
using System.Windows.Controls;

namespace Demo9_LearnPrismAndCTK.Views;

/// <summary>
/// 在 Unloaded 时对实现 <see cref="IDisposable"/> 的 DataContext 再调用一次 Dispose，与导航离开时的退订形成双保险
/// （幂等：ViewModel.Dispose 内部已防重复释放）。
/// </summary>
public partial class OperationDashboardView : UserControl
{
    public OperationDashboardView()
    {
        InitializeComponent();
        Unloaded += OnUnloaded;
    }

    private void OnUnloaded(object sender, System.Windows.RoutedEventArgs e)
    {
        Unloaded -= OnUnloaded;
        if (DataContext is IDisposable disposable)
            disposable.Dispose();
    }
}
