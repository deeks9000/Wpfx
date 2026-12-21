using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Demo_17_Navigation.Navigation;
using Demo_17_Navigation.ViewModels;

namespace Demo_17_Navigation.Views;

public class AccountView : UserControl, INavigableView
{
    private readonly AccountViewModel _vm;
    private readonly INavigationService _navigationService;

    public AccountView(AccountViewModel vm, INavigationService navigationService)
    {
        _vm = vm;
        _navigationService = navigationService;

        DataContext = _vm;
        Content = Build();
    }

    private UIElement Build()
    {
        return GridX(
            configure: x => {
                x.Background = Brushes.LightYellow;
            },
            children: [
                TextBlockX(
                    configure: x => {
                        x.Text = "Account";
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
                        x.SetBinding(TextBlock.TextProperty, BindingX(nameof(AccountViewModel.Text)));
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
