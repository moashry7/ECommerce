using ECommerce.Domain.Shared;
using ECommerce.UseCases.Identity.Dtos;
using MediatR;

namespace ECommerce.UseCases.Identity.Commands.UpdateUserProfile;

public sealed record UpdateUserProfileCommand(string? DisplayName)
    : IRequest<Result<UserProfileResponse>>;
