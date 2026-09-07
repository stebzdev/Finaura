
using System.Reflection;


namespace Finaura.Architecture.Tests;

internal static class TestAssemblies
{
    internal static readonly Assembly Domain = typeof(Domain.ReportingPeriods.ReportingPeriod).Assembly;
    internal static readonly Assembly Application = typeof(Application.DependencyInjection).Assembly;
    internal static readonly Assembly Api = typeof(Api.ReportingPeriods.Create.CreateReportingPeriodEndpoint).Assembly;
  //  internal static readonly Assembly Infrastructure = typeof(Infrastructure.DependencyInjection).Assembly;


    internal static readonly Assembly[] All =
    [
        TestAssemblies.Domain,
        TestAssemblies.Application,
        TestAssemblies.Api,
      //  TestAssemblies.Infrastructure
    ];

}
