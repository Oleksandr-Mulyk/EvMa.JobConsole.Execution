using System.Diagnostics.CodeAnalysis;

namespace EvMa.JobConsole.Execution;

public sealed class JobAdmissionResult<T> where T : notnull
{
    private JobAdmissionResult() =>
        throw new NotImplementedException();

    public JobAdmissionStatus Status => throw new NotImplementedException();

    public T Value => throw new NotImplementedException();

    public JobAdmissionRejection? Rejection => throw new NotImplementedException();

    public bool IsAccepted => throw new NotImplementedException();

    public bool TryGetValue([MaybeNullWhen(false)] out T value) =>
        throw new NotImplementedException();

    public static JobAdmissionResult<T> Accepted(T value) =>
        throw new NotImplementedException();

    public static JobAdmissionResult<T> Rejected(JobAdmissionRejection rejection) =>
        throw new NotImplementedException();

    public static JobAdmissionResult<T> Canceled() =>
        throw new NotImplementedException();
}
