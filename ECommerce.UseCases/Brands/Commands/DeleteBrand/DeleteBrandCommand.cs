using ECommerce.Domain.Shared;
using MediatR;


namespace ECommerce.UseCases.Brands.Commands.DeleteBrand
{
    public sealed record DeleteBrandCommand(Guid Id)
        : IRequest<Result>;
    
}
