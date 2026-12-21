using ECommerce.Domain.Shared;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Types.Commands.CreateType
{
    public sealed record CreateTypeCommand(Guid Id, string Name)
        : IRequest<Result<Guid>>;
}
