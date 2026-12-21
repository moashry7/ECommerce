using ECommerce.Domain.Errors;
using ECommerce.Domain.Shared;
using System.Text.Json.Serialization;

namespace ECommerce.Domain.Entities
{
    public class BasketEntity
    {
        public Guid BuyerId { get; private set; }

        public List<BasketItem> Items { get; private set; } = [];

        [JsonConstructor]
        private BasketEntity(Guid buyerId, List<BasketItem> items)
        {
            BuyerId = buyerId;
            Items = items;
        }

        private BasketEntity(Guid buyerId)
        {
            BuyerId = buyerId;
            Items = [];
        }

        public static Result<BasketEntity> CreateEmpty(Guid buyerId)
        {
            if (buyerId == Guid.Empty)
                return Result<BasketEntity>.Failure(BasketErrors.InvalidBuyerId);

            return new BasketEntity(buyerId);
        }

        public int TotalItems => Items.Sum(item => item.Quantity);
        public decimal SubTotal => Items.Sum(item => item.LineTotal);

        public Result AddItem(Guid productId, string productName, string pictureUrl, decimal unitPrice, int quantity)
        {
            var existingItem = Items.FirstOrDefault(item => item.ProductId == productId);
            if (existingItem is not null)
                return existingItem.IncreaseQuantity(quantity);

            var createResult = BasketItem.Create(productId, productName, pictureUrl, unitPrice, quantity);
            if (createResult.IsFailure)
                return Result<BasketEntity>.Failure(createResult.Error);

            Items.Add(createResult.Value);

            return Result.Success();
        }

        public Result RemoveItem(Guid productId)
        {
            var item = Items.FirstOrDefault(i => i.ProductId == productId);

            if (item is null)
                return Result.Failure(BasketErrors.ItemNotFound);

            Items.Remove(item);
            return Result.Success();
        }
        public Result UpdateItemQuantity(Guid productId, int quantity)
        {
            var item = Items.FirstOrDefault(i => i.ProductId == productId);

            if (item is null)
                return Result.Failure(BasketErrors.ItemNotFound);


            return item.SetQuantity(quantity);
        }

        public void Clear() => Items.Clear();

        public Result MergeFrom(BasketEntity other)
        {
            if (other.BuyerId == BuyerId)
                return Result.Failure(BasketErrors.CannnotMergeSomeBuyer);

            foreach(var item in other.Items)
            {

                var mergeResult = AddItem(item.ProductId, item.ProductName, item.PictureUrl, item.UnitPrice, item.Quantity);

                if (mergeResult.IsFailure)
                    return mergeResult;

            }
            return Result.Success();

        }

    }
}
