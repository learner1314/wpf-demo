

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Demo5_LearnHandyControl.Service;

namespace Demo5_LearnHandyControl.Model
{
    // 注意必须是 partial 类
    public partial class MainViewModel : ObservableObject
    {
        private readonly IDataService _dataService;

        [ObservableProperty]
        private string _searchKey = string.Empty;

        [ObservableProperty]
        private string _resultMessage = string.Empty;

        [ObservableProperty]
        private bool _isBusy;

        // 构造函数注入
        public MainViewModel(IDataService dataService)
        {
            _dataService = dataService;
        }

        [RelayCommand]
        private async Task SearchAsync()
        {
            IsBusy = true;
            ResultMessage = "正在从服务器检索...";
            // 让 UI 线程先处理绑定与布局，再进入耗时 await，否则忙碌态可能整段请求期间都不显示
            await Task.Yield();
            try
            {
                ResultMessage = await _dataService.FetchDataAsync(SearchKey);
            }
            finally
            {
                IsBusy = false;
            }
        }
    }
}
