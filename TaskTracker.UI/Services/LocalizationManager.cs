using System.ComponentModel;
using TaskTracker.Application.Interfaces;

namespace TaskTracker.UI.Services;

public class LocalizationManager : INotifyPropertyChanged
{
    private readonly ILanguageService _languageService;

    public LocalizationManager(ILanguageService languageService)
    {
        _languageService = languageService;

        _languageService.LanguageChanged += () =>
        {
            OnPropertyChanged("Item[]");
            OnPropertyChanged(string.Empty);
        };
    }

    public string this[string key] => _languageService.GetString(key);

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}