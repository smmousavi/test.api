using api.Services;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

[ApiController]
[Route("[controller]")]
public class TestCacheController : ControllerBase
{
    private readonly ITaggedCacheService _cacheService;
    private readonly ILogger<TestCacheController> _logger;

    public TestCacheController(ITaggedCacheService cacheService, ILogger<TestCacheController> logger)
    {
        _cacheService = cacheService;
        _logger = logger;
    }

    /// <summary>
    /// Set a value in cache with tags
    /// </summary>
    [HttpPost("set")]
    public async Task<IActionResult> SetCache([FromBody] SetCacheRequest request)
    {
        await _cacheService.SetAsync(
            request.Key, 
            request.Value, 
            request.Tags, 
            request.ExpirationMinutes.HasValue ? TimeSpan.FromMinutes(request.ExpirationMinutes.Value) : null
        );

        return Ok(new { 
            message = "Value cached successfully", 
            key = request.Key,
            tags = request.Tags,
            expiration = request.ExpirationMinutes.HasValue ? $"{request.ExpirationMinutes} minutes" : "No expiration"
        });
    }

    /// <summary>
    /// Get a value by key
    /// </summary>
    [HttpGet("{key}")]
    public async Task<IActionResult> GetByKey(string key)
    {
        var value = await _cacheService.GetAsync<object>(key);

        if (value == null)
        {
            return NotFound(new { message = $"No value found for key: {key}" });
        }

        return Ok(new { key, value });
    }

    /// <summary>
    /// Get all values by tag
    /// </summary>
    [HttpGet("tag/{tag}")]
    public async Task<IActionResult> GetByTag(string tag)
    {
        var values = await _cacheService.GetByTagAsync<object>(tag);

        return Ok(new { 
            tag, 
            count = values.Count,
            items = values
        });
    }

    /// <summary>
    /// Remove a specific key from cache
    /// </summary>
    [HttpDelete("{key}")]
    public async Task<IActionResult> RemoveByKey(string key)
    {
        await _cacheService.RemoveAsync(key);
        return Ok(new { message = $"Key removed: {key}" });
    }

    /// <summary>
    /// Remove all values with a specific tag
    /// </summary>
    [HttpDelete("tag/{tag}")]
    public async Task<IActionResult> RemoveByTag(string tag)
    {
        await _cacheService.RemoveByTagAsync(tag);
        return Ok(new { message = $"All items with tag '{tag}' removed" });
    }

    /// <summary>
    /// Get all cached items
    /// </summary>
    [HttpGet("all")]
    public async Task<IActionResult> GetAll()
    {
        var allItems = await _cacheService.GetAllAsync();
        return Ok(new { 
            count = allItems.Count,
            items = allItems
        });
    }

    /// <summary>
    /// Demo: Create sample data with various tags
    /// </summary>
    [HttpPost("demo")]
    public async Task<IActionResult> CreateDemoData()
    {
        // Users data
        await _cacheService.SetAsync("user:1", new { Id = 1, Name = "John Doe", Role = "Admin" }, 
            new[] { "users", "admin" }, TimeSpan.FromMinutes(10));
        
        await _cacheService.SetAsync("user:2", new { Id = 2, Name = "Jane Smith", Role = "User" }, 
            new[] { "users", "active" }, TimeSpan.FromMinutes(10));
        
        await _cacheService.SetAsync("user:3", new { Id = 3, Name = "Bob Johnson", Role = "User" }, 
            new[] { "users", "active" }, TimeSpan.FromMinutes(10));

        // Products data
        await _cacheService.SetAsync("product:1", new { Id = 1, Name = "Laptop", Category = "Electronics", Price = 999.99 }, 
            new[] { "products", "electronics" }, TimeSpan.FromMinutes(10));
        
        await _cacheService.SetAsync("product:2", new { Id = 2, Name = "Mouse", Category = "Electronics", Price = 29.99 }, 
            new[] { "products", "electronics", "accessories" }, TimeSpan.FromMinutes(10));
        
        await _cacheService.SetAsync("product:3", new { Id = 3, Name = "Desk", Category = "Furniture", Price = 299.99 }, 
            new[] { "products", "furniture" }, TimeSpan.FromMinutes(10));

        // Settings data
        await _cacheService.SetAsync("setting:theme", new { Theme = "Dark", FontSize = 14 }, 
            new[] { "settings", "ui" }, TimeSpan.FromMinutes(10));
        
        await _cacheService.SetAsync("setting:language", new { Language = "en-US", Timezone = "UTC" }, 
            new[] { "settings", "localization" }, TimeSpan.FromMinutes(10));

        return Ok(new { 
            message = "Demo data created successfully",
            summary = new {
                users = 3,
                products = 3,
                settings = 2,
                totalItems = 8,
                tags = new[] { "users", "admin", "active", "products", "electronics", "accessories", "furniture", "settings", "ui", "localization" }
            }
        });
    }
}

public class SetCacheRequest
{
    public string Key { get; set; } = string.Empty;
    public object Value { get; set; } = new();
    public string[] Tags { get; set; } = Array.Empty<string>();
    public int? ExpirationMinutes { get; set; }
}
