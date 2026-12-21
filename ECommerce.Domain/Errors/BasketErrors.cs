using ECommerce.Domain.Entities;
using ECommerce.Domain.Shared;

namespace ECommerce.Domain.Errors
{
    public static class BasketErrors
    {
        public static readonly Error GuestBuyerIdRequired =
            Error.Validation(
                "Basket.GuestBuyerIdRequired",
                "Guest shopper must send the X-Buyer-Id header with a client-generated ID.");


        public static readonly Error AuthenticatedBuyerIdMissing =
            Error.Validation(
                "Basket.AuthenticatedBuyerIdMissing",
                "The user id claim is missing or invalid in the authenticated token.");

        public static readonly Error InvalidBuyerId =
            Error.Validation(
                "Basket.InvalidBuyerId",
                "A valid buyer id is required.");

        public static readonly Error InvalidProductId =
            Error.Validation(
                "Basket.InvalidProductId",
                "Product id is required.");


        public static readonly Error InvalidProductName =
            Error.Validation(
                "Basket.InvalidProductName",
                "Product name is required.");

        public static readonly Error InvalidPictureUrl =
            Error.Validation(
                "Basket.InvalidPictureUrl",
                "Product picture URL is required.");

        public static readonly Error InvalidUnitPrice =
            Error.Validation(
                "Basket.InvalidUnitPrice",
                "Product unit price must be greater than zero.");

        public static readonly Error InvalidQuantity =
            Error.Validation(
                "Basket.InvalidQuantity",
                $"Quantity must be between {BasketItem.MinQuantity} and {BasketItem.MaxQuantity}.");

        public static readonly Error InvalidQuantityIncrement =
            Error.Validation(
                "Basket.InvalidQuantityIncrement",
                $"Quantity increment must be greater than zero.");

        public static readonly Error InvalidQuantityTooHigh =
            Error.Validation(
                "Basket.InvalidQuantityTooHigh",
                $"Total quantity for a product cannot exceed {BasketItem.MaxQuantity}");

        public static readonly Error ItemNotFound =
            Error.Validation(
                "Basket.ItemNotFound",
                "The product was not found in the basket");

        public static readonly Error AnonymousBasketNotFound =
            Error.Validation(
                "Basket.AnonymousBasketNotFound",
                "The anonymous basket to merge was not found or is already empty");
        public static readonly Error CannnotMergeSomeBuyer =
            Error.Validation(
                "Basket.CannnotMergeSomeBuyer",
                "Cannnot merge a basket into itself");
        public static readonly Error AnonymousBuyerRequired =
            Error.Validation(
                "Basket.AnonymousBuyerRequired",
                "Anonymous buyer id is required for merge");



    }
}
