
using ECommerce.Domain.Errors;
using ECommerce.Domain.Shared;

namespace ECommerce.Domain.Entities;

public sealed class UserAddress : BaseEntity
{
    public const int MaxNameLength = 100;
    public const int MaxPhoneLength = 32;
    public const int MaxCountryLength = 100;
    public const int MaxCityLength = 100;
    public const int MaxStreetLength = 200;
    public const int MaxPostalCodeLength = 20;

    private UserAddress()
    {
    }

    public Guid UserId { get; private set; }
    public string RecipientFirstName { get; private set; } = null!;
    public string RecipientLastName { get; private set; } = null!;
    public string PhoneNumber { get; private set; } = null!;
    public string Country { get; private set; } = null!;
    public string City { get; private set; } = null!;
    public string Street { get; private set; } = null!;
    public string PostalCode { get; private set; } = null!;
    public bool IsDefault { get; private set; }

    public static Result<UserAddress> Create(
        Guid id,
        Guid userId,
        string recipientFirstName,
        string recipientLastName,
        string phoneNumber,
        string country,
        string city,
        string street,
        string postalCode,
        bool isDefault = false)
    {
        if (id == Guid.Empty)
            return Result<UserAddress>.Failure(UserAddressErrors.InvalidId);

        if (userId == Guid.Empty)
            return Result<UserAddress>.Failure(UserAddressErrors.InvalidUserId);

        if (string.IsNullOrWhiteSpace(recipientFirstName) ||
            string.IsNullOrWhiteSpace(recipientLastName) ||
            recipientFirstName.Trim().Length > MaxNameLength ||
            recipientLastName.Trim().Length > MaxNameLength)
            return Result<UserAddress>.Failure(UserAddressErrors.InvalidName);

        if (string.IsNullOrWhiteSpace(phoneNumber) ||
            phoneNumber.Trim().Length > MaxPhoneLength)
            return Result<UserAddress>.Failure(UserAddressErrors.InvalidPhone);

        if (string.IsNullOrWhiteSpace(country) ||
            string.IsNullOrWhiteSpace(city) ||
            string.IsNullOrWhiteSpace(street) ||
            country.Trim().Length > MaxCountryLength ||
            city.Trim().Length > MaxCityLength ||
            street.Trim().Length > MaxStreetLength)
            return Result<UserAddress>.Failure(UserAddressErrors.InvalidLocation);

        if (string.IsNullOrWhiteSpace(postalCode) ||
            postalCode.Trim().Length > MaxPostalCodeLength)
            return Result<UserAddress>.Failure(UserAddressErrors.InvalidPostalCode);

        return Result<UserAddress>.Success(new UserAddress
        {
            Id = id,
            UserId = userId,
            RecipientFirstName = recipientFirstName.Trim(),
            RecipientLastName = recipientLastName.Trim(),
            PhoneNumber = phoneNumber.Trim(),
            Country = country.Trim(),
            City = city.Trim(),
            Street = street.Trim(),
            PostalCode = postalCode.Trim(),
            IsDefault = isDefault,
            CreatedAt = DateTimeOffset.UtcNow
        });
    }
}
