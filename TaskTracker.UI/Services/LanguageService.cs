using Microsoft.UI.Xaml;
using TaskTracker.Application.Interfaces;
using System;

namespace TaskTracker.UI.Services;

public sealed class LanguageService : ILanguageService
{
    private const string StringsUriPrefix = "ms-appx:///Resources/Strings/Strings.";
    public event Action? LanguageChanged;
    public void ChangeLanguage(string culture)
    {
        var app = Microsoft.UI.Xaml.Application.Current;
        if (app?.Resources.MergedDictionaries is not { } merged)
            return;

        for (var i = merged.Count - 1; i >= 0; i--)
        {
            var md = merged[i];
            var uri = md.Source?.AbsoluteUri ?? string.Empty;
            if (uri.Contains("Strings.", StringComparison.OrdinalIgnoreCase))
            {
                merged.RemoveAt(i);
                break;
            }
        }

        merged.Add(new ResourceDictionary
        {
            Source = new Uri($"{StringsUriPrefix}{culture}.xaml")
        });

        LanguageChanged?.Invoke();
    }

    public string GetString(string key)
    {
        try
        {
            var res = Microsoft.UI.Xaml.Application.Current?.Resources[key];
            return res as string ?? key;
        }
        catch
        {
            return key;
        }
    }
}
