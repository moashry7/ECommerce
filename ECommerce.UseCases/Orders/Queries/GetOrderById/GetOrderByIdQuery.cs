using ECommerce.Domain.Shared;
using MediatR;
using ECommerce.UseCases.Orders.Dtos;

namespace ECommerce.UseCases.Orders.Queries.GetOrderById;

public sealed record GetOrderByIdQuery(Guid OrderId) : IRequest<Result<OrderResponse>>;
