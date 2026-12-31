using D20_HotReload2.Navigation;
using D20_HotReload2.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace D20_HotReload2;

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
        Title = "Demo 20 Hot Reload Views";
        Content = Build();

        AddHotReload(this, Build);
    }

    private UIElement Build()
    {
        return GridX(
            configure: x => {
                x.AddRow(GridUnitType.Auto);
                x.AddRow();
                x.Background = Brushes.LightGray;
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
                //x.Margin = ThicknessX(20);

                x.Loaded += async (s, e) => {
                    _navigationService.SetHost(x);
                    await _navigationService.NavigateToAsync(typeof(HomeView));
                };
            }
        );
    }
}
