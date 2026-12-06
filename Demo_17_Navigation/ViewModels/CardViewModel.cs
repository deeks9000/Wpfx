using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Demo_17_Navigation.ViewModels;

public class CardViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private string _text = string.Empty;

    public CardViewModel()
    {
        Text = "Computer World";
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
