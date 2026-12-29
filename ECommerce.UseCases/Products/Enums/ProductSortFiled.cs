
using System.Text.Json.Serialization;

namespace ECommerce.UseCases.Products.Enums
{

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ProductSortFiled
    {
        Name,
        Price,
        Brand,
        Type
    }
}
