using ECommerce.Domain.Shared;
using MediatR;
using ECommerce.UseCases.Orders.Dtos;

namespace ECommerce.UseCases.Orders.Commands.CreateOrder;

public sealed record CreateOrderCommand(
    Guid ShippingAddressId,
    Guid DeliveryMethodId) : IRequest<Result<OrderResponse>>;
