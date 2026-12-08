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

        public WeatherController(IOpenMeteoClient openMeteoClient)
        {
            _openMeteoClient = openMeteoClient;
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
    }
}
