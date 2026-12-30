using ECommerce.Domain.Shared;
using MediatR;


namespace ECommerce.UseCases.Types.Commands.DeleteType
{
    public sealed record DeleteTypeCommand(Guid Id) : IRequest<Result>;
}
