using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Input;
using TaskTracker.Application.ApiInterfaces;
using TaskTracker.UI.Commands;
using TaskTracker.Contracts.Requests;
using TaskTracker.Application.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace TaskTracker.UI.ViewModels;

public class EditTaskViewModel : INotifyPropertyChanged
{
    private readonly ITaskApiService _taskApiService;
    private readonly IErrorHandler _errorHandler;
    private readonly ILanguageService _languageService;
    private readonly int _taskId;
    private readonly int _projectId;
    private readonly bool _isEditMode;
    private readonly TaskDto? _originalTask;

    public Array Statuses => Enum.GetValues(typeof(TaskTracker.Domain.Models.TaskStatus));

    public string Title { get; set; } = "";
    public string? Description { get; set; }
    public TaskTracker.Domain.Models.TaskStatus Status { get; set; }

    public DateTimeOffset? Deadline { get; set; }

    /// <summary>Теги через запятую (например: bug, frontend).</summary>
    public string TagsText { get; set; } = "";

    public ObservableCollection<ProjectMemberDto> AssigneeOptions { get; } = new();

    private ProjectMemberDto? _selectedAssignee;
    public ProjectMemberDto? SelectedAssignee
    {
        get => _selectedAssignee;
        set
        {
            _selectedAssignee = value;
            OnPropertyChanged(nameof(SelectedAssignee));
        }
    }

    public string DialogTitle =>
        _isEditMode
            ? _languageService.GetString("EditTask")
            : _languageService.GetString("AddTask");

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public event Action? Saved;
    public event Action? Canceled;

    public EditTaskViewModel(
        ITaskApiService taskService,
        int projectId,
        TaskDto? task,
        IReadOnlyList<ProjectMemberDto> assigneeOptions,
        IErrorHandler errorHandler,
        ILanguageService languageService)
    {
        _taskApiService = taskService;
        _projectId = projectId;
        _errorHandler = errorHandler;
        _languageService = languageService;

        AssigneeOptions.Add(new ProjectMemberDto { Login = "—", UserId = 0, IsProcessAdmin = false });
        foreach (var m in assigneeOptions)
            AssigneeOptions.Add(m);

        if (task != null)
        {
            _isEditMode = true;
            _taskId = task.Id;
            _originalTask = task;
            Title = task.Title;
            Description = task.Description;
            Status = (TaskTracker.Domain.Models.TaskStatus)task.Status;
            Deadline = task.Deadline.HasValue
                ? new DateTimeOffset(DateTime.SpecifyKind(task.Deadline.Value, DateTimeKind.Local))
                : null;
            TagsText = string.Join(", ", task.Tags.Select(t => t.Name));
            SelectedAssignee = task.AssignedUserId is { } uid
                ? AssigneeOptions.FirstOrDefault(a => a.UserId == uid)
                : AssigneeOptions[0];
        }
        else
        {
            SelectedAssignee = AssigneeOptions[0];
        }

        SaveCommand = new RelayCommand(async _ => await SaveAsync());
        CancelCommand = new RelayCommand(_ => Canceled?.Invoke());
    }

    private List<TagDto> ParseTags() =>
        TagsText.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(n => !string.IsNullOrWhiteSpace(n))
            .Select(n => new TagDto { Name = n, ColorHex = "#607D8B" })
            .ToList();

    private async Task SaveAsync()
    {
        var deadline = Deadline?.LocalDateTime;
        int? assignedId = SelectedAssignee is { UserId: > 0 } a ? a.UserId : null;

        if (_isEditMode && _originalTask != null)
        {
            try
            {
                var dto = new TaskDto
                {
                    Id = _taskId,
                    Title = Title,
                    Description = Description,
                    Status = (int)Status,
                    CreatedAt = _originalTask.CreatedAt,
                    Deadline = deadline,
                    AssignedUserId = assignedId,
                    Remarks = _originalTask.Remarks,
                    Tags = ParseTags()
                };
                await _taskApiService.UpdateTaskAsync(_taskId, dto);
            }
            catch (Exception ex)
            {
                _errorHandler.Handle(ex);
                return;
            }
        }
        else
        {
            try
            {
                var request = new CreateTaskRequest
                {
                    Title = Title,
                    Description = Description,
                    ProjectId = _projectId,
                    Status = (int)Status,
                    Deadline = deadline,
                    AssignedUserId = assignedId,
                    Tags = ParseTags()
                };
                await _taskApiService.CreateTaskAsync(request);
            }
            catch (Exception ex)
            {
                _errorHandler.Handle(ex);
                return;
            }
        }

        Saved?.Invoke();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string name) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
