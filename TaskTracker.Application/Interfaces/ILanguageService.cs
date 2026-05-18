namespace TaskTracker.Application.Interfaces;

// Service interface for managing application language
public interface ILanguageService
{
    event Action LanguageChanged;
    string GetString(string key);
    void ChangeLanguage(string culture);
}