using ECommerce.Domain.Shared;
using ECommerce.UseCases.Common.Interfaces;
using MediatR;
using ECommerce.Domain.Errors;

namespace ECommerce.UseCases.Identity.Commands.ConfirmEmail;

public sealed class ConfirmEmailCommandHandler(
    IIdentityService identity,
    IEmailVerificationCodeStore codes)
    : IRequestHandler<ConfirmEmailCommand, Result<string>>
{
    public async Task<Result<string>> Handle(ConfirmEmailCommand command, CancellationToken ct)
    {
        if (!await codes.ValidateAndConsumeAsync(command.Email, command.Code, ct))
            return Result<string>.Failure(IdentityErrors.InvalidVerificationCode);

        var result = await identity.ConfirmEmailAsync(command.Email, ct);
        if (result.IsFailure)
            return Result<string>.Failure(result.Error);

        return "Email confirmed. You can log in now.";
    }
}
