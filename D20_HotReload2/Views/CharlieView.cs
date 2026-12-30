using D20_HotReload2.Navigation;
using D20_HotReload2.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace D20_HotReload2.Views;

public class CharlieView : UserControl, INavigableView
{
    private readonly CharlieViewModel _vm;
    private readonly INavigationService _navigationService;

    public CharlieView(CharlieViewModel vm, INavigationService navigationService)
    {
        _vm = vm;
        _navigationService = navigationService;

        DataContext = _vm;
        Content = Build();

        AddHotReload(this, Build);
    }

    private UIElement Build()
    {
        return GridX(
            configure: x => {
                x.Background = Brushes.Cyan;
                //x.Background = Brushes.LightCyan;
            },
            children: [
                TextBlockX(
                    configure: x => {
                        x.Text = "Charlie";
                        x.FontSize = 24;
                        x.Margin = ThicknessX(10);
                        x.HorizontalAlignment = HorizontalAlignment.Left;
                        x.VerticalAlignment = VerticalAlignment.Top;
                    }
                ),
                TextBlockX(
                    configure: x => {
                        x.FontSize = 16;
                        x.Margin = ThicknessX(10);
                        x.HorizontalAlignment = HorizontalAlignment.Center;
                        x.VerticalAlignment = VerticalAlignment.Center;
                        x.FontStyle = FontStyles.Italic;
                        x.SetBinding(TextBlock.TextProperty, BindingX(nameof(CharlieViewModel.Text)));
                    }
                ),
                ButtonX(
                    configure: x => {
                        x.Width = 80;
                        x.Content = "Home";
                        x.Padding = ThicknessX(10);
                        x.Margin = ThicknessX(10,10,10,10);
                        x.Style = TryFindResource("GhostButton") as Style;
                        x.HorizontalAlignment = HorizontalAlignment.Right;
                        x.VerticalAlignment = VerticalAlignment.Top;

                        x.Click += async (s,e) => {
                            await _navigationService.NavigateToAsync(typeof(HomeView));
                            _navigationService.ClearHistory();
                        };
                    }
                ),
            ]
        );
    }

    public Task OnNavigatedToAsync(object? parameter)
    {
        // (Optional) Handle the supplied parameter during direct navigation
        // Can be a simple string or a complex JSON payload
        string navigationParameter = parameter?.ToString() ?? string.Empty;

        return Task.CompletedTask;
    }
}
