using ECommerce.Domain.Shared;
using ECommerce.UseCases.Types.Dtos;
using MediatR;
namespace ECommerce.UseCases.Types.Queries.GetAllTypes
{ 
public sealed record GetAllTypesQuery 
        : IRequest<Result<IReadOnlyList<GetAllTypesResponse>>>;

}


