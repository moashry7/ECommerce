using ECommerce.API.Models;
using ECommerce.UseCases.Identity.Commands.ConfirmEmail;
using ECommerce.UseCases.Identity.Commands.Login;
using ECommerce.UseCases.Identity.Commands.Logout;
using ECommerce.UseCases.Identity.Commands.RefreshToken;
using ECommerce.UseCases.Identity.Commands.Register;
using ECommerce.UseCases.Identity.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

public class AuthController(ISender sender) : ApiControllerBase
{
    [HttpPost("register")]
    public async Task<ActionResult<ApiResponse<string>>> Register(RegisterCommand command, CancellationToken ct)
        => FromResult(await sender.Send(command, ct), "Registered.");

    [HttpPost("confirm-email")]
    public async Task<ActionResult<ApiResponse<string>>> ConfirmEmail(ConfirmEmailCommand command, CancellationToken ct)
        => FromResult(await sender.Send(command, ct), "Confirmed.");

    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> Login(LoginCommand command, CancellationToken ct)
        => FromResult(await sender.Send(command, ct), "Logged in.");

    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<AuthResponse>>> RefreshToken(RefreshTokenCommand command, CancellationToken ct)
        => FromResult(await sender.Send(command, ct), "Token refreshed.");

    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse<string>>> Logout(LogoutCommand command, CancellationToken ct)
        => FromResult(await sender.Send(command, ct), "Logged out.");
}
