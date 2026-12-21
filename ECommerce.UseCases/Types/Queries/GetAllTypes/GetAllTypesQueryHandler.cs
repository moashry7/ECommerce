using ECommerce.Domain.Entities;
using ECommerce.Domain.Repositories;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Types.Dtos;
using ECommerce.UseCases.Types.Specifications;
using MediatR;

namespace ECommerce.UseCases.Types.Queries.GetAllTypes
{
    public sealed class GetAllTypesQueryHandler(
        IReadRepository<ProductType> repository)
        : IRequestHandler<GetAllTypesQuery, Result<IReadOnlyList<GetAllTypesResponse>>>
    {
        public async Task<Result<IReadOnlyList<GetAllTypesResponse>>> Handle(
            GetAllTypesQuery request,
            CancellationToken ct)
        {
            var types = await repository.ListAsync(new TypesListSpecification(), ct);

            return Result<IReadOnlyList<GetAllTypesResponse>>.Success(types);
        }
    
    }
}
