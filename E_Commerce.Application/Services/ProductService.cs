using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Products;
using E_Commerce.Application.Specifications;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Products;

namespace E_Commerce.Application.Services
{
    internal class ProductService : IProductServices
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ICacheService _cacheService;


        public ProductService(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cacheService)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _cacheService = cacheService;
        }

        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(queryParams);

            var products = await _unitOfWork
                .GeteRpository<Product, int>()
                .GetAllAsync(spec, ct);

            var data = _mapper.Map<IReadOnlyList<ProductDto>>(products);
            var countSpec = new ProductCountSpecifications(queryParams);
            var countOfallProducts = await _unitOfWork.GeteRpository<Product, int>().Countasync(countSpec);
            var result = new PaginatedResult<ProductDto>(queryParams.PageIndex, queryParams.PageSize, countOfallProducts, data);

            return Result<PaginatedResult<ProductDto>>.Ok(result);
        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var spec = new ProductWithTypeAndBrandSpec(id);
            var product = await _unitOfWork
                .GeteRpository<Product, int>()
                .GetByIdAsync(spec, ct);


            if (product is null)
            {
                return Result<ProductDto>.Fail(
                    Error.NotFound(
                        "Product.NotFound",
                        $"Product with Id = {id} was not found."));
            }

            var data = _mapper.Map<ProductDto>(product);

            return Result<ProductDto>.Ok(data);
        }

        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await _unitOfWork
                .GeteRpository<ProductBrand, int>()
                .GetAllAsync(ct);

            var data = _mapper.Map<IReadOnlyList<BrandDto>>(brands);

            return Result<IReadOnlyList<BrandDto>>.Ok(data);
        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await _unitOfWork
                .GeteRpository<ProductType, int>()
                .GetAllAsync(ct);

            var data = _mapper.Map<IReadOnlyList<TypeDto>>(types);

            return Result<IReadOnlyList<TypeDto>>.Ok(data);
        }

        // ===== Admin write operations =====

        public async Task<Result<ProductDto>> CreateProductAsync(CreateProductDto dto, CancellationToken ct = default)
        {
            var product = new Product
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price,
                PictureUrl = dto.PictureUrl,
                BrandId = dto.BrandId,
                TypeId = dto.TypeId
            };

            _unitOfWork.GeteRpository<Product, int>().Add(product);
            await _unitOfWork.SaveChangesAsync(ct);

            // Invalidate the cached product listings so the new product shows up
            // immediately instead of waiting for the 90-second TTL to expire.
            await _cacheService.InvalidateCacheAsync("/api/products", ct);

            var spec = new ProductWithTypeAndBrandSpec(product.Id);
            var savedProduct = await _unitOfWork.GeteRpository<Product, int>().GetByIdAsync(spec, ct);

            var data = _mapper.Map<ProductDto>(savedProduct);
            return Result<ProductDto>.Ok(data);
        }

        public async Task<Result<ProductDto>> UpdateProductAsync(int id, UpdateProductDto dto, CancellationToken ct = default)
        {
            var repository = _unitOfWork.GeteRpository<Product, int>();
            var product = await repository.GetByIdAsync(id, ct);

            if (product is null)
            {
                return Result<ProductDto>.Fail(
                    Error.NotFound(
                        "Product.NotFound",
                        $"Product with Id = {id} was not found."));
            }

            product.Name = dto.Name;
            product.Description = dto.Description;
            product.Price = dto.Price;
            product.PictureUrl = dto.PictureUrl;
            product.BrandId = dto.ProductBrandId;
            product.TypeId = dto.ProductTypeId;

            repository.Update(product);
            await _unitOfWork.SaveChangesAsync(ct);
            await _cacheService.InvalidateCacheAsync("/api/products", ct);


            // Re-fetch with the brand/type spec so the returned DTO reflects
            // any brand/type change made above.
            var spec = new ProductWithTypeAndBrandSpec(id);
            var updatedProduct = await repository.GetByIdAsync(spec, ct);

            var data = _mapper.Map<ProductDto>(updatedProduct);
            return Result<ProductDto>.Ok(data);
        }

        public async Task<Result> DeleteProductAsync(int id, CancellationToken ct = default)
        {
            var repository = _unitOfWork.GeteRpository<Product, int>();
            var product = await repository.GetByIdAsync(id, ct);

            if (product is null)
            {
                return Result.Fail(
                    Error.NotFound(
                        "Product.NotFound",
                        $"Product with Id = {id} was not found."));
            }

            repository.Delete(product);
            await _unitOfWork.SaveChangesAsync(ct);
            await _cacheService.InvalidateCacheAsync("/api/products", ct);


            return Result.Ok();
        }
    }
}