using System.Windows.Controls;

namespace D17_Navigation.Navigation;

public interface INavigationService
{
    bool CanGoBack { get; }

    void SetHost(ContentControl host);

    Task NavigateToAsync(Type viewType, object? parameter = null);

    Task GoBackAsync();

    void ClearHistory();
}
