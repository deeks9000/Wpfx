using D17_Navigation.Navigation;
using D17_Navigation.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace D17_Navigation;

public class ShellWindow : Window
{
    private readonly IServiceProvider _serviceProvider;
    private readonly INavigationService _navigationService;

    public ShellWindow(IServiceProvider serviceProvider, INavigationService navigationService)
    {
        _serviceProvider = serviceProvider;
        _navigationService = navigationService;

        Width = 800;
        Height = 500;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Title = "Demo 17 Navigation";
        Content = Build();
    }

    private UIElement Build()
    {
        return GridX(
            configure: x => {
                x.AddRow(GridUnitType.Auto);
                x.AddRow();
            },
            children: [
                BuildNavView(row: 0),
                BuildContentControl(row: 1),
            ]
        );
    }

    private UIElement BuildNavView(int row)
    {
        var view = _serviceProvider.GetRequiredService<NavView>();

        Grid.SetRow(view, row);

        return view;
    }

    private UIElement BuildContentControl(int row)
    {
        return ContentControlX(
            configure: x => {
                Grid.SetRow(x, row);

                x.Loaded += async (s, e) => {
                    _navigationService.SetHost(x);
                    await _navigationService.NavigateToAsync(typeof(HomeView));
                };
            }
        );
    }
}
