using ECommerce.Domain.Shared;
using ECommerce.UseCases.Basket.Dtos;
using MediatR;

namespace ECommerce.UseCases.Basket.Commands;

public sealed record MergeBasketCommand(Guid BuyerId, Guid AnonymousBuyerId)
    : IRequest<Result<GetBasketResponse>>;