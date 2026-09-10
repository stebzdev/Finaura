namespace Finaura.Api.Tests.Infrastructure;

[CollectionDefinition(Name)]
public sealed class ApiTestCollection : ICollectionFixture<ApiFixture>
{
    public const string Name = "ApiTests";
}
