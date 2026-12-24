using ECommerce.Domain.Errors;
using ECommerce.Domain.Shared;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ECommerce.API.Extensions;

public static class BuyerIdExtensions
{
    public const string HeaderName = "X-Buyer-Id";

    public static Result<Guid> GetBuyerId(this ControllerBase controller)
    {
        // A signed-in user's basket comes from the token, never from the header.
        var userId = controller.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(userId, out var signedInId))
            return signedInId;

        if (!controller.Request.Headers.TryGetValue(HeaderName, out var headerValue))
            return Result<Guid>.Failure(BasketErrors.GuestBuyerIdRequired);

        if (!Guid.TryParse(headerValue, out var buyerId) || buyerId == Guid.Empty)
            return Result<Guid>.Failure(BasketErrors.InvalidBuyerId);

        return buyerId;
    }
}