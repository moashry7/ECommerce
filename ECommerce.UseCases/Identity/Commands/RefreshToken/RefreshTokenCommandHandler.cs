using ECommerce.Domain.Shared;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Identity.Dtos;
using MediatR;

namespace ECommerce.UseCases.Identity.Commands.RefreshToken;

public sealed class RefreshTokenCommandHandler(
    IIdentityService identity,
    IJwtTokenGenerator jwt,
    IRefreshTokenService refreshTokens)
    : IRequestHandler<RefreshTokenCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(RefreshTokenCommand command, CancellationToken ct)
    {
        var rotated = await refreshTokens.RotateAsync(command.RefreshToken, ct);
        if (rotated.IsFailure)
            return Result<AuthResponse>.Failure(rotated.Error);

        var user = await identity.GetUserByIdAsync(rotated.Value.UserId, ct);
        if (user.IsFailure)
            return Result<AuthResponse>.Failure(user.Error);

        var roles = await identity.GetRolesAsync(user.Value.UserId, ct);
        var access = jwt.GenerateToken(user.Value.UserId, user.Value.Email, user.Value.DisplayName, roles);

        return new AuthResponse(access.Token, access.ExpiresAtUtc, rotated.Value.Token, rotated.Value.ExpiresAtUtc);
    }
}
