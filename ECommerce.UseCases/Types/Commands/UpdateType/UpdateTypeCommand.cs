using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.UseCases.Types.Commands.UpdateType
{
    public sealed record UpdateTypeCommand(Guid Id, string Name)
        : IRequest<Result>;
    
}
