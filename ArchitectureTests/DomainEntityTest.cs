using ECommerce.Domain.Entities;
using System.Reflection;

namespace ArchitectureTests;

public class DomainEntityTests
{
    [Fact]
    public void AllDomainEntities_Should_Have_PrivateSetters()
    {
        // Arrange
        var entityTypes = typeof(BaseEntity).Assembly
            .GetTypes()
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                typeof(BaseEntity).IsAssignableFrom(type) &&
                type != typeof(BaseEntity));

        // Act & Assert
        foreach (var entityType in entityTypes)
        {
            var properties = entityType.GetProperties(
                BindingFlags.Public |
                BindingFlags.Instance |
                BindingFlags.DeclaredOnly);

            foreach (var property in properties)
            {
                var setter = property.GetSetMethod(nonPublic: true);

                Assert.True(
                    setter == null || setter.IsPrivate,
                    $"{entityType.Name}.{property.Name} must have a private setter.");
            }
        }
    }
}