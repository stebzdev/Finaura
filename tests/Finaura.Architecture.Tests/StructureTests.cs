using Finaura.Application.Common.CQRS;
using NetArchTest.Rules;

namespace Finaura.Architecture.Tests;

public sealed class StructureTests
{
    [Fact]
    public void Handlers_ShouldBeSealed()
    {
        var result = Types
            .InAssembly(TestAssemblies.Application)
            .That()
            .HaveNameEndingWith("Handler")
            .Should()
            .BeSealed()
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void QueryHandlers_ShouldBeSealed()
    {
        var result = Types
            .InAssembly(TestAssemblies.Application)
            .That()
            .ImplementInterface(typeof(IQueryHandler<,>))
            .Should()
            .BeSealed()
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Commands_ShouldBeSealed()
    {
        var result = Types
            .InAssembly(TestAssemblies.Application)
            .That()
            .ImplementInterface(typeof(ICommand<>))
            .Should()
            .BeSealed()
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Queries_ShouldBeSealed()
    {
        var result = Types
            .InAssembly(TestAssemblies.Application)
            .That()
            .ImplementInterface(typeof(IQuery<>))
            .Should()
            .BeSealed()
            .GetResult();

        Assert.True(result.IsSuccessful);
    }
}
