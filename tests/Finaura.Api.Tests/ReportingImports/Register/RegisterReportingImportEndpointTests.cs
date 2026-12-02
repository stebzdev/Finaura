using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using Finaura.Api.Common.Authorization;
using Finaura.Api.ReportingEntities.Create;
using Finaura.Api.ReportingImports.Register;
using Finaura.Api.ReportingPeriods.Create;
using Finaura.Api.Tests.Setup;
using Finaura.Api.Tests.Setup.Factories;

namespace Finaura.Api.Tests.ReportingImports.Register;

[Collection(ApiTestCollection.Name)]
public sealed class RegisterReportingImportEndpointTests(ApiFixture fixture) : ApiIntegrationTest(fixture)
{
    [Fact]
    public async Task RegisterImport_ShouldReturnCreated_WhenRequestIsValid()
    {
        var reportingPeriodId = await CreateReportingPeriodAsync();

        using var content = CreateMultipartContent("positions.xlsx", ReportingImportWorkbookFactory.Create());

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{reportingPeriodId}/imports", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        request.Content = content;

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<RegisterReportingImportResponse>();

        Assert.NotNull(result);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.Equal(1, result.Version);
    }

    [Fact]
    public async Task RegisterImport_WithEmptyFile_ShouldReturnBadRequest()
    {
        var reportingPeriodId = await CreateReportingPeriodAsync();

        using var content = CreateMultipartContent("positions.xlsx", []);

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{reportingPeriodId}/imports", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        request.Content = content;

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task RegisterImport_WithUnsupportedFileExtension_ShouldReturnBadRequest()
    {
        var reportingPeriodId = await CreateReportingPeriodAsync();

        using var content = CreateMultipartContent("positions.csv", [1, 2, 3]);

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{reportingPeriodId}/imports", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        request.Content = content;

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task RegisterImport_WithFileExceedingMaximumSize_ShouldReturnBadRequest()
    {
        var reportingPeriodId = await CreateReportingPeriodAsync();

        var fileContent = new byte[(10 * 1024 * 1024) + 1];

        using var content = CreateMultipartContent("positions.xlsx", fileContent);

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{reportingPeriodId}/imports", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        request.Content = content;

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task RegisterImport_WithNonExistingReportingPeriod_ShouldReturnNotFound()
    {
        using var content = CreateMultipartContent("positions.xlsx", ReportingImportWorkbookFactory.Create());

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{Guid.NewGuid()}/imports", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        request.Content = content;

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task RegisterImport_AsReviewer_ShouldReturnForbidden()
    {
        var reportingPeriodId = await CreateReportingPeriodAsync();

        using var content = CreateMultipartContent("positions.xlsx", ReportingImportWorkbookFactory.Create());

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri($"/api/reporting-periods/{reportingPeriodId}/imports", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.Reviewer);

        request.Content = content;

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task RegisterImport_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        var reportingPeriodId = await CreateReportingPeriodAsync();

        using var content = CreateMultipartContent("positions.xlsx", ReportingImportWorkbookFactory.Create());

        using var request = new HttpRequestMessage(
            HttpMethod.Post,
            new Uri($"/api/reporting-periods/{reportingPeriodId}/imports", UriKind.Relative));

        request.Content = content;

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [SuppressMessage(
    "Reliability",
    "CA2000:Dispose objects before losing scope",
    Justification = "MultipartFormDataContent owns and disposes the added ByteArrayContent.")]
    private static MultipartFormDataContent CreateMultipartContent(string fileName, byte[] content)
    {
        var multipartContent = new MultipartFormDataContent();

        var fileContent = new ByteArrayContent(content);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

        multipartContent.Add(fileContent, "file", fileName);

        return multipartContent;
    }

    private async Task<Guid> CreateReportingPeriodAsync()
    {
        var reportingEntityId = await CreateReportingEntityAsync();

        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri("/api/reporting-periods", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.User);

        request.Content = JsonContent.Create(new CreateReportingPeriodRequest(
            ReportingEntityId: reportingEntityId,
            ReferenceYear: 2026,
            ReferenceMonth: 9));

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var reportingPeriod = await response.Content.ReadFromJsonAsync<CreateReportingPeriodResponse>();

        Assert.NotNull(reportingPeriod);

        return reportingPeriod.Id;
    }

    private async Task<Guid> CreateReportingEntityAsync()
    {
        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                new Uri("/api/reporting-entities", UriKind.Relative))
            .AuthenticateAsTestUser(ApplicationRoles.Admin);

        request.Content = JsonContent.Create(new CreateReportingEntityRequest(
            Name: "Aurora Financial Group",
            Code: "AFG"));

        using var response = await Client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var reportingEntity = await response.Content.ReadFromJsonAsync<CreateReportingEntityResponse>();

        Assert.NotNull(reportingEntity);

        return reportingEntity.Id;
    }
}
