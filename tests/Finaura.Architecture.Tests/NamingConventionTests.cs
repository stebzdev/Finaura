using Finaura.Application.Common.CQRS;
using Finaura.Architecture.Tests.Setup;
using NetArchTest.Rules;

namespace Finaura.Architecture.Tests;

public sealed class NamingConventionTests
{
    [Fact]
    public void Interfaces_ShouldStartWithI()
    {
        var result = Types
            .InAssemblies(TestAssemblies.All)
            .That()
            .AreInterfaces()
            .Should()
            .HaveNameStartingWith("I", StringComparison.Ordinal)
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Commands_ShouldHaveCommandSuffix()
    {
        var result = Types
            .InAssembly(TestAssemblies.Application)
            .That()
            .ImplementInterface(typeof(ICommand<>))
            .Should()
            .HaveNameEndingWith("Command", StringComparison.Ordinal)
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void Queries_ShouldHaveQuerySuffix()
    {
        var result = Types
            .InAssembly(TestAssemblies.Application)
            .That()
            .ImplementInterface(typeof(IQuery<>))
            .Should()
            .HaveNameEndingWith("Query", StringComparison.Ordinal)
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void CommandHandlers_ShouldHaveHandlerSuffix()
    {
        var result = Types
            .InAssembly(TestAssemblies.Application)
            .That()
            .ImplementInterface(typeof(ICommandHandler<,>))
            .Should()
            .HaveNameEndingWith("Handler", StringComparison.Ordinal)
            .GetResult();

        Assert.True(result.IsSuccessful);
    }

    [Fact]
    public void QueryHandlers_ShouldHaveHandlerSuffix()
    {
        var result = Types
            .InAssembly(TestAssemblies.Application)
            .That()
            .ImplementInterface(typeof(IQueryHandler<,>))
            .Should()
            .HaveNameEndingWith("Handler", StringComparison.Ordinal)
            .GetResult();

        Assert.True(result.IsSuccessful);
    }
}

