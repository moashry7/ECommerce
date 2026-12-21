using ECommerce.Domain.Shared;
using ECommerce.UseCases.Basket.Dtos;
using MediatR;

namespace ECommerce.UseCases.Basket.Commands;

public sealed record RemoveBasketItemCommand(Guid BuyerId, Guid ProductId)
    : IRequest<Result<GetBasketResponse>>;