using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.UseCases.Brands.Commands.UpdateBrand
{
    public sealed record UpdateBrandCommand(Guid Id, string Name) : IRequest<Result>;
    
}
