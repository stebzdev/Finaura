namespace Finaura.Infrastructure.Tests.Common;

internal sealed record TestPosition
{
    public required string Code { get; init; }

    public required string Description { get; init; }

    public required string Category { get; init; }

    public required object Amount { get; init; }

    public required string Currency { get; init; }
}
