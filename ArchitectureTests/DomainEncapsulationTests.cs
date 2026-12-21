using System.Reflection;
using ECommerce.Domain.Shared;
using ECommerce.Domain.Entities;

namespace ArchitectureTests;

public class DomainEncapsulationTests
{
    [Theory]
    [InlineData(nameof(Product.Name))]
    [InlineData(nameof(Product.Description))]
    [InlineData(nameof(Product.PictureUrl))]
    [InlineData(nameof(Product.Price))]
    [InlineData(nameof(Product.ProductBrandId))]
    [InlineData(nameof(Product.ProductTypeId))]
    public void Product_Properties_Should_Have_Private_Setters(
        string propertyName)
    {
        var property = typeof(Product).GetProperty(propertyName);

        Assert.NotNull(property);

        var setter = property!.GetSetMethod(nonPublic: true);

        Assert.NotNull(setter);
        Assert.True(setter!.IsPrivate);
    }

    [Fact]
    public void Product_Should_Have_Public_Static_Create_Method_Returning_Result()
    {
        var method = typeof(Product).GetMethod(
            "Create",
            BindingFlags.Public | BindingFlags.Static);

        Assert.NotNull(method);
        Assert.Equal(typeof(Result<Product>), method!.ReturnType);
    }
}
