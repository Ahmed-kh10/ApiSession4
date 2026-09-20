using E_Commerce.Application.Common;
using E_Commerce.Domain.Entities.Products;

namespace E_Commerce.Application.Specifications
{
    internal class ProductWithTypeAndBrandSpec : BaseSpecifications<Product, int>
    {
        public ProductWithTypeAndBrandSpec(ProductQueryParams queryParams) 
            : base(p => (queryParams.BrandId == null || p.BrandId == queryParams.BrandId) 
            && (queryParams.TypeId == null || p.TypeId == queryParams.TypeId)
            && (string.IsNullOrWhiteSpace(queryParams.SearchValue) || p.Name.ToLower().Contains(queryParams.SearchValue.ToLower() )))
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);

            switch (queryParams.Sort)
            {
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;

                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;

                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name); 
                    break;

                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(p => p.Name);
                    break;

                default:
                    AddOrderBy(p => p.Id);
                    break;
            }   
            ApplyPagination(queryParams.PageSize, queryParams.PageIndex);
        }
        public ProductWithTypeAndBrandSpec(int id) : base(x => x.Id == id) 
        {
            AddInclude(p => p.ProductType);
            AddInclude(p => p.ProductBrand);
        }
    }
}
