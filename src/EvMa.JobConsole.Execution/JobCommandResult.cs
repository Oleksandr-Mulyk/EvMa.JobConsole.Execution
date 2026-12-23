namespace EvMa.JobConsole.Execution;

public sealed class JobCommandResult
{
    private JobCommandResult() =>
        throw new NotImplementedException();

    public JobCommandStatus Status => throw new NotImplementedException();

    public JobCommandRejectionReason? Rejection => throw new NotImplementedException();

    public static JobCommandResult Applied() =>
        throw new NotImplementedException();

    public static JobCommandResult NoChange() =>
        throw new NotImplementedException();

    public static JobCommandResult NotFound() =>
        throw new NotImplementedException();

    public static JobCommandResult Rejected(JobCommandRejectionReason reason) =>
        throw new NotImplementedException();
}
