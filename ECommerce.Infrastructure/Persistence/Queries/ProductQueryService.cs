using ECommerce.Infrastructure.Persistence.DbContexts;
using ECommerce.UseCases.Products;
using ECommerce.UseCases.Products.Dtos;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Infrastructure.Persistence.Queries
{
    internal class ProductQueryService(StoreDbContext dbContext) : IProductQueryService
    {
        public async Task<IReadOnlyList<GetAllProductsResponse>> GetAllProductsAsync(CancellationToken cancellationToken = default)
        {
            return await dbContext.Products
                .AsNoTracking()
                .ProjectToType<GetAllProductsResponse>()
                .ToListAsync(cancellationToken);

        }

        public async Task<GetProductByIdResponse?> GetByIdProductAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await dbContext.Products
               .AsNoTracking()
              .Where(product => product.Id == id)
              .ProjectToType<GetProductByIdResponse>()
               .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
