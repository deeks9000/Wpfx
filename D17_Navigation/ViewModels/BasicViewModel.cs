using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace D17_Navigation.ViewModels;

public class BasicViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private string _text = string.Empty;

    public BasicViewModel()
    {
        Text = "Building Better Worlds";
    }

    //---------------------------------------------
    // PROPERTIES

    public string Text
    {
        get => _text;

        set
        {
            if (_text != value)
            {
                _text = value;
                OnPropertyChanged();
            }
        }
    }

    //---------------------------------------------
    // COMMANDS

    //---------------------------------------------
    // Events

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
