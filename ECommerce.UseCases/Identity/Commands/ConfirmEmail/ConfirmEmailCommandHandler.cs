using ECommerce.Domain.Errors;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Common.Interfaces;
using MediatR;

namespace ECommerce.UseCases.Identity.Commands.ConfirmEmail;

public sealed class ConfirmEmailCommandHandler(
    IIdentityService identity,
    IEmailVerificationCodeStore codes)
    : IRequestHandler<ConfirmEmailCommand, Result<string>>
{
    public async Task<Result<string>> Handle(ConfirmEmailCommand command, CancellationToken ct)
    {
        // The code proves the caller owns the inbox.
        if (!await codes.ValidateAndConsumeAsync(command.Email, command.Code, ct))
            return Result<string>.Failure(IdentityErrors.InvalidVerificationCode);

        // The password proves this is the account the caller registered.
        if (!await identity.CheckPasswordAsync(command.Email, command.Password))
            return Result<string>.Failure(IdentityErrors.InvalidCredentials);

        var result = await identity.ConfirmEmailAsync(command.Email, ct);
        if (result.IsFailure)
            return Result<string>.Failure(result.Error);

        return "Email confirmed. You can log in now.";
    }
}