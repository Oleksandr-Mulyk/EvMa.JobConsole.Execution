namespace EvMa.JobConsole.Execution;

public sealed class JobAdmissionRejection
{
    public JobAdmissionRejection(
        JobAdmissionRejectionReason reason,
        Guid? operationId = null,
        Guid? groupId = null,
        Guid? dependencyId = null,
        int? operationIndex = null) =>
        throw new NotImplementedException();

    public JobAdmissionRejectionReason Reason => throw new NotImplementedException();

    public Guid? OperationId => throw new NotImplementedException();

    public Guid? GroupId => throw new NotImplementedException();

    public Guid? DependencyId => throw new NotImplementedException();

    public int? OperationIndex => throw new NotImplementedException();
}
