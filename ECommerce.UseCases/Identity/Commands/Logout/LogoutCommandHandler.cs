using ECommerce.Domain.Shared;
using ECommerce.UseCases.Common.Interfaces;
using MediatR;

namespace ECommerce.UseCases.Identity.Commands.Logout;

public sealed class LogoutCommandHandler(
    IRefreshTokenService refreshTokens)
    : IRequestHandler<LogoutCommand, Result<string>>
{
    public async Task<Result<string>> Handle(LogoutCommand command, CancellationToken ct)
    {
        var result = await refreshTokens.RevokeAsync(command.RefreshToken, ct);
        if (result.IsFailure)
            return Result<string>.Failure(result.Error);

        return "Logged out.";
    }
}
