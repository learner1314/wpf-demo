using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Demo3_LearnCommunityToolkit.Mvvm
{
    // 注意必须是 partial 类
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _searchKey = string.Empty;

        [ObservableProperty]
        private string _resultMessage = string.Empty;

        [ObservableProperty]
        private bool _isBusy;

        // 定义命令：代替传统的 Click 事件
        [RelayCommand]
        private async Task SearchAsync()
        {
            IsBusy = true;
            ResultMessage = "正在从服务器检索...";

            // 模拟网络耗时（Web 程序员最熟悉的异步）
            await Task.Delay(2000);

            ResultMessage = $"搜索结果：找到关于 '{SearchKey}' 的 10 条记录";
            IsBusy = false;
        }
    }
}
