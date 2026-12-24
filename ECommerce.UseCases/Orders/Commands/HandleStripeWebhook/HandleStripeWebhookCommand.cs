using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.UseCases.Orders.Commands.HandleStripeWebhook;

public sealed record HandleStripeWebhookCommand(
    string Payload,
    string Signature) : IRequest<Result>;
