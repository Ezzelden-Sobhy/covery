using Application.Service.Interface.Cache;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Service.Implementation.Cache;

public class MemoryCacheService(IMemoryCache cache) : ICacheService
{
    public Task<T?> GetAsync<T>(string key)
    {
        return Task.FromResult(cache.TryGetValue(key, out T? value) ? value : default);
    }

    public Task SetAsync<T>(string key, T? value, TimeSpan? expiry = null)
    {
        var opts = new MemoryCacheEntryOptions();
        if (expiry.HasValue)
            opts.SetAbsoluteExpiration(expiry.Value);

        if (value == null)
            return Task.CompletedTask;
        
        cache.Set(key, value, opts);
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string key)
    {
        cache.Remove(key);
        return Task.CompletedTask;
    }

    public void ClearMemoryCache()
    {
        try
        {
            if (cache is MemoryCache memoryCache)
            {
                memoryCache.Clear(); // Evicts all entries
            }
        }
        catch (Exception ex)
        {
        }
    }
    public Task<bool> ExistsAsync(string key)
    {
        return Task.FromResult(cache.TryGetValue(key, out _));
    }
}