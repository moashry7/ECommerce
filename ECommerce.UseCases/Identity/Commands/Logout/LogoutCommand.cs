using ECommerce.Domain.Shared;
using MediatR;

namespace ECommerce.UseCases.Identity.Commands.Logout;

public sealed record LogoutCommand(string RefreshToken) : IRequest<Result<string>>;
