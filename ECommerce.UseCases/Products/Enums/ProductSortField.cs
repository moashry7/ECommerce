
using System.Text.Json.Serialization;

namespace ECommerce.UseCases.Products.Enums
{

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum ProductSortField
    {
        Name,
        Price,
        Brand,
        Type
    }
}
