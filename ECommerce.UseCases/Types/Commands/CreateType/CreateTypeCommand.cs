using ECommerce.Domain.Shared;
using MediatR;


namespace ECommerce.UseCases.Types.Commands.CreateType
{
    public sealed record CreateTypeCommand(Guid Id, string Name)
        : IRequest<Result<Guid>>;
}
