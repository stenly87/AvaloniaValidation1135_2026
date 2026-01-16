using System.ComponentModel.DataAnnotations;

namespace AvaloniaValidationData;

public class MainVM : BaseVM
{
    private string _title;
    public RegistrationData RegistrationData { get; set; } = new();
    
    public RelayCommand NextStep { get; }

    public string Title
    {
        get => _title;
        set
        {
            if (value == _title) return;
            _title = value;
            OnPropertyChanged();
        }
    }

    public MainVM()
    {
        NextStep = new(() =>
        {
            // здесь мог бы быть полезный код, но тут это:
            Title = RegistrationData.HasErrors ? "Fail" : "Success";
        });
    }
}