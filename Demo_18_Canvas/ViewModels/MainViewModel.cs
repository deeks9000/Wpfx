using Demo_18_Canvas.Models;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Demo_18_Canvas;

public class MainViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private double _left0 = 0;
    private double _top0 = 0;
    private double _left1 = 0;
    private double _top1 = 0;
    private double _left2 = 0;
    private double _top2 = 0;

    public MainViewModel()
    {
        // LeftTop0 = (100, 100)
        Left0 = 100 - ShapeConfig.RadialWidth;
        Top0 = 100 - ShapeConfig.RadialHeight;

        // LeftTop1 = (300, 200)
        Left1 = 300 - ShapeConfig.RadialWidth; 
        Top1 = 200 - ShapeConfig.RadialHeight;

        // LeftTop2 = (100, 300)
        Left2 = 100 - ShapeConfig.RadialWidth;
        Top2 = 300 - ShapeConfig.RadialHeight;
    }

    //---------------------------------------------
    // PROPERTIES

    public double Left0
    {
        get => _left0;

        set
        {
            if (_left0 != value)
            {
                _left0 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LeftTop0));
            }
        }
    }

    public double Top0
    {
        get => _top0;

        set
        {
            if (_top0 != value)
            {
                _top0 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LeftTop0));
            }
        }
    }

    public Coordinate LeftTop0 => new(Left0, Top0);

    //----------

    public double Left1
    {
        get => _left1;

        set
        {
            if (_left1 != value)
            {
                _left1 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LeftTop1));
            }
        }
    }

    public double Top1
    {
        get => _top1;

        set
        {
            if (_top1 != value)
            {
                _top1 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LeftTop1));
            }
        }
    }

    public Coordinate LeftTop1 => new(Left1, Top1);

    //----------

    public double Left2
    {
        get => _left2;

        set
        {
            if (_left2 != value)
            {
                _left2 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LeftTop2));
            }
        }
    }

    public double Top2
    {
        get => _top2;

        set
        {
            if (_top2 != value)
            {
                _top2 = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(LeftTop2));
            }
        }
    }

    public Coordinate LeftTop2 => new(Left2, Top2);
        

    //---------------------------------------------
    // Events

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }    
}
