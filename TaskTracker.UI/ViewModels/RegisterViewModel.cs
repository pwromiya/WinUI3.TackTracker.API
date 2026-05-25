using System;
using System.ComponentModel;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Input;
using TaskTracker.Application.ApiInterfaces;
using TaskTracker.Application.Interfaces;
using TaskTracker.Application.Services;
using TaskTracker.Realtime;
using TaskTracker.UI.Commands;
using TaskTracker.UI.Services;

namespace TaskTracker.UI.ViewModels;

public class RegisterViewModel : INotifyPropertyChanged
{
    private readonly IAuthApiService _authService;
    private readonly IWindowService _windowService;
    private readonly IMessageService _messageService;
    private readonly ILanguageService _languageService;
    private readonly TokenStorage _tokenStorage;
    private readonly IErrorHandler _errorHandler;
    private readonly INotificationService _notificationService;

    private string _login = string.Empty;

    public string Login
    {
        get => _login;
        set
        {
            _login = value;
            OnPropertyChanged(nameof(Login));
        }
    }

    public ICommand RegisterCommand { get; }
    public ICommand OpenLoginCommand { get; }
    public ICommand SetLangRuCommand { get; }
    public ICommand SetLangEnCommand { get; }
    public ICommand SetLangBeCommand { get; }

    public RegisterViewModel(
        IAuthApiService authService,
        IWindowService windowService,
        IMessageService messageService,
        ILanguageService languageService,
        TokenStorage tokenStorage,
        IErrorHandler errorHandler,
        INotificationService notificationService)
    {
        _authService = authService;
        _windowService = windowService;
        _messageService = messageService;
        _languageService = languageService;
        _tokenStorage = tokenStorage;
        _errorHandler = errorHandler;
        _notificationService = notificationService;

        RegisterCommand = new RelayCommand(async param => await RegisterAsync(param?.ToString()));
        OpenLoginCommand = new RelayCommand(_ =>
        {
            _windowService.ShowLogin();
            _windowService.ClosePrevious();
        });

        SetLangRuCommand = new RelayCommand(_ => _languageService.ChangeLanguage("ru"));
        SetLangEnCommand = new RelayCommand(_ => _languageService.ChangeLanguage("en"));
        SetLangBeCommand = new RelayCommand(_ => _languageService.ChangeLanguage("be"));
    }

    public async Task RegisterAsync(string? password)
    {
        if (string.IsNullOrWhiteSpace(Login))
        {
            await _messageService.ShowWarningAsync(_languageService.GetString("EnterLogin"));
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            await _messageService.ShowWarningAsync(_languageService.GetString("EnterPassword"));
            return;
        }

        try
        {
            var result = await _authService.Register(Login, password);

            if (result == null)
            {
                await _messageService.ShowWarningAsync(_languageService.GetString("RegistrationError"));
                return;
            }

            _tokenStorage.Token = result.Token;
            _tokenStorage.CurrentLogin = result.Login;
            _tokenStorage.CurrentUserId = result.Id;

            await _notificationService.ConnectAsync(_tokenStorage.Token, (int)_tokenStorage.CurrentUserId);
            await _messageService.ShowInformationAsync(
                _languageService.GetString("RegistrationSuccess"));
            _windowService.ShowMain();
            _windowService.ClosePrevious();
        }
        catch (Exception ex)
        {
            _errorHandler.Handle(ex);
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string propertyName) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
