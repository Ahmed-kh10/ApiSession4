using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Data;

namespace E_Commerce.Infrastructure.Repositories
{
    internal class UnitOfWork(StoreDbContext dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> repositories = [];
        public IGenericrepository<TEntity, TKey> GeteRpository<TEntity, TKey>() where TEntity : BaseEntity<TKey>
        {
            var typeName = typeof(TEntity).Name;
            if (repositories.TryGetValue(typeName, out object? value))
                return (IGenericrepository<TEntity, TKey>)value;
            else
            {
                var repository = new GenericRepository<TEntity, TKey>(dbContext);
                repositories[typeName] = repository;
                return repository;
            }
        }

        public async Task<int> SaveChangesAsync(CancellationToken ct = default) 
            => await dbContext.SaveChangesAsync(ct);
    }
}
