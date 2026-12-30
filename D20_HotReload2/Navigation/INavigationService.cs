using System.Windows.Controls;

namespace D20_HotReload2.Navigation;

public interface INavigationService
{
    bool CanGoBack { get; }

    void SetHost(ContentControl host);

    Task NavigateToAsync(Type viewType, object? parameter = null);

    Task GoBackAsync();

    void ClearHistory();
}
