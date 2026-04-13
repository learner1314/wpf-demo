using CommunityToolkit.Mvvm.ComponentModel;

namespace Demo7_LearnEnterpriseWorkbench.Models.ViewModels;

public partial class OperationDashboardViewModel : ObservableObject
{
    [ObservableProperty]
    private string _summaryText = "这里展示运营指标、活跃趋势与告警摘要（示例页面）。";
}
