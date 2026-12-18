using ECommerce.Domain.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.UseCases.Products.Commands.DeleteProduct
{
    public sealed record DeleteProductCommand(Guid Id)
        : IRequest<Result>;
}
