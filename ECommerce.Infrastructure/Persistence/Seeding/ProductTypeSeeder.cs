using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence.DbContexts;
using ECommerce.Infrastructure.Persistence.Seeding.Data.Models;

namespace ECommerce.Infrastructure.Persistence.Seeding
{

    public class ProductTypeSeeder(StoreDbContext dbContext) : IDataSeeder
    {
        public int Order => 2;

        public Task SeedAsync(CancellationToken ct = default)
            => JsonSeeder.SeedIfEmpty<ProductType, ProductTypeSeedModel>
            (dbContext.Types, "productTypes.json", Map, ct);

        private static ProductType Map(ProductTypeSeedModel model)
        {
            var result = ProductType.Create(model.Id, model.Name);

            if (result.IsFailure)
                throw new InvalidOperationException(
                    $"Invalid type seed data '{model.Id}': {result.Error!.Code}");

            return result.Value!;
        }
    }
}
