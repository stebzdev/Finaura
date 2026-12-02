using Finaura.Api.Tests.Setup;
using Finaura.Api.Tests.Setup.Mailpit;
using Finaura.Domain.ReportingPeriods;
using Finaura.Domain.Validation;

namespace Finaura.Api.Tests.Workflows;

[Collection(ApiTestCollection.Name)]
public sealed class ReportingWorkflowTests(ApiFixture fixture)
    : ApiIntegrationTest(fixture)
{
    [Fact]
    public async Task Workflow_WhenImportIsValid_ShouldCompleteSuccessfully()
    {
        await Mailpit.ClearAsync();

        var workflow = new ReportingWorkflowClient(Client);

        var reportingEntityId = await workflow.CreateReportingEntityAsync();
        var reportingPeriodId = await workflow.CreateReportingPeriodAsync(reportingEntityId);

        var import = await workflow.UploadImportAsync(reportingPeriodId, "positions.xlsx");

        Assert.Equal(1, import.Version);

        var validation = await workflow.ValidateAsync(reportingPeriodId);

        Assert.Empty(validation.Issues);
        Assert.Equal(ReportingStatus.Validated, validation.Status);

        await workflow.ApproveAsync(reportingPeriodId);
        await workflow.SubmitAsync(reportingPeriodId);

        var reportingPeriod = await workflow.GetReportingPeriodAsync(reportingPeriodId);

        Assert.Equal(ReportingStatus.Submitted, reportingPeriod.Status);

        var currentImport = reportingPeriod.CurrentImport;

        Assert.NotNull(currentImport);
        Assert.Equal(import.Id, currentImport.Id);
        Assert.Equal(1, currentImport.Version);
        Assert.Empty(currentImport.ValidationIssues);

        await MailpitAssertions.AssertNotificationAsync(Mailpit, reportingPeriodId);
    }

    [Fact]
    public async Task Workflow_WhenImportRequiresCorrection_ShouldCompleteSuccessfully()
    {
        await Mailpit.ClearAsync();

        var workflow = new ReportingWorkflowClient(Client);

        var reportingEntityId = await workflow.CreateReportingEntityAsync();
        var reportingPeriodId = await workflow.CreateReportingPeriodAsync(reportingEntityId);

        var firstImport = await workflow.UploadImportAsync(
            reportingPeriodId,
            "positions-v1.xlsx",
            "JPY");

        Assert.Equal(1, firstImport.Version);

        var firstValidation = await workflow.ValidateAsync(reportingPeriodId);

        Assert.Equal(ReportingStatus.ValidationFailed, firstValidation.Status);

        var issue = Assert.Single(firstValidation.Issues);

        Assert.Equal(ValidationSeverity.Error, issue.Severity);
        Assert.Equal("Currency", issue.Field);

        await workflow.ApproveExpectingConflictAsync(reportingPeriodId);

        var correctedImport = await workflow.UploadImportAsync(
            reportingPeriodId,
            "positions-v2.xlsx");

        Assert.Equal(2, correctedImport.Version);
        Assert.NotEqual(firstImport.Id, correctedImport.Id);

        var secondValidation = await workflow.ValidateAsync(reportingPeriodId);

        Assert.Empty(secondValidation.Issues);
        Assert.Equal(ReportingStatus.Validated, secondValidation.Status);

        await workflow.ApproveAsync(reportingPeriodId);
        await workflow.SubmitAsync(reportingPeriodId);

        var reportingPeriod = await workflow.GetReportingPeriodAsync(reportingPeriodId);

        Assert.Equal(ReportingStatus.Submitted, reportingPeriod.Status);

        var currentImport = reportingPeriod.CurrentImport;

        Assert.NotNull(currentImport);
        Assert.Equal(correctedImport.Id, currentImport.Id);
        Assert.Equal(2, currentImport.Version);
        Assert.Equal("positions-v2.xlsx", currentImport.OriginalFileName);
        Assert.Empty(currentImport.ValidationIssues);

        await MailpitAssertions.AssertNotificationAsync(Mailpit, reportingPeriodId);
    }
}
