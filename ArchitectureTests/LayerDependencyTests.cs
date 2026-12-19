
using NetArchTest.Rules;
using Xunit;

namespace ArchitectureTests
{
    public class LayerDependencyTests
    {
        [Fact]
        public void Domain_ShouldNot_DependOn_Infrastructure()
        {
            var result = Types
                .InAssembly(typeof(ECommerce.Domain.Entities.Product).Assembly)
                .ShouldNot()
                .HaveDependencyOn("ECommerce.Infrastructure")
                .GetResult();

            Assert.True(result.IsSuccessful,
                "Failing types: " + string.Join(", ", result.FailingTypeNames ?? []));
        }

        [Fact]
        public void Domain_ShouldNot_DependOn_UseCases()
        {
            var result = Types
                .InAssembly(typeof(ECommerce.Domain.Entities.Product).Assembly)
                .ShouldNot()
                .HaveDependencyOn("ECommerce.UseCases")
                .GetResult();

            Assert.True(result.IsSuccessful,
                "Failing types: " + string.Join(", ", result.FailingTypeNames ?? []));
        }

        [Fact]
        public void Domain_ShouldNot_DependOn_WebAPI()
        {
            var result = Types
                .InAssembly(typeof(ECommerce.Domain.Entities.Product).Assembly)
                .ShouldNot()
                .HaveDependencyOn("ECommerce.API")
                .GetResult();

            Assert.True(result.IsSuccessful,
                "Failing types: " + string.Join(", ", result.FailingTypeNames ?? []));
        }

        [Fact]
        public void UseCases_ShouldNot_DependOn_Infrastructure()
        {
            var result = Types
                .InAssembly(typeof(ECommerce.UseCases.DependencyInjection).Assembly)
                .ShouldNot()
                .HaveDependencyOn("ECommerce.Infrastructure")
                .GetResult();

            Assert.True(result.IsSuccessful,
                "Failing types: " + string.Join(", ", result.FailingTypeNames ?? []));
        }

        [Fact]
        public void UseCases_ShouldNot_DependOn_WebAPI()
        {
            var result = Types
                .InAssembly(typeof(ECommerce.UseCases.DependencyInjection).Assembly)
                .ShouldNot()
                .HaveDependencyOn("ECommerce.API")
                .GetResult();

            Assert.True(result.IsSuccessful,
                "Failing types: " + string.Join(", ", result.FailingTypeNames ?? []));
        }

        [Fact]
        public void Infrastructure_ShouldNot_DependOn_WebAPI()
        {
            var result = Types
                .InAssembly(typeof(ECommerce.Infrastructure.DependencyInjection).Assembly)
                .ShouldNot()
                .HaveDependencyOn("ECommerce.API")
                .GetResult();

            Assert.True(result.IsSuccessful,
                "Failing types: " + string.Join(", ", result.FailingTypeNames ?? []));
        }


        [Fact]
        public void Domain_ShouldNot_DependOn_EntityFrameworkCore()
        {
            var result = Types
                .InAssembly(typeof(ECommerce.Domain.Entities.Product).Assembly)
                .ShouldNot()
                .HaveDependencyOn("Microsoft.EntityFrameworkCore")
                .GetResult();

            Assert.True(result.IsSuccessful,
                "Failing types: " + string.Join(", ", result.FailingTypeNames ?? []));
        }


        [Fact]
        public void Domain_ShouldNot_DependOn_AspNetCore()
        {
            var result = Types
                .InAssembly(typeof(ECommerce.Domain.Entities.Product).Assembly)
                .ShouldNot()
                .HaveDependencyOn("Microsoft.AspNetCore")
                .GetResult();

            Assert.True(result.IsSuccessful,
                "Failing types: " + string.Join(", ", result.FailingTypeNames ?? []));
        }


        [Fact]
        public void Domain_ShouldNot_DependOn_DependencyInjection()
        {
            var result = Types
                .InAssembly(typeof(ECommerce.Domain.Entities.Product).Assembly)
                .ShouldNot()
                .HaveDependencyOn("Microsoft.Extensions.DependencyInjection")
                .GetResult();

            Assert.True(result.IsSuccessful,
                "Failing types: " + string.Join(", ", result.FailingTypeNames ?? []));
        }


        [Fact]
        public void Domain_ShouldNot_DependOn_Logging()
        {
            var result = Types
                .InAssembly(typeof(ECommerce.Domain.Entities.Product).Assembly)
                .ShouldNot()
                .HaveDependencyOn("Microsoft.Extensions.Logging")
                .GetResult();

            Assert.True(result.IsSuccessful,
                "Failing types: " + string.Join(", ", result.FailingTypeNames ?? []));
        }


        [Fact]
        public void UseCases_ShouldNot_DependOn_InfrastructureNamespace()
        {
            var result = Types
                .InAssembly(typeof(ECommerce.UseCases.DependencyInjection).Assembly)
                .ShouldNot()
                .HaveDependencyOn("ECommerce.Infrastructure")
                .GetResult();

            Assert.True(result.IsSuccessful,
                "Failing types: " + string.Join(", ", result.FailingTypeNames ?? []));
        }

    }
}
