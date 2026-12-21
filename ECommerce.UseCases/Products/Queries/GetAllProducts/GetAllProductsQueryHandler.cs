using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Products.Dtos;
using ECommerce.UseCases.Products.Specifications;
using MediatR;

namespace ECommerce.UseCases.Products.Queries.GetAllProducts
{
    public sealed class GetAllProductsQueryHandler(
    IReadRepository<Product> repository)
    : IRequestHandler<GetAllProductsQuery, Result<IReadOnlyList<GetAllProductsResponse>>>
    {
        public async Task<Result<IReadOnlyList<GetAllProductsResponse>>> Handle(
            GetAllProductsQuery query, CancellationToken ct)
        {
            var products = await repository.ListAsync(new ProductsListSpecification(), ct);

            return Result<IReadOnlyList<GetAllProductsResponse>>.Success(products);
        }
    }
}
