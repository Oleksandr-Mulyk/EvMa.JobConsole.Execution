namespace EvMa.JobConsole.Execution.Policies;

public sealed record JobRetryContext
{
    public Guid OperationId { get; init; }

    public int AttemptNumber { get; init; }

    public int MaxAttempts { get; init; }

    public required JobAttemptOutcome Outcome { get; init; }
}
