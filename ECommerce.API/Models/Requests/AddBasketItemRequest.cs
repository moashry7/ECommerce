using ECommerce.Domain.Entities;
using System.ComponentModel.DataAnnotations;

public sealed class AddBasketItemRequest
{
    public required Guid ProductId { get; init; }

    [Range(BasketItem.MinQuantity, BasketItem.MaxQuantity)]
    public required int Quantity { get; init; }
}