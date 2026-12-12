using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Demo_17_Navigation.Views;

public class HomeView : UserControl
{
    public HomeView()
    {
        Content = Build();
    }

    private UIElement Build()
    {
        return GridX(
            configure: x => {
                x.Background = Brushes.White;
            },
            children: [
                TextBlockX(
                    configure: x => {
                        x.Text = "Home";
                        x.FontSize = 24;
                        x.Margin = new Thickness(10);
                        x.HorizontalAlignment = HorizontalAlignment.Left;
                        x.VerticalAlignment = VerticalAlignment.Top;
                    }
                )
            ]
        );
    }
}
