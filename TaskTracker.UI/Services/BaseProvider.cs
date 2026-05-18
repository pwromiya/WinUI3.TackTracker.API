using System.Net.Http.Headers;
using System.Text.Json;
using System.Threading.Tasks;
using System.Net.Http;

namespace TaskTracker.UI.Services;

public abstract class BaseProvider
{
    protected readonly HttpClient _httpClient;
    protected static string? _token;

    protected BaseProvider(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public static void SetToken(string token) => _token = token;

    protected async Task<T?> GetAsync<T>(string endpoint)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
        if (_token != null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _token);

        var response = await _httpClient.SendAsync(request);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
}