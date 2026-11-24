using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using Finaura.Api.Common.Authorization;
using Finaura.Api.ReportingPeriods.Validate;
using Finaura.Api.Tests.Setup;
using Finaura.Application.Common.Persistence;
using Finaura.Domain.FinancialPositions;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingPeriods;
using Finaura.Domain.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace Finaura.Api.Tests.ReportingPeriods.Validate;

[Collection(ApiTestCollection.Name)]
public sealed class ValidateReportingPeriodEndpointTests(ApiFixture fixture) : ApiIntegrationTest(fixture)
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters =
        {
            new JsonStringEnumConverter(),
        },
    };

    [Fact]
    public async Task Validate_WhenImportIsValid_ShouldReturnOkAndValidatedStatus()
    {
        var reportingPeriodId = await CreateImportedReportingPeriodAsync();

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{reportingPeriodId}/validate", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<ValidateReportingPeriodResponse>(JsonOptions);

        Assert.NotNull(result);
        Assert.Equal(ReportingStatus.Validated, result.Status);
        Assert.Empty(result.Issues);
    }

    [Fact]
    public async Task Validate_WhenImportContainsValidationError_ShouldReturnOkAndValidationFailedStatus()
    {
        var reportingPeriodId = await CreateImportedReportingPeriodAsync(hasInvalidCode: true);

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{reportingPeriodId}/validate", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<ValidateReportingPeriodResponse>(JsonOptions);

        Assert.NotNull(result);
        Assert.Equal(ReportingStatus.ValidationFailed, result.Status);

        Assert.Contains(
            result.Issues,
            issue => string.Equals(
                issue.Code,
                "FinancialPosition.CodeRequired",
                StringComparison.Ordinal)
                && issue.Severity == ValidationSeverity.Error);
    }

    [Fact]
    public async Task Validate_WhenReportingPeriodDoesNotExist_ShouldReturnNotFound()
    {
        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{Guid.NewGuid()}/validate", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Validate_WhenReportingPeriodIsNotImported_ShouldReturnConflict()
    {
        var reportingPeriodId = await CreateDraftReportingPeriodAsync();

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{reportingPeriodId}/validate", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Validate_WhenUnauthenticated_ShouldReturnUnauthorized()
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri($"/api/reporting-periods/{Guid.NewGuid()}/validate", UriKind.Relative));

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Validate_WhenReviewer_ShouldReturnForbidden()
    {
        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{Guid.NewGuid()}/validate", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.Reviewer);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private async Task<Guid> CreateImportedReportingPeriodAsync(bool hasInvalidCode = false)
    {
        await using var scope = Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<FinauraDbContext>();

        var reportingEntity = ReportingEntity.Create(
            "Acme Bank",
            new ReportingEntityCode("ACME"));

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            new ReferencePeriod(2026, 9));

        var reportingImport = reportingPeriod.RegisterImport(
            "positions.xlsx",
            TimeProvider.System.GetUtcNow());

        var category = Enum.GetNames<FinancialPositionCategory>()[0];

        var financialPosition = FinancialPosition.Create(
            new FinancialPositionData
            {
                ReportingImportId = reportingImport.Id,
                SourceRowNumber = 2,
                Code = hasInvalidCode ? string.Empty : "FP001",
                Description = "Test financial position",
                Category = category,
                Amount = 100m,
                Currency = "EUR",
            });

        dbContext.ReportingEntities.Add(reportingEntity);
        dbContext.ReportingPeriods.Add(reportingPeriod);
        dbContext.FinancialPositions.Add(financialPosition);

        await dbContext.SaveChangesAsync();

        return reportingPeriod.Id.Value;
    }

    private async Task<Guid> CreateDraftReportingPeriodAsync()
    {
        await using var scope = Services.CreateAsyncScope();

        var dbContext = scope.ServiceProvider.GetRequiredService<FinauraDbContext>();

        var reportingEntity = ReportingEntity.Create(
            "Acme Bank",
            new ReportingEntityCode("ACME"));

        var reportingPeriod = ReportingPeriod.Create(
            reportingEntity.Id,
            new ReferencePeriod(2026, 9));

        dbContext.ReportingEntities.Add(reportingEntity);
        dbContext.ReportingPeriods.Add(reportingPeriod);

        await dbContext.SaveChangesAsync();

        return reportingPeriod.Id.Value;
    }
}
