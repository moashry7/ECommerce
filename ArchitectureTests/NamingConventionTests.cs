
using NetArchTest.Rules;

namespace ArchitectureTests
{
    public class NamingConventionTests
    {
        [Fact]
        public void Interfaces_Should_StartWith_I()
        {
            var result = Types
                .InAssembly(typeof(ECommerce.UseCases.DependencyInjection).Assembly)
                .That()
                .AreInterfaces()
                .Should()
                .HaveNameStartingWith("I")
                .GetResult();

            Assert.True(result.IsSuccessful);
        }


        [Fact]
        public void UseCases_Should_Contain_DependencyInjection()
        {
            var result = Types
                .InAssembly(typeof(ECommerce.UseCases.DependencyInjection).Assembly)
                .That()
                .HaveName("DependencyInjection")
                .GetTypes();

            Assert.NotEmpty(result);
        }

    }
}
