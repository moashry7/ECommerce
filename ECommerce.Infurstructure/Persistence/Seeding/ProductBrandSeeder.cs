using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence.DbContexts;
using ECommerce.Infrastructure.Persistence.Seeding.Data.Models;

namespace ECommerce.Infrastructure.Persistence.Seeding
{

    public class ProductBrandSeeder(StoreDbContext dbContext) : IDataSeeder
    {
        public int Order => 1;

        public Task SeedAsync(CancellationToken ct = default)
            => JsonSeeder.SeedIfEmpty<ProductBrand, ProductBrandSeedModel>
            (dbContext.Brands, "productBrands.json", Map, ct);

        private static ProductBrand Map(ProductBrandSeedModel model)
        {
            var result = ProductBrand.Create(model.Id, model.Name);

            if (result.IsFailure)
                throw new InvalidOperationException(
                    $"Invalid brand seed data '{model.Id}': {result.Error!.Code}");

            return result.Value!;
        }
    }
}