using ECommerce.Domain.Entities;
using ECommerce.Infrastructure.Persistence.DbContexts;
using ECommerce.Infrastructure.Persistence.Seeding.Data.Models;

namespace ECommerce.Infrastructure.Persistence.Seeding
{
    public class ProductSeeder(StoreDbContext dbContext) : IDataSeeder
    {
        // After Brands (1), Types (2) and DeliveryMethods (3)
        public int Order => 4;

        public Task SeedAsync(CancellationToken ct = default)
            => JsonSeeder.SeedIfEmpty<Product, ProductSeedModel>
            (dbContext.Products, "products.json", Map, ct);

        private static Product Map(ProductSeedModel model)
        {
            var result = Product.Create(
                model.Name,
                model.Description,
                model.PictureUrl,
                model.Price,
                model.ProductBrandId,
                model.ProductTypeId);

            if (result.IsFailure)
                throw new InvalidOperationException(
                    $"Invalid product seed data '{model.Name}': {result.Error!.Code}");

            return result.Value!;
        }
    }
}