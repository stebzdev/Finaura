using System.Net;
using System.Net.Http.Json;
using Finaura.Api.Common.Authorization;
using Finaura.Api.ReportingPeriods.GetById;
using Finaura.Api.Tests.Setup;
using Finaura.Application.Common.Persistence;
using Finaura.Domain.ReportingEntities;
using Finaura.Domain.ReportingImports;
using Finaura.Domain.ReportingPeriods;
using Finaura.Domain.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace Finaura.Api.Tests.ReportingPeriods.GetById;

[Collection(ApiTestCollection.Name)]
public sealed class GetReportingPeriodByIdEndpointTests(ApiFixture fixture)
    : ApiIntegrationTest(fixture)
{
    [Fact]
    public async Task Get_WhenReportingPeriodIsDraft_ShouldReturnOkWithoutImport()
    {
        var reportingPeriod = await CreateReportingPeriodAsync();

        using var request = new HttpRequestMessage(
                HttpMethod.Get,
                new Uri($"/api/reporting-periods/{reportingPeriod.Id.Value}", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<GetReportingPeriodByIdResponse>();

        Assert.NotNull(result);
        Assert.Equal(reportingPeriod.Id.Value, result.Id);
        Assert.Equal(reportingPeriod.ReportingEntityId.Value, result.ReportingEntityId);
        Assert.Equal(reportingPeriod.ReferencePeriod.Year, result.ReferenceYear);
        Assert.Equal(reportingPeriod.ReferencePeriod.Month, result.ReferenceMonth);
        Assert.Equal(ReportingStatus.Draft, result.Status);
        Assert.Null(result.CurrentImport);
    }

    [Fact]
    public async Task Get_WhenReportingPeriodHasValidationIssues_ShouldReturnCurrentImportAndIssues()
    {
        var reportingPeriod = await CreateReportingPeriodAsync(withValidationIssues: true);

        using var request = new HttpRequestMessage(
                HttpMethod.Get,
                new Uri($"/api/reporting-periods/{reportingPeriod.Id.Value}", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.Reviewer);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<GetReportingPeriodByIdResponse>();

        Assert.NotNull(result);
        Assert.Equal(ReportingStatus.ValidationFailed, result.Status);

        var currentImport = result.CurrentImport;

        Assert.NotNull(currentImport);

        var expectedImport = reportingPeriod.CurrentImport;
        Assert.NotNull(expectedImport);
        Assert.Equal(expectedImport.Id.Value, currentImport.Id);

        Assert.Equal(1, currentImport.Version);
        Assert.Equal("positions.xlsx", currentImport.OriginalFileName);

        var issue = Assert.Single(currentImport.ValidationIssues);

        Assert.Equal("FinancialPosition.CodeRequired", issue.Code);
        Assert.Equal("Financial position code is required.", issue.Message);
        Assert.Equal(ValidationSeverity.Error, issue.Severity);
        Assert.Equal(2, issue.SourceRowNumber);
        Assert.Equal("Code", issue.Field);
    }

    [Fact]
    public async Task Get_WhenReportingPeriodDoesNotExist_ShouldReturnNotFound()
    {
        using var request = new HttpRequestMessage(
                HttpMethod.Get,
                new Uri($"/api/reporting-periods/{Guid.NewGuid()}", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_WhenIdIsNotValidGuid_ShouldReturnNotFound()
    {
        using var request = new HttpRequestMessage(
                HttpMethod.Get,
                new Uri("/api/reporting-periods/not-a-guid", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Get_WhenUnauthenticated_ShouldReturnUnauthorized()
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            new Uri($"/api/reporting-periods/{Guid.NewGuid()}", UriKind.Relative));

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private async Task<ReportingPeriod> CreateReportingPeriodAsync(bool withValidationIssues = false)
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

        if (withValidationIssues)
        {
            AddImportWithValidationIssues(dbContext, reportingPeriod);
        }

        await dbContext.SaveChangesAsync();

        return reportingPeriod;
    }

    private static void AddImportWithValidationIssues(FinauraDbContext dbContext, ReportingPeriod reportingPeriod)
    {
        var reportingImport = reportingPeriod.RegisterImport(
            "positions.xlsx",
            TimeProvider.System.GetUtcNow());

        var validationIssue = ReportingImportValidationIssue.Create(
            new ReportingImportValidationIssueData
            {
                ReportingImportId = reportingImport.Id,
                Code = "FinancialPosition.CodeRequired",
                Message = "Financial position code is required.",
                Severity = ValidationSeverity.Error,
                SourceRowNumber = 2,
                Field = "Code",
            });

        dbContext.ReportingImportValidationIssues.Add(validationIssue);

        reportingPeriod.ApplyValidationResult(hasBlockingErrors: true);
    }
}
