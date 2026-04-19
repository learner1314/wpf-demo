namespace Demo8_LearnPrism.Services;

public sealed class ThemeStateService : IThemeStateService
{
    public string? LastThemeHint { get; private set; }

    public void SetLastTheme(string hint)
    {
        LastThemeHint = hint;
    }
}
