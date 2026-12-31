using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace D19_HotReload;

public class MainWindow : Window
{
    private int _count = 0;
    private TextBlock? _txtInfo;

    public MainWindow()
    {
        Title = "Demo 19 Hot Reload";
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Width = 600;
        Height = 400;
        Content = Build();

        AddHotReload(this, Build);
    }

    private UIElement Build()
    {
        return StackPanelX(
            configure: x => {
                x.Background = Brushes.LightGreen;
                //x.Background = BuildRadialGradientBrush();
                //x.Background = BuildLinearGradientBrush();
            },
            children: [
                ButtonX(
                    configure: x => {
                        x.Content = "Update";
                        x.Margin = ThicknessX(10);
                        x.Padding = ThicknessX(10);
                        x.HorizontalAlignment = HorizontalAlignment.Left;
                        x.VerticalAlignment = VerticalAlignment.Top;

                        x.Click += (s,e) => {
                            _count++;
                            _txtInfo?.Text = $"Count: {_count}";
                        };
                    }
                ),
                TextBlockX(
                    configure: x => {
                        _txtInfo = x;
                        x.Margin = ThicknessX(10);
                        x.Text = $"Count: {_count}";
                    }
                )
            ]
        );
    }

    private Brush BuildRadialGradientBrush()
    {
        var x = new RadialGradientBrush();
        x.GradientOrigin = new Point(0.5, 0.5);
        x.Center = new Point(0.5, 0.5);
        x.RadiusX = 0.5;
        x.RadiusY = 0.5;
        x.GradientStops = new GradientStopCollection([
            new GradientStop(color: Colors.Azure, offset: 0.0),
            new GradientStop(color: Colors.DodgerBlue, offset: 1.0),
        ]);

        return x;
    }

    private Brush BuildLinearGradientBrush()
    {
        var x = new LinearGradientBrush();
        x.StartPoint = new Point( 0, 0 );
        x.EndPoint = new Point(0, 1);
        x.GradientStops = new GradientStopCollection([
            new GradientStop(color: Colors.Red, offset: 0.0),
            new GradientStop(color: Colors.Orange, offset: 0.16),
            new GradientStop(color: Colors.Yellow, offset: 0.32),
            new GradientStop(color: Colors.Green, offset: 0.48),
            new GradientStop(color: Colors.Blue, offset: 0.64),
            new GradientStop(color: Colors.Indigo, offset: 0.80),
            new GradientStop(color: Colors.Violet, offset: 1.0),
        ]);

        return x;
    }
}
