using AspNetAssignments.WeatherApi.Services;
using Microsoft.AspNetCore.Mvc;
using Polly.CircuitBreaker;

namespace AspNetAssignments.WeatherApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherController : Controller
    {
        private readonly IOpenMeteoClient _openMeteoClient;
        private readonly IGeocodingClient _geocodingClient;

        public WeatherController(IOpenMeteoClient openMeteoClient, IGeocodingClient geocodingClient)
        {
            _openMeteoClient = openMeteoClient;
            _geocodingClient = geocodingClient;
        }

        [HttpGet]
        public async Task<IActionResult> GetWeather(
            [FromQuery] double lat = 46.4825,
            [FromQuery] double lon = 30.7233,
            CancellationToken cancellationToken = default
        )
        {
            try
            {
                var data = await _openMeteoClient.GetCurrentWeatherAsync(lat, lon, cancellationToken);
                if (data is null)
                {
                    return NotFound("Error, no data from API");
                }
                return Ok(new
                {
                    Source = "Open-Meteo Real Api",
                    Coordinates = new { data.Latitude, data.Longitude },
                    data.Timezone,
                    TemperatureCelsius = data.CurrenWeather.Temperature,
                    WindSpeedKmh = data.CurrenWeather.WindSpeed,
                    MeasuredAt = data.CurrenWeather.Time
                });
            }
            catch (BrokenCircuitException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    Error = "Circuit Breacker is open: weather service didn`t work"
                });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    Error = "No conect to Open-Meteo",
                    Details = ex.Message
                });
            }
        }

        [HttpGet("{city}")]
        public async Task<IActionResult> GetWeatherByCity(
            string city,
            CancellationToken cancellationToken = default
        )
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                return BadRequest(new { Error = "City name is required" });
            }

            try
            {
                var location = await _geocodingClient.GetCoordinatesAsync(city, cancellationToken);
                if (location is null)
                {
                    return NotFound(new { Error = $"City '{city}' not found" });
                }

                var data = await _openMeteoClient.GetCurrentWeatherAsync(location.Latitude, location.Longitude, cancellationToken);
                if (data is null)
                {
                    return NotFound("Error, no data from API");
                }

                return Ok(new
                {
                    City = location.Name,
                    location.Country,
                    Source = "Open-Meteo Real Api",
                    Coordinates = new { data.Latitude, data.Longitude },
                    data.Timezone,
                    TemperatureCelsius = data.CurrenWeather.Temperature,
                    WindSpeedKmh = data.CurrenWeather.WindSpeed,
                    MeasuredAt = data.CurrenWeather.Time
                });
            }
            catch (BrokenCircuitException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    Error = "Circuit Breacker is open: weather service didn`t work"
                });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    Error = "No conect to Open-Meteo",
                    Details = ex.Message
                });
            }
        }
    }
}
