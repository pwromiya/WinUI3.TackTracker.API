using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using TaskTracker.Application.ApiInterfaces;
using TaskTracker.Application.Interfaces;
using TaskTracker.Application.Services;
using TaskTracker.Contracts.Requests;
using TaskTracker.UI.Commands;
using TaskTracker.UI.Services;

namespace TaskTracker.UI.ViewModels;

// Manages tasks list for selected project (WorkSpaceView)
public class TasksViewModel : BaseViewModel
{
    public ITaskApiService TaskService { get; }  // Tasks main logic

    private readonly IMessageService _messageService; // User notifications
    private readonly ILanguageService _languageService; // Localization support
    private readonly IErrorHandler _errorHandler;
    private readonly IRemarkApiService _remarkApiService;
    public string? CurrentUserLogin { get; set; }
    public bool IsProcessAdmin { get; set; }

    public ObservableCollection<TaskDto> ProjectTasks { get; } = new();
    public ObservableCollection<RemarkDto> Remarks { get; } = new();
    private string _newRemarkText = "";

    public string NewRemarkText
    {
        get => _newRemarkText;
        set
        {
            _newRemarkText = value;
            OnPropertyChanged();
        }
    }

    private TaskDto? _selectedTask;
    public TaskDto? SelectedTask
    {
        get => _selectedTask;
        set
        {
            _selectedTask = value;
            OnPropertyChanged();  // Notify UI of selection change

            if (_selectedTask != null)
                _ = LoadRemarksAsync(_selectedTask.Id);
        }
    }

    private bool _onlyMyTasks;
    public bool OnlyMyTasks
    {
        get => _onlyMyTasks;
        set
        {
            _onlyMyTasks = value;
            OnPropertyChanged();
            _ = LoadTasksAsync();
        }
    }

    private string? _sortBy = "created";
    public string? SortBy
    {
        get => _sortBy;
        set
        {
            _sortBy = value;
            OnPropertyChanged();
            _ = LoadTasksAsync();
        }
    }

    private bool _descending = true;
    public bool Descending  // Sort direction: true = descending, false = ascending
    {
        get => _descending;
        set
        {
            _descending = value;
            OnPropertyChanged();
            _ = LoadTasksAsync();
        }
    }

    private string? _tagFilter;
    public string? TagFilter
    {
        get => _tagFilter;
        set
        {
            _tagFilter = value;
            OnPropertyChanged();
            _ = LoadTasksAsync();
        }
    }

    private int? _selectedProjectId;
    public int? SelectedProjectId
    {
        get => _selectedProjectId;
        set
        {
            _selectedProjectId = value;

            SelectedTask = null;
            Remarks.Clear();

            OnPropertyChanged();

            _ = LoadTasksAsync();
        }
    }
    public ICommand DeleteTaskCommand { get; }
    public ICommand AddRemarkCommand { get; }
    public ICommand DeleteRemarkCommand { get; }

    public TasksViewModel(
        ITaskApiService taskService,
        IMessageService messageService,
        ILanguageService languageService,
        IErrorHandler errorHandler,
        IRemarkApiService remarkApiService)
    {
        TaskService = taskService;
        _messageService = messageService;
        _languageService = languageService;
        _errorHandler = errorHandler;
        _remarkApiService = remarkApiService;

        AddRemarkCommand = new RelayCommand(async _ => await AddRemarkAsync());
        // Bind delete command with task parameter
        DeleteTaskCommand = new RelayCommand(async parameter =>
        {
            if (parameter is TaskDto task)
                await DeleteTaskAsync(task);
        });
        DeleteRemarkCommand = new RelayCommand(async parameter =>
        {
            if (parameter is RemarkDto remark)
                await DeleteRemarkAsync(remark);
        });

    }
    private async Task DeleteRemarkAsync(RemarkDto remark)
    {
        try
        {
            await _remarkApiService.DeleteRemarkAsync(remark.Id);

            Remarks.Remove(remark);
        }
        catch (Exception ex)
        {
            _errorHandler.Handle(ex);
        }
    }
    private async Task AddRemarkAsync()
    {
        try
        {
            if (SelectedTask == null)
                return;

            if (string.IsNullOrWhiteSpace(NewRemarkText))
                return;

            var dto = await _remarkApiService.AddRemarkAsync(
                new CreateRemarkRequest
                {
                    TaskId = SelectedTask.Id,
                    Text = NewRemarkText
                });
            SetRemarkPermissions(dto);

            Remarks.Add(dto);

            NewRemarkText = "";
        }
        catch (Exception ex)
        {
            _errorHandler.Handle(ex);
        }
    }
    public async Task LoadRemarksAsync(int taskId)
    {
        try
        {
            Remarks.Clear();

            var remarks = await _remarkApiService.GetByTaskIdAsync(taskId);

            foreach (var r in remarks)
            {
                SetRemarkPermissions(r);

                Remarks.Add(r);
            }
        }
        catch (Exception ex)
        {
            _errorHandler.Handle(ex);
        }
    }
    // Load tasks for project
    public async Task LoadTasksAsync()
    {
        try
        {
            ProjectTasks.Clear(); // Clear current list

            if (_selectedProjectId == null)
                return;

            var request = new GetTasksRequest
            {
                OnlyMyTasks = OnlyMyTasks,
                SortBy = SortBy,
                Descending = Descending,

                Tags = string.IsNullOrWhiteSpace(TagFilter)
                ? null
                : TagFilter
                    .Split(',', StringSplitOptions.RemoveEmptyEntries)
                    .Select(t => t.Trim())
                    .Distinct()
                    .ToList()
            };

            var tasks = await TaskService.GetByProjectIdAsync(
                _selectedProjectId.Value,
                request);

            foreach (var t in tasks)
                ProjectTasks.Add(t); // Populate observable collection
        }
        catch (Exception ex)
        {
            _errorHandler.Handle(ex);
        }
    }

    private async Task DeleteTaskAsync(TaskDto task)
    {
        try
        {
            if (task == null)
                return;

            // Delete confirmation
            if (!await _messageService.ConfirmAsync(
                    string.Format(_languageService.GetString("DeleteTaskConfirm"), task.Title),
                    _languageService.GetString("Del")))
                return;

            await TaskService.DeleteTaskAsync(task.Id);

            ProjectTasks.Remove(task); // Remove task locally without full reload
        }
        catch (Exception ex)
        {
            _errorHandler.Handle(ex);
        }
    }

    public void Clear()
    {
        ProjectTasks.Clear();
    }
    private void SetRemarkPermissions(RemarkDto remark)
    {
        remark.CanDelete = remark.UserLogin == CurrentUserLogin || IsProcessAdmin;
    }
}