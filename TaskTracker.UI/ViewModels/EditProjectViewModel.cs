using System.ComponentModel;
using System.Windows.Input;
using TaskTracker.Application.Interfaces;
using TaskTracker.Application.ApiInterfaces;
using TaskTracker.UI.Commands;
using TaskTracker.Contracts.Requests;
using System;
using System.Threading.Tasks;

namespace TaskTracker.UI.ViewModels;

public class EditProjectViewModel : INotifyPropertyChanged
{
    private readonly IProjectApiService _projectService;
    private readonly IErrorHandler _errorHandler;
    private readonly ILanguageService _languageService;
    private readonly int _projectId;
    private readonly bool _isEditMode;

    public string Name { get; set; } = "";
    public string? Description { get; set; }

    public string DialogTitle =>
        _isEditMode
            ? _languageService.GetString("EditProject")
            : _languageService.GetString("AddingProj");

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public event Action? Saved;
    public event Action? Canceled;

    public EditProjectViewModel(
        IProjectApiService projectService,
        ProjectDto? project,
        IErrorHandler errorHandler,
        ILanguageService languageService)
    {
        _projectService = projectService;
        _errorHandler = errorHandler;
        _languageService = languageService;

        if (project != null)
        {
            _isEditMode = true;
            _projectId = project.Id;
            Name = project.Name;
            Description = project.Description;
        }

        SaveCommand = new RelayCommand(async _ => await SaveAsync());
        CancelCommand = new RelayCommand(_ => Canceled?.Invoke());
    }

    private async Task SaveAsync()
    {
        if (_isEditMode)
        {
            try
            {
                await _projectService.UpdateProjectAsync(_projectId, Name, Description);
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
                await _projectService.CreateProjectAsync(Name, Description);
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
}
