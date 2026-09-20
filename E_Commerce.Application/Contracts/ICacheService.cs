namespace E_Commerce.Application.Contracts
{
    public interface ICacheService
    {
        Task<string?> GetDataAsync(string Cachekey, CancellationToken ct = default);
        Task SetDataAsync(string Cachekey, object CacheValue, TimeSpan? timeToLive = default, CancellationToken ct = default);
        Task InvalidateCacheAsync(string pattern, CancellationToken ct = default);
    }
}
