using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace D17_Navigation.Navigation;

public class NavigationService : INavigationService, INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private readonly IServiceProvider _serviceProvider;
    private readonly Stack<Type> _history = new();

    private ContentControl? _viewHost;
    private Type? _currentViewType;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public bool CanGoBack => _history.Count > 0;

    public void SetHost(ContentControl host)
    {
        ArgumentNullException.ThrowIfNull(host);

        _viewHost = host;
        _history.Clear();
        _currentViewType = (host.Content as FrameworkElement)?.GetType();
    }

    public async Task NavigateToAsync(Type viewType, object? parameter = null)
    {
        if (_viewHost is null)
            throw new InvalidOperationException("Host control not set");

        if (_currentViewType == viewType) // Don't navigate to the current page
            return;

        if (!typeof(FrameworkElement).IsAssignableFrom(viewType))
            throw new ArgumentException("Type must be a FrameworkElement.", nameof(viewType));

        var view = (FrameworkElement)_serviceProvider.GetRequiredService(viewType);

        if (_currentViewType is not null)
            _history.Push(_currentViewType);

        _currentViewType = viewType;

        _viewHost.Content = view;

        if (view is INavigableView navigableView)
            await navigableView.OnNavigatedToAsync(parameter);

        OnPropertyChanged(nameof(CanGoBack));
    }

    public async Task GoBackAsync()
    {
        if (!CanGoBack || _viewHost is null)
            return;

        var previousViewType = _history.Pop();

        var view = (FrameworkElement)_serviceProvider.GetRequiredService(previousViewType);

        _currentViewType = previousViewType;

        _viewHost.Content = view;

        OnPropertyChanged(nameof(CanGoBack));
    }

    public void ClearHistory()
    {
        _history.Clear();

        OnPropertyChanged(nameof(CanGoBack));
    }

    private void OnPropertyChanged([CallerMemberName] string? name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
