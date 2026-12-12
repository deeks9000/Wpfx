using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Demo_17_Navigation.Navigation;

namespace Demo_17_Navigation.Views;

public class NavView : UserControl
{
    private readonly INavigationService _navigationService;

    public NavView(INavigationService navigationService)
    {
        _navigationService = navigationService;

        HorizontalAlignment = HorizontalAlignment.Stretch;
        VerticalAlignment = VerticalAlignment.Stretch;
        Content = Build();
    }

    private UIElement Build()
    {
        return GridX(
            configure: x => {
                x.AddRow(GridUnitType.Pixel, 60);
                x.AddColumn(GridUnitType.Pixel, 60);
                x.AddColumn();
            },
            children: [
                BorderX(
                    configure: x => {
                        Grid.SetRow(x, 0);
                        Grid.SetColumn(x, 0);
                        x.Background = SolidColorBrushX(246,248,250);
                        x.BorderBrush = Brushes.LightGray;
                        x.BorderThickness = ThicknessX(0,1,1,1);
                    },
                    child: BuildBackButton()
                ),
                BorderX(
                    configure: x => {
                        Grid.SetRow(x, 0);
                        Grid.SetColumn(x, 1);
                        x.Background = SolidColorBrushX(246,248,250);
                        x.BorderBrush = Brushes.LightGray;
                        x.BorderThickness = ThicknessX(0,1,0,1);
                    },
                    child: BuildNavButtons()
                )
            ]
        );
    }

    private UIElement BuildBackButton()
    {
        return ButtonX(
            configure: x => {
                x.Content = "\u25C0";
                x.Margin = ThicknessX(0);
                x.Style = TryFindResource("GhostButton") as Style;
                x.SetBinding(Button.IsEnabledProperty, BindingX(b => {
                    b.Source = _navigationService;
                    b.Path = PropertyPathX(nameof(_navigationService.CanGoBack));
                    b.Mode = BindingMode.OneWay;
                }));

                x.Click += (s, e) => _navigationService.GoBackAsync();
            }
        );
    }

    private UIElement BuildNavButtons()
    {
        return StackPanelX(
            configure: x => {
                x.Orientation = Orientation.Horizontal;
                x.HorizontalAlignment = HorizontalAlignment.Stretch;
                x.VerticalAlignment = VerticalAlignment.Stretch;
            },
            children: [
                ButtonX(
                    configure: x => {
                        x.Width = 80;
                        x.Content = "Account";
                        x.Padding = ThicknessX(10);
                        x.Margin = ThicknessX(10,10,0,10);
                        x.Style = TryFindResource("GhostButton") as Style;

                        x.Click += async (s,e) => {
                            await _navigationService.NavigateToAsync(typeof(AccountView));
                        };
                    }
                ),
                ButtonX(
                    configure: x => {
                        x.Width = 80;
                        x.Content = "Basic";
                        x.Padding = ThicknessX(10);
                        x.Margin = ThicknessX(10,10,0,10);
                        x.Style = TryFindResource("GhostButton") as Style;

                        x.Click += async (s,e) => {
                            await _navigationService.NavigateToAsync(typeof(BasicView));
                        };
                    }
                ),
                ButtonX(
                    configure: x => {
                        x.Width = 80;
                        x.Content = "Card";
                        x.Padding = ThicknessX(10);
                        x.Margin = ThicknessX(10,10,0,10);
                        x.Style = TryFindResource("GhostButton") as Style;

                        x.Click += async (s,e) => {
                            Guid id = Guid.NewGuid();
                            await _navigationService.NavigateToAsync(typeof(CardView), id);
                        };
                    }
                ),
                ButtonX(
                    configure: x => {
                        x.Width = 80;
                        x.Content = "Document";
                        x.Padding = ThicknessX(10);
                        x.Margin = ThicknessX(10,10,0,10);
                        x.Style = TryFindResource("GhostButton") as Style;

                        x.Click += async (s,e) => {
                            string code = "4-8-15-16-23-42";
                            await _navigationService.NavigateToAsync(typeof(DocumentView), code);
                        };
                    }
                ),
            ]
        );
    }
}
