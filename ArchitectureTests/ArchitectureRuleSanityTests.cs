
using NetArchTest.Rules;

namespace ArchitectureTests
{
    public class ArchitectureRuleSanityTests
    {
        [Fact]
        public void Test_ShouldFail_WhenDependencyExists()
        {
            var result = Types
                .InAssembly(typeof(ECommerce.Infrastructure.DependencyInjection).Assembly)
                .ShouldNot()
                .HaveDependencyOn("ECommerce.Infrastructure")
                .GetResult();

            Assert.False(result.IsSuccessful);
        }
    }
}
