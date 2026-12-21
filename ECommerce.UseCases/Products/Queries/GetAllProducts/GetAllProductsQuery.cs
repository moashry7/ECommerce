using ECommerce.Domain.Shared;
using ECommerce.UseCases.Products.Dtos;
using MediatR;

namespace ECommerce.UseCases.Products.Queries.GetAllProducts
{
    public sealed record GetAllProductsQuery
      : IRequest<Result<IReadOnlyList<GetAllProductsResponse>>>;


}

