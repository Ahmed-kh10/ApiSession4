using E_Commerce.Domain.Common;

namespace E_Commerce.Domain.Contracts
{
    public interface IUnitOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken ct = default);

        IGenericrepository<TEntity , TKey> GeteRpository <TEntity , TKey>() where TEntity : BaseEntity<TKey>;
    }
}
