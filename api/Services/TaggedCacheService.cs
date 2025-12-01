using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;

namespace api.Services;

public class TaggedCacheService : ITaggedCacheService
{
    private readonly IDistributedCache _cache;
    private readonly ILogger<TaggedCacheService> _logger;
    private const string TagPrefix = "tag:";
    private const string AllKeysSet = "cache:allkeys";

    public TaggedCacheService(IDistributedCache cache, ILogger<TaggedCacheService> logger)
    {
        _cache = cache;
        _logger = logger;
    }

    public async Task SetAsync<T>(string key, T value, string[] tags, TimeSpan? expiration = null)
    {
        var options = new DistributedCacheEntryOptions();
        if (expiration.HasValue)
        {
            options.AbsoluteExpirationRelativeToNow = expiration.Value;
        }

        // Store the actual value
        var serializedValue = JsonSerializer.Serialize(value);
        await _cache.SetStringAsync(key, serializedValue, options);

        // Store metadata with tags
        var metadata = new CacheMetadata
        {
            Key = key,
            Tags = tags,
            Type = typeof(T).FullName ?? typeof(T).Name
        };
        await _cache.SetStringAsync($"{key}:metadata", JsonSerializer.Serialize(metadata), options);

        // Add key to each tag's key list
        foreach (var tag in tags)
        {
            await AddKeyToTag(tag, key, options);
        }

        // Track all keys
        await AddToAllKeys(key);

        _logger.LogInformation("Cached key: {Key} with tags: {Tags}", key, string.Join(", ", tags));
    }

    public async Task<T?> GetAsync<T>(string key)
    {
        var cachedValue = await _cache.GetStringAsync(key);
        
        if (string.IsNullOrEmpty(cachedValue))
        {
            _logger.LogInformation("Cache miss for key: {Key}", key);
            return default;
        }

        _logger.LogInformation("Cache hit for key: {Key}", key);
        return JsonSerializer.Deserialize<T>(cachedValue);
    }

    public async Task<Dictionary<string, T>> GetByTagAsync<T>(string tag)
    {
        var result = new Dictionary<string, T>();
        var tagKey = $"{TagPrefix}{tag}";
        var keysJson = await _cache.GetStringAsync(tagKey);

        if (string.IsNullOrEmpty(keysJson))
        {
            _logger.LogInformation("No keys found for tag: {Tag}", tag);
            return result;
        }

        var keys = JsonSerializer.Deserialize<HashSet<string>>(keysJson) ?? new HashSet<string>();

        foreach (var key in keys)
        {
            var value = await GetAsync<T>(key);
            if (value != null)
            {
                result[key] = value;
            }
        }

        _logger.LogInformation("Found {Count} items for tag: {Tag}", result.Count, tag);
        return result;
    }

    public async Task RemoveAsync(string key)
    {
        // Get metadata to find tags
        var metadataJson = await _cache.GetStringAsync($"{key}:metadata");
        
        if (!string.IsNullOrEmpty(metadataJson))
        {
            var metadata = JsonSerializer.Deserialize<CacheMetadata>(metadataJson);
            if (metadata?.Tags != null)
            {
                // Remove key from all tags
                foreach (var tag in metadata.Tags)
                {
                    await RemoveKeyFromTag(tag, key);
                }
            }
        }

        // Remove the actual value and metadata
        await _cache.RemoveAsync(key);
        await _cache.RemoveAsync($"{key}:metadata");
        await RemoveFromAllKeys(key);

        _logger.LogInformation("Removed key: {Key}", key);
    }

    public async Task RemoveByTagAsync(string tag)
    {
        var tagKey = $"{TagPrefix}{tag}";
        var keysJson = await _cache.GetStringAsync(tagKey);

        if (string.IsNullOrEmpty(keysJson))
        {
            _logger.LogInformation("No keys found to remove for tag: {Tag}", tag);
            return;
        }

        var keys = JsonSerializer.Deserialize<HashSet<string>>(keysJson) ?? new HashSet<string>();
        var count = keys.Count;

        foreach (var key in keys.ToList())
        {
            await RemoveAsync(key);
        }

        // Remove the tag itself
        await _cache.RemoveAsync(tagKey);

        _logger.LogInformation("Removed {Count} items with tag: {Tag}", count, tag);
    }

    public async Task<Dictionary<string, object>> GetAllAsync()
    {
        var result = new Dictionary<string, object>();
        var allKeysJson = await _cache.GetStringAsync(AllKeysSet);

        if (string.IsNullOrEmpty(allKeysJson))
        {
            return result;
        }

        var keys = JsonSerializer.Deserialize<HashSet<string>>(allKeysJson) ?? new HashSet<string>();

        foreach (var key in keys)
        {
            var valueJson = await _cache.GetStringAsync(key);
            if (!string.IsNullOrEmpty(valueJson))
            {
                var metadataJson = await _cache.GetStringAsync($"{key}:metadata");
                var metadata = !string.IsNullOrEmpty(metadataJson) 
                    ? JsonSerializer.Deserialize<CacheMetadata>(metadataJson) 
                    : null;

                result[key] = new
                {
                    Value = JsonSerializer.Deserialize<object>(valueJson),
                    Tags = metadata?.Tags ?? Array.Empty<string>()
                };
            }
        }

        return result;
    }

    private async Task AddKeyToTag(string tag, string key, DistributedCacheEntryOptions options)
    {
        var tagKey = $"{TagPrefix}{tag}";
        var keysJson = await _cache.GetStringAsync(tagKey);
        var keys = string.IsNullOrEmpty(keysJson) 
            ? new HashSet<string>() 
            : JsonSerializer.Deserialize<HashSet<string>>(keysJson) ?? new HashSet<string>();

        keys.Add(key);
        await _cache.SetStringAsync(tagKey, JsonSerializer.Serialize(keys), options);
    }

    private async Task RemoveKeyFromTag(string tag, string key)
    {
        var tagKey = $"{TagPrefix}{tag}";
        var keysJson = await _cache.GetStringAsync(tagKey);
        
        if (string.IsNullOrEmpty(keysJson))
        {
            return;
        }

        var keys = JsonSerializer.Deserialize<HashSet<string>>(keysJson) ?? new HashSet<string>();
        keys.Remove(key);

        if (keys.Count > 0)
        {
            await _cache.SetStringAsync(tagKey, JsonSerializer.Serialize(keys));
        }
        else
        {
            await _cache.RemoveAsync(tagKey);
        }
    }

    private async Task AddToAllKeys(string key)
    {
        var allKeysJson = await _cache.GetStringAsync(AllKeysSet);
        var allKeys = string.IsNullOrEmpty(allKeysJson)
            ? new HashSet<string>()
            : JsonSerializer.Deserialize<HashSet<string>>(allKeysJson) ?? new HashSet<string>();

        allKeys.Add(key);
        await _cache.SetStringAsync(AllKeysSet, JsonSerializer.Serialize(allKeys));
    }

    private async Task RemoveFromAllKeys(string key)
    {
        var allKeysJson = await _cache.GetStringAsync(AllKeysSet);
        
        if (string.IsNullOrEmpty(allKeysJson))
        {
            return;
        }

        var allKeys = JsonSerializer.Deserialize<HashSet<string>>(allKeysJson) ?? new HashSet<string>();
        allKeys.Remove(key);
        await _cache.SetStringAsync(AllKeysSet, JsonSerializer.Serialize(allKeys));
    }

    private class CacheMetadata
    {
        public string Key { get; set; } = string.Empty;
        public string[] Tags { get; set; } = Array.Empty<string>();
        public string Type { get; set; } = string.Empty;
    }
}
