using Finaura.Api.Common.Authentication;
using Finaura.Api.Common.Configuration;
using Finaura.Api.Common.Exceptions;
using Finaura.Api.Common.Extensions;
using Finaura.Api.ReportingEntities.Create;
using Finaura.Api.ReportingEntities.GetById;
using Finaura.Api.ReportingImports.Register;
using Finaura.Api.ReportingPeriods.Approve;
using Finaura.Api.ReportingPeriods.Create;
using Finaura.Api.ReportingPeriods.Validate;
using Finaura.Application;
using Finaura.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddFinauraOpenApi();

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

builder.Services.Configure<RouteHandlerOptions>(options => options.ThrowOnBadRequest = false);

builder.Services.AddApplication(builder.Configuration);
builder.AddInfrastructure();

builder.Services.AddFinauraAuthentication(builder.Configuration, builder.Environment);
builder.Services.AddFinauraAuthorization();

var app = builder.Build();

app.UseExceptionHandler();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.UseFinauraOpenApi();
}

app.UseHttpsRedirection();

app.MapDefaultEndpoints();

app.MapCreateReportingPeriod();
app.MapCreateReportingEntity();
app.MapGetReportingEntity();
app.MapRegisterReportingImport();
app.MapValidateReportingPeriod();
app.MapApproveReportingPeriod();

await app.RunAsync();
