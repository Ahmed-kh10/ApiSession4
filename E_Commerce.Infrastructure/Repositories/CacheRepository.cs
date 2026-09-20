using E_Commerce.Domain.Contracts;
using StackExchange.Redis;

namespace E_Commerce.Domain
{
    internal class CacheRepository : ICacheRepository
    {
        private readonly IDatabase _database;
        private readonly IConnectionMultiplexer _connectionMultiplexer;

        public CacheRepository(IConnectionMultiplexer connection)
        {
            _database = connection.GetDatabase();
            _connectionMultiplexer = connection;
        }

        public async Task<string?> GetAsync(
            string Cachekey,
            CancellationToken ct = default)
        {
            var Value = await _database.StringGetAsync(Cachekey);
            return Value.IsNullOrEmpty ? null : Value.ToString();
        }

        public async Task SetAsync(
            string Cachekey,
            string CacheValue,
            TimeSpan? timeToLive = null,
            CancellationToken ct = default)
        {
            await _database.StringSetAsync(
                Cachekey,
                CacheValue,
                timeToLive ?? TimeSpan.FromDays(2));
        }

        public async Task RemoveByPatternAsync(
            string pattern,
            CancellationToken ct = default)
        {
            var server = _connectionMultiplexer.GetServer(
                _connectionMultiplexer.GetEndPoints().First());

            var keys = server.Keys(
                pattern: $"*{pattern}*").ToArray();

            if (keys.Length > 0)
            {
                await _database.KeyDeleteAsync(keys);
            }
        }
    }
}