using CommunityToolkit.Mvvm.ComponentModel;

namespace Demo7_LearnEnterpriseWorkbench.Services;

public interface INavigationService
{
    ObservableObject? CurrentViewModel { get; }

    event EventHandler? CurrentViewModelChanged;

    void Register<TViewModel>(string pageKey, bool cache = true) where TViewModel : ObservableObject;

    void Navigate(string pageKey);

    bool CanNavigate(string pageKey);
}
