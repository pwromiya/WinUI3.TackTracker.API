using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Input;
using TaskTracker.Application.ApiInterfaces;
using TaskTracker.Application.Interfaces;
using TaskTracker.Application.Services;
using TaskTracker.Contracts.Requests;
using TaskTracker.Realtime;
using TaskTracker.UI.Commands;
using TaskTracker.UI.Services;
using System.Collections.Generic;

namespace TaskTracker.UI.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    private readonly IWindowService _windowService;
    private readonly IErrorHandler _errorHandler;
    private readonly IUserApiService _userApiService;
    private readonly IMessageService _messageService;
    private readonly ILanguageService _languageService;
    private readonly TokenStorage _tokenStorage;
    private readonly IAuthApiService _authApiService;
    private readonly INotificationService _notificationService;

    private object? _currentDialog;

    public ProjectsViewModel ProjectsVM { get; }
    public TasksViewModel TasksVM { get; }

    public string CurrentUserLogin => _tokenStorage?.CurrentLogin ?? string.Empty;

    public bool IsProcessAdmin => ProjectsVM.SelectedProject?.IsProcessAdmin ?? false;

    public ObservableCollection<ProjectMemberDto> ProjectMembers { get; } = new();

    public string NewMemberLogin { get; set; } = "";

    public ICommand LogoutCommand { get; }
    public ICommand SaveUserProfileCommand { get; }

    public object? CurrentDialog
    {
        get => _currentDialog;
        set { _currentDialog = value; OnPropertyChanged(nameof(CurrentDialog)); }
    }

    public ICommand ShowAddProjectCommand { get; }
    public ICommand ShowEditProjectCommand { get; }
    public ICommand ShowAddTaskCommand { get; }
    public ICommand ShowEditTaskCommand { get; }
    public ICommand AddMemberCommand { get; }
    public ICommand RemoveMemberCommand { get; }

    public MainViewModel(
        ProjectsViewModel projectsVM,
        TasksViewModel tasksVM,
        IWindowService windowService,
        IErrorHandler errorHandler,
        IUserApiService userApiService,
        IMessageService messageService,
        IAuthApiService authApiService,
        TokenStorage tokenStorage,
        ILanguageService languageService,
        INotificationService notificationService)
    {
        ProjectsVM = projectsVM;
        TasksVM = tasksVM;
        _windowService = windowService;
        _errorHandler = errorHandler;
        _userApiService = userApiService;
        _messageService = messageService;
        _authApiService = authApiService;
        _tokenStorage = tokenStorage;
        _languageService = languageService;
        _notificationService = notificationService;

        // Subscribe to push-notifications; unsubscribe in Logout()
        _notificationService.NotificationReceived += OnNotificationReceived;

        ((INotifyPropertyChanged)ProjectsVM).PropertyChanged += OnProjectsVmPropertyChanged;

        LogoutCommand = new RelayCommand(_ => Logout());

        SaveUserProfileCommand = new RelayCommand(async param =>
        {
            if (param is PasswordBox pb)
            {
                var newPassword = pb.Password;
                if (string.IsNullOrWhiteSpace(newPassword))
                {
                    await _messageService.ShowWarningAsync(_languageService.GetString("EnterPassword"));
                    return;
                }

                try
                {
                    await _userApiService.ChangePasswordAsync(newPassword);
                    await _messageService.ShowInformationAsync(_languageService.GetString("PasswordUpdated"));
                    pb.Password = string.Empty;
                }
                catch (Exception ex)
                {
                    _errorHandler.Handle(ex);
                }
            }
        });

        ShowAddProjectCommand = new RelayCommand(_ => ShowEditProject(null));
        ShowEditProjectCommand = new RelayCommand(p => ShowEditProject(p as ProjectDto), p => IsProcessAdmin);
        ShowAddTaskCommand = new RelayCommand(_ => _ = ShowEditTaskInternalAsync(null), _ => IsProcessAdmin);
        ShowEditTaskCommand = new RelayCommand(p => _ = ShowEditTaskInternalAsync(p as TaskDto), _ => IsProcessAdmin);
        AddMemberCommand = new RelayCommand(_ => _ = AddMemberAsync(), _ => IsProcessAdmin);
        RemoveMemberCommand = new RelayCommand(p =>
        {
            if (p is ProjectMemberDto { IsProcessAdmin: false } m)
                _ = RemoveMemberAsync(m);
        }, _ => IsProcessAdmin);
    }

    private async void OnProjectsVmPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(ProjectsViewModel.SelectedProject))
        {
            TasksVM.SelectedProjectId = ProjectsVM.SelectedProject?.Id;
            TasksVM.IsProcessAdmin = IsProcessAdmin; // Keep TasksVM in sync for remark delete permissions

            OnPropertyChanged(nameof(ProjectsVM));
            OnPropertyChanged(nameof(IsProcessAdmin));
            (ShowAddTaskCommand as RelayCommand).RaiseCanExecuteChanged();
            (ShowEditTaskCommand as RelayCommand).RaiseCanExecuteChanged();
            (ShowEditProjectCommand as RelayCommand).RaiseCanExecuteChanged();
            (AddMemberCommand as RelayCommand).RaiseCanExecuteChanged();
            (RemoveMemberCommand as RelayCommand).RaiseCanExecuteChanged();
            await RefreshProjectMembersAsync();
        }
    }

    private async Task RefreshProjectMembersAsync()
    {
        ProjectMembers.Clear();
        if (ProjectsVM.SelectedProject is not { } p || !p.IsProcessAdmin)
            return;

        try
        {
            var list = await ProjectsVM.ProjectService.GetProjectMembersAsync(p.Id);
            foreach (var m in list)
                ProjectMembers.Add(m);
        }
        catch (Exception ex)
        {
            _errorHandler.Handle(ex);
        }
    }

    private async Task AddMemberAsync()
    {
        if (ProjectsVM.SelectedProject is not { } p || string.IsNullOrWhiteSpace(NewMemberLogin))
            return;

        try
        {
            await ProjectsVM.ProjectService.AddProjectMemberAsync(p.Id, NewMemberLogin.Trim());
            NewMemberLogin = "";
            OnPropertyChanged(nameof(NewMemberLogin));
            await RefreshProjectMembersAsync();
        }
        catch (Exception ex)
        {
            _errorHandler.Handle(ex);
        }
    }

    private async Task RemoveMemberAsync(ProjectMemberDto member)
    {
        if (ProjectsVM.SelectedProject is not { } p)
            return;

        try
        {
            await ProjectsVM.ProjectService.RemoveProjectMemberAsync(p.Id, member.UserId);
            await RefreshProjectMembersAsync();
        }
        catch (Exception ex)
        {
            _errorHandler.Handle(ex);
        }
    }

    // Opens the SignalR connection after the main window is shown
    public async Task InitializeAsync()
    {
        if (_tokenStorage.Token is null || _tokenStorage.CurrentUserId is null)
            return;

        TasksVM.CurrentUserLogin = CurrentUserLogin; // Propagate login to TasksVM so remark delete permissions work correctly

        try
        {
            await _notificationService.ConnectAsync(
                _tokenStorage.Token,
                _tokenStorage.CurrentUserId.Value);
        }
        catch (Exception ex)
        {
            // Connection failure must not block the main UI
            _errorHandler.Handle(ex);
        }
    }

    // Incoming notification handler (SignalR thread → marshaled to UI thread)
    private void OnNotificationReceived(TaskNotificationDto notification)
    {
        App.UiDispatcherQueue?.TryEnqueue(async () =>
        {
            try
            {
                var message = notification.IsAssignment
                    ? string.Format(
                        _languageService.GetString("TaskNotificationAssigned"),
                        notification.ActorLogin,
                        notification.TaskTitle,
                        notification.ProjectName)
                    : string.Format(
                        _languageService.GetString("TaskNotificationUpdated"),
                        notification.TaskTitle,
                        notification.ProjectName,
                        notification.ActorLogin);

                await _messageService.ShowInformationAsync(message);

                // Reload tasks if the affected project is currently open
                if (TasksVM.SelectedProjectId == notification.ProjectId)
                    await TasksVM.LoadTasksAsync();
            }
            catch
            {
                // Ignore display errors (e.g. another dialog already open)
            }
        });
    }

    private void Logout()
    {
        // Unsubscribe before disconnecting to avoid memory leaks
        _notificationService.NotificationReceived -= OnNotificationReceived;
        _ = _notificationService.DisconnectAsync();

        _authApiService.ClearToken();
        _windowService.ShowRegister();
        _windowService.ClosePrevious();
        TasksVM.Clear();
        ProjectsVM.Clear();
        ProjectMembers.Clear();
    }

    public void ShowEditProject(ProjectDto? project)
    {
        if (project != null && !(project.IsProcessAdmin))
            return;

        var vm = new EditProjectViewModel(
            ProjectsVM.ProjectService,
            project,
            _errorHandler,
            _languageService);

        vm.Saved += async () =>
        {
            CurrentDialog = null;
            await ProjectsVM.LoadProjectsAsync();
        };
        vm.Canceled += () => CurrentDialog = null;

        CurrentDialog = vm;
    }

    private async Task ShowEditTaskInternalAsync(TaskDto? task)
    {
        if (TasksVM.SelectedProjectId == null)
            return;
        if (!(ProjectsVM.SelectedProject?.IsProcessAdmin ?? false))
            return;

        IReadOnlyList<ProjectMemberDto> members;
        try
        {
            members = await ProjectsVM.ProjectService.GetProjectMembersAsync(TasksVM.SelectedProjectId.Value);
        }
        catch (Exception ex)
        {
            _errorHandler.Handle(ex);
            return;
        }

        var vm = new EditTaskViewModel(
            TasksVM.TaskService,
            TasksVM.SelectedProjectId.Value,
            task,
            members,
            _errorHandler,
            _languageService);

        vm.Saved += async () =>
        {
            CurrentDialog = null;
            await TasksVM.LoadTasksAsync();
        };
        vm.Canceled += () => CurrentDialog = null;

        CurrentDialog = vm;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
