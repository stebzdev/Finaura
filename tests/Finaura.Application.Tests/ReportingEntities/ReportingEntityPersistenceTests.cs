using Finaura.Application.Tests.Setup;
using Finaura.Domain.ReportingEntities;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.Tests.ReportingEntities;

[Collection(IntegrationTestCollection.Name)]
public class ReportingEntityPersistenceTests(PostgreSqlFixture fixture) : ApplicationIntegrationTest(fixture)
{
    [Fact]
    public async Task ReportingEntity_ShouldBeMaterializedFromDatabase()
    {
        var entity = ReportingEntity.Create(
            "Test Entity",
            new ReportingEntityCode("TEST"));

        DbContext.ReportingEntities.Add(entity);
        await DbContext.SaveChangesAsync();

        DbContext.ChangeTracker.Clear();

        var persistedEntity = await DbContext.ReportingEntities.SingleAsync(x => x.Id == entity.Id);

        Assert.Equal(entity.Id, persistedEntity.Id);
        Assert.Equal(entity.Name, persistedEntity.Name);
        Assert.Equal(entity.Code, persistedEntity.Code);
    }
}
