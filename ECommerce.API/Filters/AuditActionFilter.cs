using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Claims;

namespace ECommerce.API.Filters;

public class AuditActionFilter(ILogger<AuditActionFilter> logger) : IAsyncAlwaysRunResultFilter
{
    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        await next();

        logger.LogInformation(
            "User {UserId} executed {ActionName} With Status Code {StatusCode}",
            context.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier),
            context.ActionDescriptor.DisplayName,
            context.HttpContext.Response.StatusCode);
    }
}