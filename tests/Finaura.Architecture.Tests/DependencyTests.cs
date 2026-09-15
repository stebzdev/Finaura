using Finaura.Architecture.Tests.Setup;
using NetArchTest.Rules;

namespace Finaura.Architecture.Tests;

public sealed class DependencyTests
{
    [Fact]
    public void Domain_ShouldNotDependOnOtherLayers()
    {
        var result = Types
            .InAssembly(TestAssemblies.Domain)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Finaura.Application",
                "Finaura.Infrastructure",
                "Finaura.Api")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Application_ShouldNotDependOnInfrastructureOrApi()
    {
        var result = Types
            .InAssembly(TestAssemblies.Application)
            .ShouldNot()
            .HaveDependencyOnAny(
                "Finaura.Infrastructure",
                "Finaura.Api")
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    /*  [Fact]
       public void Infrastructure_ShouldNotDependOnApi()
       {
           var result = Types
               .InAssembly(TestAssemblies.InfrastructureAssembly)
               .ShouldNot()
               .HaveDependencyOn("Finaura.Api")
               .GetResult();

           Assert.True(result.IsSuccessful);
       }*/
}
