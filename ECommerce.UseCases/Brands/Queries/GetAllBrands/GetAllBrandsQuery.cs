using ECommerce.Domain.Shared;
using ECommerce.UseCases.Brands.Dtos;
using MediatR;

namespace ECommerce.UseCases.Brands.Queries.GetAllBrands
{
    public sealed record GetAllBrandsQuery
        : IRequest<Result<IReadOnlyList<GetAllBrandsResponse>>>;
}
