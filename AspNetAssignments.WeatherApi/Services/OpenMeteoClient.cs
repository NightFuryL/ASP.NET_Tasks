using AspNetAssignments.WeatherApi.Models;

namespace AspNetAssignments.WeatherApi.Services;

public interface IOpenMeteoClient
{
    Task<OpenMeteoResponse?> GetCurrentWeatherAsync(double lat, double lon, CancellationToken cancellationToken = default);
}

public class OpenMeteoClient : IOpenMeteoClient
{
    private readonly HttpClient _httpClient;

    public OpenMeteoClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<OpenMeteoResponse?> GetCurrentWeatherAsync(double lat, double lon, CancellationToken cancellationToken = default)
    {
        var latStr = lat.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var lonStr = lon.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var url = $"v1/forecast?latitude={latStr}&longitude={lonStr}&current_weather=true";
        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<OpenMeteoResponse>(cancellationToken: cancellationToken);
    }
}