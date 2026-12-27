using ECommerce.Domain.Errors;
using ECommerce.Domain.Shared;
using ECommerce.UseCases.Common.Interfaces;
using MediatR;
using System.Security.Cryptography;

namespace ECommerce.UseCases.Identity.Commands.Register;

public sealed class RegisterCommandHandler(
    IIdentityService identity,
    IEmailVerificationCodeStore codes,
    IEmailSender emailSender)
    : IRequestHandler<RegisterCommand, Result<string>>
{
    public async Task<Result<string>> Handle(RegisterCommand command, CancellationToken ct)
    {
        var created = await identity.CreateUserAsync(command.Email, command.Password, command.DisplayName, ct);

        if (created.IsFailure)
        {
            if (created.Error != IdentityErrors.EmailAlreadyExists)
                return Result<string>.Failure(created.Error);

            // Fails for confirmed accounts; replaces the password for unconfirmed ones.
            var reset = await identity.ResetUnconfirmedPasswordAsync(command.Email, command.Password, ct);
            if (reset.IsFailure)
                return Result<string>.Failure(reset.Error);
        }

        var code = RandomNumberGenerator.GetInt32(100_000, 1_000_000).ToString();
        await codes.SaveAsync(command.Email, code, ct);

        var sent = await emailSender.SendAsync(command.Email, "Confirm your email", $"Your code is {code}", ct);
        if (sent.IsFailure)
            return Result<string>.Failure(sent.Error);

        return "Check your email for the verification code.";
    }
}