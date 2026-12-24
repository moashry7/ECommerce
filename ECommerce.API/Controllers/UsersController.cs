using ECommerce.API.Models;
using ECommerce.UseCases.Identity.Commands.AddUserAddress;
using ECommerce.UseCases.Identity.Commands.UpdateUserProfile;
using ECommerce.UseCases.Identity.Dtos;
using ECommerce.UseCases.Identity.Queries.GetCurrentUser;
using ECommerce.UseCases.Identity.Queries.GetUserAddresses;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers;

[Authorize]
public class UsersController(ISender sender) : ApiControllerBase
{
    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<UserProfileResponse>>> GetMe(CancellationToken ct)
        => FromResult(await sender.Send(new GetCurrentUserQuery(), ct), "Current user retrieved.");

    [HttpPut("me")]
    public async Task<ActionResult<ApiResponse<UserProfileResponse>>> UpdateMe(UpdateUserProfileCommand command, CancellationToken ct)
        => FromResult(await sender.Send(command, ct), "Profile updated.");

    [HttpGet("me/addresses")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<UserAddressResponse>>>> GetAddresses(CancellationToken ct)
        => FromResult(await sender.Send(new GetUserAddressesQuery(), ct), "Addresses retrieved.");

    [HttpPost("me/addresses")]
    public async Task<ActionResult<ApiResponse<UserAddressResponse>>> AddAddress(AddUserAddressCommand command, CancellationToken ct)
        => FromResult(await sender.Send(command, ct), "Address added.");
}
