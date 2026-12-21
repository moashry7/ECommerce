namespace ECommerce.API.Requests;

public sealed record AddBasketItemRequest(Guid ProductId, int Quantity);