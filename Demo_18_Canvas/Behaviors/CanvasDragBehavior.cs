using Microsoft.Xaml.Behaviors;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Demo_18_Canvas.Behaviors;

public class CanvasDragBehavior : Behavior<UIElement>
{
    private Canvas? _canvas;
    private bool _isDragging = false;
    private Point _mouseOffset;

    protected override void OnAttached()
    {
        base.OnAttached();
              
        AssociatedObject.MouseLeftButtonDown += AssociatedObject_MouseLeftButtonDown;
        AssociatedObject.MouseMove += AssociatedObject_MouseMove;
        AssociatedObject.MouseLeftButtonUp += AssociatedObject_MouseLeftButtonUp;
    }

    protected override void OnDetaching()
    {
        base.OnDetaching();

        AssociatedObject.MouseLeftButtonDown -= AssociatedObject_MouseLeftButtonDown;
        AssociatedObject.MouseMove -= AssociatedObject_MouseMove;
        AssociatedObject.MouseLeftButtonUp -= AssociatedObject_MouseLeftButtonUp;
    }

    private void AssociatedObject_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (_canvas == null)
            _canvas = VisualTreeHelper.GetParent(AssociatedObject) as Canvas;

        _isDragging = true;

        _mouseOffset = e.GetPosition(AssociatedObject);

        AssociatedObject.CaptureMouse();
    }

    private void AssociatedObject_MouseMove(object sender, MouseEventArgs e)
    {
        if (_isDragging)
        {
            Point point = e.GetPosition(_canvas);

            AssociatedObject.SetValue(Canvas.LeftProperty, point.X - _mouseOffset.X);
            AssociatedObject.SetValue(Canvas.TopProperty, point.Y - _mouseOffset.Y);
        }
    }

    private void AssociatedObject_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (_isDragging)
        {
            AssociatedObject.ReleaseMouseCapture();

            _isDragging = false;
        }
    }
}
