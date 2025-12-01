using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly ILogger<WeatherForecastController> _logger;
        private readonly IDistributedCache _cache;
        private const string CacheKey = "WeatherForecast";

        public WeatherForecastController(ILogger<WeatherForecastController> logger, IDistributedCache cache)
        {
            _logger = logger;
            _cache = cache;
        }

        [HttpGet(Name = "GetWeatherForecast")]
        public async Task<IEnumerable<WeatherForecast>> Get()
        {
            // Try to get from cache
            var cachedData = await _cache.GetStringAsync(CacheKey);
            
            if (!string.IsNullOrEmpty(cachedData))
            {
                _logger.LogInformation("Returning weather forecast from cache");
                return JsonSerializer.Deserialize<WeatherForecast[]>(cachedData) ?? Array.Empty<WeatherForecast>();
            }

            // Generate new data
            _logger.LogInformation("Generating new weather forecast");
            var forecast = Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
                TemperatureC = Random.Shared.Next(-20, 55),
                Summary = Summaries[Random.Shared.Next(Summaries.Length)]
            })
            .ToArray();

            // Store in cache for 1 minute
            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1)
            };
            
            await _cache.SetStringAsync(CacheKey, JsonSerializer.Serialize(forecast), options);

            return forecast;
        }

        [HttpDelete("cache")]
        public async Task<IActionResult> ClearCache()
        {
            await _cache.RemoveAsync(CacheKey);
            _logger.LogInformation("Cache cleared");
            return Ok(new { message = "Cache cleared successfully" });
        }
    }
}
