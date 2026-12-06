namespace Demo_17_Navigation.Navigation;

public interface INavigableView
{
    Task OnNavigatedToAsync(object? parameter = null);
}
