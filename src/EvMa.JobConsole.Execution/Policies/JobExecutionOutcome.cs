namespace EvMa.JobConsole.Execution.Policies;

public sealed class JobExecutionOutcome
{
    public JobExecutionOutcome(JobAttemptState state, Exception? exception, TimeSpan duration) =>
        throw new NotImplementedException();

    public JobAttemptState State => throw new NotImplementedException();

    public Exception? Exception => throw new NotImplementedException();

    public TimeSpan Duration => throw new NotImplementedException();
}
