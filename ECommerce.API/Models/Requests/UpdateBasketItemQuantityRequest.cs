using ECommerce.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.API.Models.Requests;

public sealed class UpdateBasketItemQuantityRequest
{
    [Range(BasketItem.MinQuantity, BasketItem.MaxQuantity)]
    public required int Quantity { get; init; }
}