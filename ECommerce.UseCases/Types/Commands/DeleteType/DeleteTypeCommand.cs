using ECommerce.Domain.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Types.Commands.DeleteType
{
    public sealed record DeleteTypeCommand(Guid Id) : IRequest<Result>;
}
