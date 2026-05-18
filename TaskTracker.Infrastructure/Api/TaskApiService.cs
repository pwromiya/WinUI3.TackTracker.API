using System.Net.Http;
using System.Net.Http.Json;
using TaskTracker.Application.ApiInterfaces;
using TaskTracker.Application.Services;
using TaskTracker.Contracts.Requests;

namespace TaskTracker.Infrastructure.Api;

/// <inheritdoc cref="ITaskApiService" />
public class TaskApiService : ITaskApiService
{
    private readonly HttpClient _httpClient;
    private readonly TokenStorage _tokenStorage;

    public TaskApiService(HttpClient httpClient, TokenStorage tokenStorage)
    {
        _httpClient = httpClient;
        _tokenStorage = tokenStorage;
    }

    /// <inheritdoc />
    public async Task CreateTaskAsync(CreateTaskRequest request)
    {
        _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _tokenStorage.Token);

        var response = await _httpClient.PostAsJsonAsync("api/tasks", request);
        if (!response.IsSuccessStatusCode)
            await ApiErrorParser.ThrowFromResponseAsync(response);
    }

    /// <inheritdoc />
    public async Task UpdateTaskAsync(int taskId, TaskDto dto)
    {
        _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _tokenStorage.Token);
        var response = await _httpClient.PutAsJsonAsync($"api/tasks/{taskId}", dto);

        if (!response.IsSuccessStatusCode)
            await ApiErrorParser.ThrowFromResponseAsync(response);
    }

    /// <inheritdoc />
    public async Task DeleteTaskAsync(int id)
    {
        _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _tokenStorage.Token);
        var response = await _httpClient.DeleteAsync($"api/tasks/{id}");
        if (!response.IsSuccessStatusCode)
            await ApiErrorParser.ThrowFromResponseAsync(response);
    }

    /// <inheritdoc />
    public async Task<List<TaskDto>> GetByProjectIdAsync(
        int projectId,
        GetTasksRequest request)
    {
        _httpClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _tokenStorage.Token);
        var response = await _httpClient.PostAsJsonAsync(
            $"api/tasks/project/{projectId}",
            request);
        if (!response.IsSuccessStatusCode)
            await ApiErrorParser.ThrowFromResponseAsync(response);
        return await response.Content.ReadFromJsonAsync<List<TaskDto>>() ?? new();
    }
}
