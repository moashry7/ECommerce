using ECommerce.Domain.Shared;
using MediatR;

public sealed record ConfirmEmailCommand(string Email, string Code, string Password) : IRequest<Result<string>>;