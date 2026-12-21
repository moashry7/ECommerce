using ECommerce.Domain.Shared;
using ECommerce.UseCases.Basket.Dtos;
using MediatR;

namespace ECommerce.UseCases.Basket.Commands.AddBasketItem;

public sealed record AddBasketItemCommand(Guid BuyerId, Guid ProductId, int Quantity)
    : IRequest<Result<GetBasketResponse>>;