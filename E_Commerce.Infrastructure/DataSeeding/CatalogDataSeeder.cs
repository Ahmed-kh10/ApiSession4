using E_Commerce.Domain.Common;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Data;
using E_Commerce.Domain.Entities.Orders;
using E_Commerce.Domain.Entities.Products;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace E_Commerce.Infrastructure.DataSeeding
{
    internal class CatalogDataSeeder(StoreDbContext dbContext , ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var PendingMigrations = await dbContext.Database.GetAppliedMigrationsAsync(ct); // بتت check ان الداتا بيز اتعملها migration ولا لأ
                if (PendingMigrations.Any())
                    await dbContext.Database.MigrateAsync(ct); // لو مفيش مايجريشن يعمل مايجريشن

                // "C:\C#-Assignment\E_Commerce\E_Commerce.API\bin\Debug\net8.0\DataSeed\products.json"

                var seedRoot = Path.Combine(AppContext.BaseDirectory, "DataSeed");

                await SeedIfEmptyAsync<ProductBrand , int>(seedRoot, "brands.json", ct);
                await SeedIfEmptyAsync<ProductType, int>(seedRoot, "types.json", ct);
                await SeedIfEmptyAsync<Product, int>(seedRoot, "products.json", ct);
                await SeedIfEmptyAsync<DeliveryMethod, int>(seedRoot, "delivery.json", ct);

                int result =  await dbContext.SaveChangesAsync(ct);

                if(result > 0)
                {
                    logger.LogInformation($"{result} records seeded successfully.");
                }
                else
                {
                    logger.LogInformation("No data was seeded");
                }
            }
            catch
            {

            }
        }

        private async Task SeedIfEmptyAsync<T, TKey>(string rootPath, string fileName, CancellationToken ct) where T : BaseEntity<TKey>
        {
            if (await dbContext.Set<T>().AnyAsync())
            {
                logger.LogInformation("Data already exists for {EntityType}, skipping seeding.", typeof(T).Name);
                return;
            }
            var filePath = Path.Combine(rootPath, fileName);

            if (!File.Exists(filePath))
            {
                logger.LogWarning("Data file not found: {FilePath}", filePath);
                return;
            }

            using var fileStream = File.OpenRead(filePath);
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream , options , ct);
            if (items?.Any() ?? false)
            {
                dbContext.Set<T>().AddRange(items);
            } 
        }
    
    }
}
