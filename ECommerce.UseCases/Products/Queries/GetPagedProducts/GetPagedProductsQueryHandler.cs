using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Products.Dtos;
using ECommerce.UseCases.Products.Specifications;
using MediatR;

namespace ECommerce.UseCases.Products.Queries.GetPagedProducts
{
    public sealed class GetPagedProductsQueryHandler(IReadRepository<Product> repository) : IRequestHandler<GetPagedProductsQuery,Result<PagedResult<GetAllProductsResponse>>>
    {
        public async Task<Result<PagedResult<GetAllProductsResponse>>> Handle(GetPagedProductsQuery request, CancellationToken cancellationToken)
        {
            var countSpec = new ProductPagedSpecification(
                request.Search,
                request.BrandId,
                request.TypeId);

            var ListSpec = new ProductPagedSpecification(
                request.Search,
                request.BrandId,
                request.TypeId,
                request.SortBy,
                request.SortDescending,
                request.PageNumber,
                request.PageSize);

            var totalCount = await repository.CountAsync(countSpec, cancellationToken);
        
            var items = await repository.ListAsync(ListSpec, cancellationToken);

            return Result<PagedResult<GetAllProductsResponse>>.Success(new PagedResult<GetAllProductsResponse>(items, totalCount));

        }
    }
}
    