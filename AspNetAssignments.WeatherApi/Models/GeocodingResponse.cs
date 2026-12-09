using System.Text.Json.Serialization;

namespace AspNetAssignments.WeatherApi.Models;

public record GeocodingResponse(
    [property: JsonPropertyName("results")] List<GeocodingResultDto>? Results
);

public record GeocodingResultDto(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("latitude")] double Latitude,
    [property: JsonPropertyName("longitude")] double Longitude,
    [property: JsonPropertyName("country")] string? Country
);
