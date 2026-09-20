using E_Commerce.Application.Contracts;
using E_Commerce.Domain.Contracts;
using System.Text.Json;

namespace E_Commerce.Application.Services
{
    internal class CacheService : ICacheService
    {
        private readonly ICacheRepository _cacheRepository;

        public CacheService(ICacheRepository cacheRepository)
        {
            _cacheRepository = cacheRepository;
        }
        public async Task<string?> GetDataAsync(string Cachekey, CancellationToken ct = default)
            => await _cacheRepository.GetAsync(Cachekey, ct);
            
        public async Task SetDataAsync(string Cachekey, object CacheValue, TimeSpan? timeToLive = null, CancellationToken ct = default)
        {
            var jsonValue = JsonSerializer.Serialize(CacheValue , new JsonSerializerOptions()
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            });
            await _cacheRepository.SetAsync(Cachekey, jsonValue, timeToLive, ct);
        }
        public async Task InvalidateCacheAsync(string pattern, CancellationToken ct = default)
    => await _cacheRepository.RemoveByPatternAsync(pattern, ct);
    }
}
