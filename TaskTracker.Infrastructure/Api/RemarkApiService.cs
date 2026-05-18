using System.Net.Http.Headers;
using System.Net.Http.Json;
using TaskTracker.Application.ApiInterfaces;
using TaskTracker.Application.Services;
using TaskTracker.Contracts.Requests;
using TaskTracker.Contracts.Responses;

namespace TaskTracker.Infrastructure.Api;

public class RemarkApiService : IRemarkApiService
{
    private readonly HttpClient _httpClient;
    private readonly TokenStorage _tokenStorage;

    public RemarkApiService(HttpClient httpClient, TokenStorage tokenStorage)
    {
        _httpClient = httpClient;
        _tokenStorage = tokenStorage;
    }

    private void SetAuth()
    {
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _tokenStorage.Token);
    }

    public async Task<List<RemarkDto>> GetByTaskIdAsync(int taskId)
    {
        SetAuth();

        var response = await _httpClient.GetAsync($"api/remarks/task/{taskId}");

        if (!response.IsSuccessStatusCode)
            await ApiErrorParser.ThrowFromResponseAsync(response);

        return await response.Content.ReadFromJsonAsync<List<RemarkDto>>() ?? new();
    }

    public async Task<RemarkDto> AddRemarkAsync(CreateRemarkRequest request)
    {
        SetAuth();

        var response = await _httpClient.PostAsJsonAsync("api/remarks", request);

        if (!response.IsSuccessStatusCode)
            await ApiErrorParser.ThrowFromResponseAsync(response);

        return await response.Content.ReadFromJsonAsync<RemarkDto>()
               ?? throw new Exception("Empty response");
    }

    public async Task DeleteRemarkAsync(int remarkId)
    {
        SetAuth();

        var response = await _httpClient.DeleteAsync($"api/remarks/{remarkId}");

        if (!response.IsSuccessStatusCode)
            await ApiErrorParser.ThrowFromResponseAsync(response);
    }
}