using CommunityToolkit.Mvvm.ComponentModel;

namespace Demo7_LearnEnterpriseWorkbench.Models;

public sealed class NavMenuItem
{
    public string Title { get; init; } = string.Empty;
    public string PageKey { get; init; } = string.Empty;
}
