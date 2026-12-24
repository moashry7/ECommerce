using ECommerce.UseCases.Orders.Commands.HandleStripeWebhook;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.API.Controllers;

public class PaymentsController(ISender sender) : ApiControllerBase
{
    // Stripe calls this; the signature header is what authenticates it.
    [AllowAnonymous]
    [DisableRateLimiting]
    [HttpPost("webhook")]
    public async Task<IActionResult> Webhook(CancellationToken ct)
    {
        using var reader = new StreamReader(Request.Body);
        var json = await reader.ReadToEndAsync(ct);
        var signature = Request.Headers["Stripe-Signature"].ToString();

        var result = await sender.Send(new HandleStripeWebhookCommand(json, signature), ct);

        return result.IsFailure ? BadRequest() : Ok();
    }
}
