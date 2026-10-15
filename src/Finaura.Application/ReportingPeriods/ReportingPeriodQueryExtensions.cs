using Finaura.Domain.ReportingPeriods;
using Microsoft.EntityFrameworkCore;

namespace Finaura.Application.ReportingPeriods;

public static class ReportingPeriodQueryExtensions
{
    public static IQueryable<ReportingPeriod> AsAggregate(this IQueryable<ReportingPeriod> query)
    {
        return query.Include(x => x.Imports);
    }
}
