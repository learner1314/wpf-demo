

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Demo4_LearnDependencyInjection.Service;

namespace Demo4_LearnDependencyInjection.Model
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
