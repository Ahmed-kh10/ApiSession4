using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Data;
using Microsoft.EntityFrameworkCore;

namespace E_Commerce.Infrastructure.Repositories
{
    internal class GenericRepository<TEntity, TKey>(StoreDbContext dbcontext) : IGenericrepository<TEntity, TKey> where TEntity : BaseEntity<TKey>
    {
        public void Add(TEntity entity) => dbcontext.Set<TEntity>().Add(entity);


        public void Delete(TEntity entity) => dbcontext.Set<TEntity>().Remove(entity);

        public async Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default)
            => await dbcontext.Set<TEntity>().ToListAsync(ct);

        public async Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default) 
            => await dbcontext.Set<TEntity>().FindAsync(id , ct);

        public void Update(TEntity entity) => dbcontext.Set<TEntity>().Update(entity);
        
    }
}
