using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Demo6_LearnWorkbench.Model
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly UserCenterViewModel _userCenter;
        private readonly SystemSettingsViewModel _systemSettings;

        public MainViewModel(UserCenterViewModel userCenter, SystemSettingsViewModel systemSettings)
        {
            _userCenter = userCenter;
            _systemSettings = systemSettings;
            SelectedNavIndex = 0;
        }

        [ObservableProperty]
        private ObservableObject? _currentChildView;

        /// <summary>
        /// 与左侧导航选中项同步（ListBox 的 SelectedIndex 或 SideMenu 通过命令改此值）。
        /// 仍通过修改 <see cref="CurrentChildView"/> 完成页面切换；索引只是「菜单状态」的单一来源，便于双向绑定。
        /// </summary>
        [ObservableProperty]
        private int _selectedNavIndex;

        partial void OnSelectedNavIndexChanged(int value)
        {
            CurrentChildView = value switch
            {
                0 => _userCenter,
                1 => _systemSettings,
                _ => _userCenter
            };
        }

        [RelayCommand]
        private void NavigateToUserCenter() => SelectedNavIndex = 0;

        [RelayCommand]
        private void NavigateToSettings() => SelectedNavIndex = 1;
    }
}
