namespace E_Commerce.Domain.Contracts
{
    public interface ICacheRepository
    {
        Task<string?> GetAsync(string Cachekey , CancellationToken ct = default);
        Task RemoveByPatternAsync(string pattern, CancellationToken ct = default);
        Task SetAsync(string Cachekey, string CacheValue, TimeSpan? timeToLive = default, CancellationToken ct = default);
    }
}
