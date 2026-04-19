namespace Demo9_LearnPrismAndCTK.Services;

/// <summary>
/// 保存最后一次主题广播文案，避免「离开看板后已退订，在设置页 Publish 时无人收听、再进入看板也等不到新事件」。
/// </summary>
public interface IThemeStateService
{
    string? LastThemeHint { get; }

    void SetLastTheme(string hint);
}
