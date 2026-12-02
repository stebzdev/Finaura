using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ClosedXML.Excel;
using Finaura.Api.Common.Authorization;
using Finaura.Api.ReportingEntities.Create;
using Finaura.Api.ReportingImports.Register;
using Finaura.Api.ReportingPeriods.Approve;
using Finaura.Api.ReportingPeriods.Create;
using Finaura.Api.ReportingPeriods.GetById;
using Finaura.Api.ReportingPeriods.Submit;
using Finaura.Api.ReportingPeriods.Validate;
using Finaura.Api.Tests.Setup;
using Finaura.Api.Tests.Setup.Factories;
using Finaura.Domain.ReportingPeriods;

namespace Finaura.Api.Tests.Workflows;

internal sealed class ReportingWorkflowClient(HttpClient client)
{
    internal async Task<Guid> CreateReportingEntityAsync()
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri("/api/reporting-entities", UriKind.Relative))
        {
            Content = JsonContent.Create(new
            {
                Name = "Aurora Financial Group",
                Code = "AFG",
            }),
        };

        var result = await SendAndReadAsync<CreateReportingEntityResponse>(
            request,
            ApplicationRoles.Admin,
            HttpStatusCode.Created);

        return result.Id;
    }

    internal async Task<Guid> CreateReportingPeriodAsync(Guid reportingEntityId)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri("/api/reporting-periods", UriKind.Relative))
        {
            Content = JsonContent.Create(
                new CreateReportingPeriodRequest(reportingEntityId, 2026, 9)),
        };

        var result = await SendAndReadAsync<CreateReportingPeriodResponse>(
            request,
            ApplicationRoles.User,
            HttpStatusCode.Created);

        return result.Id;
    }

    internal async Task<RegisterReportingImportResponse> UploadImportAsync(
        Guid reportingPeriodId,
        string fileName,
        string currency = "EUR")
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri($"/api/reporting-periods/{reportingPeriodId}/imports", UriKind.Relative));

        var content = new MultipartFormDataContent();

        request.Content = content;

        using var fileContent = new ByteArrayContent(ReportingImportWorkbookFactory.Create(currency));

        fileContent.Headers.ContentType = new MediaTypeHeaderValue(
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

        content.Add(fileContent, "file", fileName);

        return await SendAndReadAsync<RegisterReportingImportResponse>(
            request,
            ApplicationRoles.User,
            HttpStatusCode.Created);
    }

    internal async Task<ValidateReportingPeriodResponse> ValidateAsync(Guid reportingPeriodId)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri($"/api/reporting-periods/{reportingPeriodId}/validate", UriKind.Relative));

        return await SendAndReadAsync<ValidateReportingPeriodResponse>(
            request,
            ApplicationRoles.User,
            HttpStatusCode.OK);
    }

    internal async Task ApproveAsync(Guid reportingPeriodId)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri($"/api/reporting-periods/{reportingPeriodId}/approve", UriKind.Relative));

        var result = await SendAndReadAsync<ApproveReportingPeriodResponse>(
            request,
            ApplicationRoles.Reviewer,
            HttpStatusCode.OK);

        Assert.Equal(reportingPeriodId, result.Id);
        Assert.Equal(ReportingStatus.Approved, result.Status);
    }

    internal async Task SubmitAsync(Guid reportingPeriodId)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri($"/api/reporting-periods/{reportingPeriodId}/submit", UriKind.Relative));

        var result = await SendAndReadAsync<SubmitReportingPeriodResponse>(
            request,
            ApplicationRoles.Reviewer,
            HttpStatusCode.OK);

        Assert.Equal(reportingPeriodId, result.Id);
        Assert.Equal(ReportingStatus.Submitted, result.Status);
    }

    internal async Task<GetReportingPeriodByIdResponse> GetReportingPeriodAsync(Guid reportingPeriodId)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            new Uri($"/api/reporting-periods/{reportingPeriodId}", UriKind.Relative));

        return await SendAndReadAsync<GetReportingPeriodByIdResponse>(
            request,
            ApplicationRoles.User,
            HttpStatusCode.OK);
    }

    internal async Task ApproveExpectingConflictAsync(Guid reportingPeriodId)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri($"/api/reporting-periods/{reportingPeriodId}/approve", UriKind.Relative));

        request.AuthenticateAsTestUser(ApplicationRoles.Reviewer);

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    private async Task<TResponse> SendAndReadAsync<TResponse>(
        HttpRequestMessage request,
        string role,
        HttpStatusCode expectedStatus)
        where TResponse : class
    {
        request.AuthenticateAsTestUser(role);

        using var response = await client.SendAsync(request);

        Assert.Equal(expectedStatus, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<TResponse>();

        Assert.NotNull(result);

        return result;
    }
}
