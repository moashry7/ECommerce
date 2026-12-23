using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.UseCases.Identity.Commands.Register;

public sealed record RegisterCommand(string Email, string Password, string? DisplayName) : IRequest<Result<string>>;
