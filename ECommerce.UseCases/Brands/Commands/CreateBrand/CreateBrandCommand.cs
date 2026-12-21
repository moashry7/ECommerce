using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.UseCases.Brands.Commands.CreateBrand
{
    public sealed record CreateBrandCommand(Guid Id, string Name)
        : IRequest<Result<Guid>>;
}
