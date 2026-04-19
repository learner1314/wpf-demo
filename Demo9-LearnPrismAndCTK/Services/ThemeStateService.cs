namespace Demo9_LearnPrismAndCTK.Services;

public sealed class ThemeStateService : IThemeStateService
{
    public string? LastThemeHint { get; private set; }

    public void SetLastTheme(string hint)
    {
        LastThemeHint = hint;
    }
}
