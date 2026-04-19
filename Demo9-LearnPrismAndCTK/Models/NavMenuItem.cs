namespace Demo9_LearnPrismAndCTK.Models;

public sealed class NavMenuItem
{
    public string Title { get; init; } = string.Empty;

    /// <summary>
    /// 区域导航目标视图名（与 RegisterForNavigation 注册的视图类型名一致）。
    /// </summary>
    public string PageKey { get; init; } = string.Empty;
}
