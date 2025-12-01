namespace api.Services;

public interface ITaggedCacheService
{
    Task SetAsync<T>(string key, T value, string[] tags, TimeSpan? expiration = null);
    Task<T?> GetAsync<T>(string key);
    Task<Dictionary<string, T>> GetByTagAsync<T>(string tag);
    Task RemoveAsync(string key);
    Task RemoveByTagAsync(string tag);
    Task<Dictionary<string, object>> GetAllAsync();
}
