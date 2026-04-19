using Demo8_LearnPrism.Events;
using Demo8_LearnPrism.Services;
using Prism.Events;
using Prism.Mvvm;
using Prism.Navigation.Regions;

namespace Demo8_LearnPrism.ViewModels;

/// <summary>
/// 订阅 <see cref="ThemeChangedEvent"/> 演示 IEventAggregator。
/// 离开本页时若退订，则在设置页 Publish 时无人收听；因此用 <see cref="IThemeStateService"/> 在进入时恢复最后一次主题，
/// 且不在 <see cref="OnNavigatedFrom"/> 中退订，以便区域仍保留看板实例时后台仍能收到广播。
/// </summary>
public sealed class OperationDashboardViewModel : BindableBase, INavigationAware
{
    private readonly IEventAggregator _eventAggregator;
    private readonly IThemeStateService _themeState;
    private SubscriptionToken? _themeToken;

    private string _summaryText = "这里展示运营指标、活跃趋势与告警摘要（示例页面）。";

    public OperationDashboardViewModel(IEventAggregator eventAggregator, IThemeStateService themeState)
    {
        _eventAggregator = eventAggregator;
        _themeState = themeState;
    }

    public string SummaryText
    {
        get => _summaryText;
        set => SetProperty(ref _summaryText, value);
    }

    public void OnNavigatedTo(NavigationContext navigationContext)
    {
        //if (!string.IsNullOrEmpty(_themeState.LastThemeHint))
        //    ApplySummaryFromTheme(_themeState.LastThemeHint!);

        _themeToken ??= _eventAggregator.GetEvent<ThemeChangedEvent>().Subscribe(
            OnThemeChanged,
            ThreadOption.UIThread,
            keepSubscriberReferenceAlive: true);
    }

    private void OnThemeChanged(string themeHint)
    {
        ApplySummaryFromTheme(themeHint);
    }

    private void ApplySummaryFromTheme(string themeHint)
    {
        SummaryText = $"这里展示运营指标、活跃趋势与告警摘要。来自设置页的主题广播：{themeHint}";
    }

    public bool IsNavigationTarget(NavigationContext navigationContext) => true;

    /// <summary>
    /// 离开当前页面（手动释放更佳，实际上是弱引用，会自行释放）
    /// </summary>
    /// <param name="navigationContext"></param>
    public void OnNavigatedFrom(NavigationContext navigationContext)
    {
        //SummaryText = "已发送改变,验证IsNavigationTarget为true时，二次进入是否重用实例";
        if (_themeToken is not null)
        {
            // 不在此处对 ThemeChangedEvent 退订：否则切到设置页后 Publish 时当前无订阅者；
            //_eventAggregator.GetEvent<ThemeChangedEvent>().Unsubscribe(_themeToken);
            //_themeToken = null;
        }
    }
}
