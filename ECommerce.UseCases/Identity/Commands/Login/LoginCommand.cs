using ECommerce.Domain.Shared;
using ECommerce.UseCases.Identity.Dtos;
using MediatR;

namespace ECommerce.UseCases.Identity.Commands.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<Result<AuthResponse>>;
