using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

namespace Demo7_LearnEnterpriseWorkbench.Services;

public sealed class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly Dictionary<string, (Type ViewModelType, bool Cache)> _registrations = new();
    private readonly Dictionary<string, ObservableObject> _cache = new();

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public ObservableObject? CurrentViewModel { get; private set; }

    public event EventHandler? CurrentViewModelChanged;

    public void Register<TViewModel>(string pageKey, bool cache = true) where TViewModel : ObservableObject
    {
        _registrations[pageKey] = (typeof(TViewModel), cache);
    }

    public bool CanNavigate(string pageKey) => _registrations.ContainsKey(pageKey);

    public void Navigate(string pageKey)
    {
        if (!_registrations.TryGetValue(pageKey, out var registration))
        {
            throw new InvalidOperationException($"Page key '{pageKey}' is not registered.");
        }

        if (registration.Cache && _cache.TryGetValue(pageKey, out var cachedVm))
        {
            CurrentViewModel = cachedVm;
            CurrentViewModelChanged?.Invoke(this, EventArgs.Empty);
            return;
        }

        var instance = (ObservableObject)_serviceProvider.GetRequiredService(registration.ViewModelType);

        if (registration.Cache)
        {
            _cache[pageKey] = instance;
        }

        CurrentViewModel = instance;
        CurrentViewModelChanged?.Invoke(this, EventArgs.Empty);
    }
}
