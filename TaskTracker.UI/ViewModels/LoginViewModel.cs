using System;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using TaskTracker.Application.ApiInterfaces;
using TaskTracker.Application.Interfaces;
using TaskTracker.Application.Services;
using TaskTracker.Realtime;
using TaskTracker.UI.Commands;
using TaskTracker.UI.Services;

namespace TaskTracker.UI.ViewModels;

public class LoginViewModel : INotifyPropertyChanged
{
    private readonly IAuthApiService _authService;
    private readonly IWindowService _windowService;
    private readonly IMessageService _messageService;
    private readonly ILanguageService _languageService;
    private readonly IErrorHandler _errorHandler;
    private readonly TokenStorage _tokenStorage;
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

    public ICommand LoginCommand { get; }

    public LoginViewModel(
        IAuthApiService authService,
        IWindowService windowService,
        IMessageService messageService,
        ILanguageService languageService,
        IErrorHandler errorHandler,
        TokenStorage tokenStorage,
        INotificationService notificationService)
    {
        _authService = authService;
        _windowService = windowService;
        _messageService = messageService;
        _languageService = languageService;
        _errorHandler = errorHandler;
        _tokenStorage = tokenStorage;
        _notificationService = notificationService;

        LoginCommand = new RelayCommand(async param => await LoginAsync(param?.ToString()));
    }

    public async Task LoginAsync(string? password)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(password))
            {
                await _messageService.ShowWarningAsync(_languageService.GetString("EnterCredentials"));
                return;
            }

            var result = await _authService.Login(Login, password);
            if (result != null)
            {
                _tokenStorage.Token = result.Token;
                _tokenStorage.CurrentLogin = result.Login;
                _tokenStorage.CurrentUserId = result.Id;

                await _notificationService.ConnectAsync(_tokenStorage.Token, (int)_tokenStorage.CurrentUserId);
                await _messageService.ShowInformationAsync(
                    _languageService.GetString("LoginSuccess"));

                _windowService.ShowMain();
                _windowService.ClosePrevious();
            }
            else
            {
                await _messageService.ShowErrorAsync(_languageService.GetString("InvalidLoginOrPassword"));
            }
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
