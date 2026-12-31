using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace D20_HotReload2.ViewModels;

public class DeltaViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private string _text = string.Empty;

    public DeltaViewModel()
    {
        Text = "Delta Tau Chi";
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
