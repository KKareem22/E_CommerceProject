using E_CommerceProject.Domain.Common;
using E_CommerceProject.Domain.Contracts;
using E_CommerceProject.Domain.Entites.Products;
using E_CommerceProject.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Text.Json;

namespace E_CommerceProject.Infrastructure.DataSeeding
{
    internal class CatalogDataSeeder(StoreDbContext dbContext, ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedDataAsync(CancellationToken ct = default)
        {
            try
            {
                var penddingMigration = await dbContext.Database.GetAppliedMigrationsAsync(ct);
                if (penddingMigration.Any())
                    await dbContext.Database.MigrateAsync(ct);

                //Seeding
                //C:\Users\Dell\source\repos\E_Commerce\E_Commerce.API\bin\Debug\net8.0\DataSeed
                var rootPath = Path.Combine(AppContext.BaseDirectory, "DataSeed");
                await SeedIfEmpty<ProductBrand, int>(rootPath, "brands.json", ct);
                await SeedIfEmpty<ProductType, int>(rootPath, "types.json", ct);
                await SeedIfEmpty<Product, int>(rootPath, "products.json", ct);
                var result = await dbContext.SaveChangesAsync(ct);
                if (result > 0)
                    logger.LogInformation($"{result} added .");
                else
                    logger.LogInformation($"DataBase Already Seeded");
            }
            catch
            {

            }


        }
        private async Task SeedIfEmpty<T, TKey>(string rootPath, string fileName, CancellationToken ct) where T : BaseEntity<TKey>
        {
            if (await dbContext.Set<T>().AnyAsync())
            {
                logger.LogInformation("Table Already Has Data.");
                return;
            }
            var filePath = Path.Combine(rootPath, fileName);
            if (!File.Exists(filePath))
            {
                logger.LogWarning($"File {fileName} Not Found.");
                return;
            }
            using var fileStream = File.OpenRead(filePath);
            var option = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            var items = await JsonSerializer.DeserializeAsync<List<T>>(fileStream, option, ct);
            if (items?.Any() ?? false)
                dbContext.Set<T>().AddRange(items);
        }
    }
}
