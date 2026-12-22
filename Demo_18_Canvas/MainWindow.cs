using Demo_18_Canvas.Behaviors;
using Demo_18_Canvas.Models;
using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Demo_18_Canvas;

public class MainWindow : Window
{
    private MainViewModel _vm;
    private Polyline? _polyline;
    private PathFigure? _figure;

    public MainWindow(MainViewModel vm)
    {
        _vm = vm;

        DataContext = _vm;
        Title = "Demo 18 Canvas";
        WindowStartupLocation = WindowStartupLocation.CenterScreen;
        Width = 800;
        Height = 500;
        Content = Build();

        _vm.PropertyChanged += ViewModel_PropertyChanged; 
    }

    private UIElement Build()
    {        
        return CanvasX(
            children: [
                 BuildPolyline(),
                 BuildPath(),
                 BuildShape0(),
                 BuildShape1(),
                 BuildShape2(),
            ]
        );
    }

    private UIElement BuildShape0()
    {
        var x = new Ellipse();
        x.Fill = Brushes.Blue;
        x.Opacity = 0.5;
        x.Width = 2 * ShapeConfig.RadialWidth;
        x.Height = 2 * ShapeConfig.RadialHeight;
        x.SetBinding(Canvas.LeftProperty, BindingX(b => {
            b.Path = PropertyPathX(nameof(MainViewModel.Left0));
            b.Mode = BindingMode.TwoWay;
        }));
        x.SetBinding(Canvas.TopProperty, BindingX(b => {
            b.Path = PropertyPathX(nameof(MainViewModel.Top0));
            b.Mode = BindingMode.TwoWay;
        }));

        Interaction.GetBehaviors(x).Add(new CanvasDragBehavior());

        x.MouseEnter += (s, e) => {
            x.Fill = Brushes.LightBlue;
        };

        x.MouseLeave += (s, e) => {
            x.Fill = Brushes.Blue;
        };

        return x;
    }

    private UIElement BuildShape1()
    {
        var x = new Rectangle();
        x.Fill = Brushes.Red;
        x.Opacity = 0.5;
        x.Width = 2 * ShapeConfig.RadialWidth;
        x.Height = 2 * ShapeConfig.RadialHeight;
        x.SetBinding(Canvas.LeftProperty, BindingX(b => {
            b.Path = PropertyPathX(nameof(MainViewModel.Left1));
            b.Mode = BindingMode.TwoWay;
        }));        
        x.SetBinding(Canvas.TopProperty, BindingX(b => {
            b.Path = PropertyPathX(nameof(MainViewModel.Top1));
            b.Mode = BindingMode.TwoWay;
        }));

        Interaction.GetBehaviors(x).Add(new CanvasDragBehavior());

        x.MouseEnter += (s, e) => {
            x.Fill = Brushes.Pink;
        };

        x.MouseLeave += (s, e) => {
            x.Fill = Brushes.Red;
        };

        return x;
    }

    private UIElement BuildShape2()
    {
        var x = new Ellipse();
        x.Fill = Brushes.Blue;
        x.Opacity = 0.5;
        x.Width = 2 * ShapeConfig.RadialWidth;
        x.Height = 2 * ShapeConfig.RadialHeight;
        x.SetBinding(Canvas.LeftProperty, BindingX(b => {
            b.Path = PropertyPathX(nameof(MainViewModel.Left2));
            b.Mode = BindingMode.TwoWay;
        }));
        x.SetBinding(Canvas.TopProperty, BindingX(b => {
            b.Path = PropertyPathX(nameof(MainViewModel.Top2));
            b.Mode = BindingMode.TwoWay;
        }));

        Interaction.GetBehaviors(x).Add(new CanvasDragBehavior());

        x.MouseEnter += (s, e) => {
            x.Fill = Brushes.LightBlue;
        };

        x.MouseLeave += (s, e) => {
            x.Fill = Brushes.Blue;
        };

        return x;
    }

    private UIElement BuildPolyline()
    {
        var x = new Polyline();
        x.Stroke = Brushes.LightGray;
        x.StrokeDashArray = new DoubleCollection([2, 2]);
        x.Points = new PointCollection([
            new Point(_vm.Left0 + ShapeConfig.RadialWidth, _vm.Top0 + ShapeConfig.RadialHeight),
            new Point(_vm.Left1 + ShapeConfig.RadialWidth, _vm.Top1 + ShapeConfig.RadialHeight),
            new Point(_vm.Left2 + ShapeConfig.RadialWidth, _vm.Top2 + ShapeConfig.RadialHeight)
        ]);

        _polyline = x;

        return x;
    }

    private UIElement BuildPath()
    {
        var figure = new PathFigure();
        figure.StartPoint = new Point(_vm.Left0 + ShapeConfig.RadialWidth, _vm.Top0 + ShapeConfig.RadialHeight);
        figure.Segments = new PathSegmentCollection([
            new QuadraticBezierSegment(
                new Point(_vm.Left1 + ShapeConfig.RadialWidth, _vm.Top1 + ShapeConfig.RadialHeight),
                new Point(_vm.Left2 + ShapeConfig.RadialWidth, _vm.Top2 + ShapeConfig.RadialHeight),
                true
            )
        ]);

        _figure = figure;

        var x = new Path();
        x.Stroke = Brushes.Green;
        x.StrokeThickness = 2;
        x.Data = new PathGeometry([
            figure
        ]);

        return x;
    }

    private void ViewModel_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        switch (e.PropertyName)
        {
            case nameof(MainViewModel.LeftTop0):
                UpdateUI_LeftTop0(_vm.LeftTop0);
                break;

            case nameof(MainViewModel.LeftTop1):
                UpdateUI_LeftTop1(_vm.LeftTop1);
                break;

            case nameof(MainViewModel.LeftTop2):
                UpdateUI_LeftTop2(_vm.LeftTop2);
                break;
        }
    }

    private void UpdateUI_LeftTop0(Coordinate coord)
    {
        _polyline?.Points[0] = new Point(coord.X + ShapeConfig.RadialWidth, coord.Y + ShapeConfig.RadialHeight);

        _figure?.StartPoint = new Point(coord.X + ShapeConfig.RadialWidth, coord.Y + ShapeConfig.RadialHeight);
    }

    private void UpdateUI_LeftTop1(Coordinate coord)
    {
        _polyline?.Points[1] = new Point(coord.X + ShapeConfig.RadialWidth, coord.Y + ShapeConfig.RadialHeight);

        var bezierSegment = _figure?.Segments[0] as QuadraticBezierSegment;
        bezierSegment?.Point1 = new Point(coord.X + ShapeConfig.RadialWidth, coord.Y + ShapeConfig.RadialHeight);
    }

    private void UpdateUI_LeftTop2(Coordinate coord)
    {
        _polyline?.Points[2] = new Point(coord.X + ShapeConfig.RadialWidth, coord.Y + ShapeConfig.RadialHeight);

        var bezierSegment = _figure?.Segments[0] as QuadraticBezierSegment;
        bezierSegment?.Point2 = new Point(coord.X + ShapeConfig.RadialWidth, coord.Y + ShapeConfig.RadialHeight);
    }
}
