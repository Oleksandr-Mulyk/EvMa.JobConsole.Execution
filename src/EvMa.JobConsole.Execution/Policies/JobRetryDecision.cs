namespace EvMa.JobConsole.Execution.Policies;

public sealed class JobRetryDecision
{
    private JobRetryDecision() =>
        throw new NotImplementedException();

    public bool ShouldRetry => throw new NotImplementedException();

    public TimeSpan Delay => throw new NotImplementedException();

    public static JobRetryDecision Stop() =>
        throw new NotImplementedException();

    public static JobRetryDecision Retry(TimeSpan delay) =>
        throw new NotImplementedException();
}
