namespace D20_HotReload2.Navigation;

public interface INavigableView
{
    Task OnNavigatedToAsync(object? parameter = null);
}
