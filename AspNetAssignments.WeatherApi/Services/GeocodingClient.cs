using AspNetAssignments.WeatherApi.Models;

namespace AspNetAssignments.WeatherApi.Services;

public interface IGeocodingClient
{
    Task<GeocodingResultDto?> GetCoordinatesAsync(string city, CancellationToken cancellationToken = default);
}

public class GeocodingClient : IGeocodingClient
{
    private readonly HttpClient _httpClient;

    public GeocodingClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<GeocodingResultDto?> GetCoordinatesAsync(string city, CancellationToken cancellationToken = default)
    {
        var encodedCity = Uri.EscapeDataString(city.Trim());
        var url = $"v1/search?name={encodedCity}&count=1&format=json";
        var response = await _httpClient.GetAsync(url, cancellationToken);
        response.EnsureSuccessStatusCode();

        var geocodingResponse = await response.Content.ReadFromJsonAsync<GeocodingResponse>(cancellationToken: cancellationToken);
        return geocodingResponse?.Results?.FirstOrDefault();
    }
}
