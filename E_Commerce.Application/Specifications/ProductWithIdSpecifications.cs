using E_Commerce.Domain.Entities.Products;
using System.Linq.Expressions;

namespace E_Commerce.Application.Specifications
{
    internal class ProductWithIdSpecifications : BaseSpecifications<Product, int>
    {
        public ProductWithIdSpecifications(HashSet<int> productIds) : base(p => productIds.Contains(p.Id))
        {
            
        }
    }
}
