using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using Demo_17_Navigation.Navigation;
using Demo_17_Navigation.Views;

namespace Demo_17_Navigation;

public class ShellWindow : Window
{
    private readonly IServiceProvider _serviceProvider;
    private readonly INavigationService _navigationService;

    private ContentControl? _viewHost;

    public ShellWindow(IServiceProvider serviceProvider, INavigationService navigationService)
    {
        _serviceProvider = serviceProvider;
        _navigationService = navigationService;

        Width = 800;
        Height = 500;
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Title = "Demo 17 Navigation";
        Content = Build();

        Loaded += async (s,e) => {
            _navigationService.SetHost(_viewHost!);
            await _navigationService.NavigateToAsync(typeof(HomeView));
        };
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
                _viewHost = x;
            }
        );
    }
}
