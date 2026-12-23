using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.UseCases.Identity.Commands.ConfirmEmail;

public sealed record ConfirmEmailCommand(string Email, string Code) : IRequest<Result<string>>;
