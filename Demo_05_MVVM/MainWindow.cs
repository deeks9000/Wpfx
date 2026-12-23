using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;

namespace Demo_05_MVVM;

public class MainWindow : Window
{
    private MainViewModel _vm;

    public MainWindow(MainViewModel vm)
    {
        _vm = vm;

        DataContext = _vm;
        Title = "Demo 05 MVVM";
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Width = 900;
        Height = 600;
        Content = Build();
    }

    private UIElement Build()
    {
        return GridX(
            configure: x => {
                x.AddRow(GridUnitType.Auto);
                x.AddRow(GridUnitType.Auto);
                x.AddRow(GridUnitType.Auto);
                x.AddRow(GridUnitType.Auto);
                x.AddRow(GridUnitType.Auto);
                x.AddRow();
            },
            children: [
                BorderX(
                    configure: x => {
                        Grid.SetRow(x, 0);
                        x.Background = Brushes.LightGray;
                    },
                    child: ButtonX(
                        configure: x => {
                            x.Content = "Update";
                            x.Margin = ThicknessX(10);
                            x.Padding = ThicknessX(10);
                            x.HorizontalAlignment = HorizontalAlignment.Left;
                            x.VerticalAlignment = VerticalAlignment.Center;
                            x.SetBinding(Button.CommandProperty, BindingX(nameof(MainViewModel.UpdateCountCommand)));
                        }
                    )
                ),
                BorderX(
                    configure: x => {
                        Grid.SetRow(x, 1);
                        x.Background = Brushes.Gold;
                    },
                    child: TextBoxX(
                        configure: x => {
                            x.Background = Brushes.Transparent;
                            x.IsReadOnly = true;
                            x.TextWrapping = TextWrapping.Wrap;
                            x.BorderThickness = ThicknessX(0);
                            x.FontSize = 24;
                            x.Margin = ThicknessX(10);
                            x.HorizontalAlignment = HorizontalAlignment.Left;
                            x.VerticalAlignment = VerticalAlignment.Center;
                            x.SetBinding(TextBox.TextProperty, BindingX(nameof(MainViewModel.Message)));
                        }
                    )
                ),
                BorderX(
                    configure: x => {
                        Grid.SetRow(x, 2);
                        x.Background = Brushes.Azure;
                    },
                    child: StackPanelX(
                        configure: x => {
                            x.Orientation = Orientation.Horizontal;
                        },
                        children: [
                            LabelX(
                                configure: x => {
                                    x.Content = "KeyBinding demo:";
                                    x.VerticalContentAlignment = VerticalAlignment.Center;
                                    x.Margin = ThicknessX(10,10,0,10);
                                    x.FontWeight = FontWeights.Bold;
                                }
                            ),
                            TextBoxX(
                                configure: x => {
                                    x.FontFamily = FontFamilyX("Consolas");
                                    x.VerticalContentAlignment = VerticalAlignment.Center;
                                    x.FontSize = 18;
                                    x.Margin = ThicknessX(10,10,0,10);
                                    x.Width = 200;
 
                                    x.SetBinding(TextBox.TextProperty, BindingX(b => {
                                        b.Path = PropertyPathX(nameof(MainViewModel.Text));
                                        b.Mode = BindingMode.TwoWay;
                                        b.UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged;
                                    }));

                                    x.InputBindings.Add(KeyBindingX(kb => {
                                        kb.Key = Key.Enter;
                                        kb.Command = _vm.AddTextCommand;
                                    }));
                                }
                            ),
                            LabelX(
                                configure: x => {
                                    x.Content = "(Insert text, then press ENTER key)";
                                    x.VerticalContentAlignment = VerticalAlignment.Center;
                                    x.Margin = ThicknessX(10,10,0,10);
                                }
                            ),
                        ]
                    )
                ),
                BorderX(
                    configure: x => {
                        Grid.SetRow(x, 3);
                        x.Background = Brushes.LightSkyBlue;
                    },
                    child: TextBoxX(
                        configure: x => {
                            x.FontFamily = FontFamilyX("Consolas");
                            x.Background = Brushes.Transparent;
                            x.IsReadOnly = true;
                            x.TextWrapping = TextWrapping.Wrap;
                            x.BorderThickness = ThicknessX(0);
                            x.FontSize = 24;
                            x.Margin = ThicknessX(10);
                            x.HorizontalAlignment = HorizontalAlignment.Left;
                            x.VerticalAlignment = VerticalAlignment.Center;
                            x.SetBinding(TextBox.TextProperty, MultiBindingX(mb => {
                                mb.Bindings.Add(BindingX(nameof(MainViewModel.FirstName)));
                                mb.Bindings.Add(BindingX(nameof(MainViewModel.MiddleName)));
                                mb.Bindings.Add(BindingX(nameof(MainViewModel.LastName)));
                                mb.StringFormat = "FIRST: {0}, MIDDLE: {1}, LAST: {2}";
                            }));
                        }
                    )
                ),
                BorderX(
                    configure: x => {
                        Grid.SetRow(x, 4);
                        x.Background = Brushes.LightYellow;
                        x.BorderBrush = Brushes.Gold;
                        x.BorderThickness= ThicknessX(4);
                    },
                    child: TextBoxX(
                        configure: x => {
                            x.Background = Brushes.Transparent;
                            x.Foreground = Brushes.DarkOrange;
                            x.FontWeight = FontWeights.SemiBold;
                            x.IsReadOnly = true;
                            x.TextWrapping = TextWrapping.Wrap;
                            x.BorderThickness = ThicknessX(0);
                            x.FontSize = 24;
                            x.Margin = ThicknessX(10);
                            x.HorizontalAlignment = HorizontalAlignment.Left;
                            x.VerticalAlignment = VerticalAlignment.Center;
                            x.SetBinding(TextBox.TextProperty, BindingX(b => {
                                b.Path = PropertyPathX(PathStringX((MainViewModel vm) => vm.SelectedCat!.Type));
                                b.StringFormat = "Type: {0}";
                            }));
                        }
                    )
                ),
                BorderX(
                    configure: x => {
                        Grid.SetRow(x, 5);
                        x.Background = Brushes.Azure;
                    },
                    child: ImageX(
                        configure: x => {
                            x.HorizontalAlignment = HorizontalAlignment.Center;
                            x.VerticalAlignment = VerticalAlignment.Center;
                            x.Stretch = Stretch.Uniform;
                            x.SetBinding(Image.SourceProperty, BindingX(PathStringX((MainViewModel vm) => vm.SelectedCat!.ImageUrl)));
                        }
                    )
                )
            ]
        );
    }
}
