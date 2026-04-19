using CommunityToolkit.Mvvm.ComponentModel;
using Demo9_LearnPrismAndCTK.Events;
using Prism.Events;
using Prism.Navigation.Regions;

namespace Demo9_LearnPrismAndCTK.ViewModels;

/// <summary>
/// 订阅 <see cref="ThemeChangedEvent"/> 演示 IEventAggregator；导航感知仍由 Prism 接口承担。
/// </summary>
public sealed partial class OperationDashboardViewModel : ObservableObject, INavigationAware
{
    private readonly IEventAggregator _eventAggregator;
    private SubscriptionToken? _themeToken;

    public OperationDashboardViewModel(IEventAggregator eventAggregator)
    {
        _eventAggregator = eventAggregator;
    }

    [ObservableProperty]
    private string summaryText = "这里展示运营指标、活跃趋势与告警摘要（示例页面）。";

    public void OnNavigatedTo(NavigationContext navigationContext)
    {
        _themeToken ??= _eventAggregator.GetEvent<ThemeChangedEvent>().Subscribe(
            OnThemeChanged,
            ThreadOption.UIThread,
            keepSubscriberReferenceAlive: true);
    }

    private void OnThemeChanged(string themeHint)
    {
        SummaryText = $"这里展示运营指标、活跃趋势与告警摘要。来自设置页的主题广播：{themeHint}";
    }

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
    }
}
