using ECommerce.Domain.Shared;
using MediatR;
using ECommerce.UseCases.Orders.Dtos;

namespace ECommerce.UseCases.Orders.Commands.CreateOrderPayment;

public sealed record CreateOrderPaymentCommand(Guid OrderId)
    : IRequest<Result<PaymentClientSecretResponse>>;
