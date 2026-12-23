using ECommerce.Domain.Shared;
using ECommerce.UseCases.Common.Interfaces;
using ECommerce.UseCases.Identity.Dtos;
using MediatR;

namespace ECommerce.UseCases.Identity.Commands.Login;

public sealed class LoginCommandHandler(
    IIdentityService identity,
    IJwtTokenGenerator jwt,
    IRefreshTokenService refreshTokens)
    : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(LoginCommand command, CancellationToken ct)
    {
        var user = await identity.ValidateCredentialsAsync(command.Email, command.Password, ct);
        if (user.IsFailure)
            return Result<AuthResponse>.Failure(user.Error);

        var roles = await identity.GetRolesAsync(user.Value.UserId, ct);
        var access = jwt.GenerateToken(user.Value.UserId, user.Value.Email, user.Value.DisplayName, roles);
        var refresh = await refreshTokens.IssueAsync(user.Value.UserId, ct);

        return new AuthResponse(access.Token, access.ExpiresAtUtc, refresh.Token, refresh.ExpiresAtUtc);
    }
}
