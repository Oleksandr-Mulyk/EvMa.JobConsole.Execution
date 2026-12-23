using System.Collections.Immutable;

namespace EvMa.JobConsole.Execution.Diagnostics;

public sealed class JobWaitingDetail
{
    private JobWaitingDetail() =>
        throw new NotImplementedException();

    public JobWaitingReason Reason => throw new NotImplementedException();

    public Guid? GroupId => throw new NotImplementedException();

    public DateTimeOffset? Until => throw new NotImplementedException();

    public ImmutableArray<Guid> DependencyIds => throw new NotImplementedException();

    public long? Limit => throw new NotImplementedException();

    public long? Occupied => throw new NotImplementedException();

    public string? MutexKey => throw new NotImplementedException();

    public string? ResourceName => throw new NotImplementedException();

    public long? Requested => throw new NotImplementedException();

    public long? Available => throw new NotImplementedException();

    public string? Category => throw new NotImplementedException();

    public Guid? ReservationBeneficiaryId => throw new NotImplementedException();

    public static JobWaitingDetail ExecutorPaused() =>
        throw new NotImplementedException();

    public static JobWaitingDetail GroupPaused(Guid groupId) =>
        throw new NotImplementedException();

    public static JobWaitingDetail ScheduledStart(DateTimeOffset until) =>
        throw new NotImplementedException();

    public static JobWaitingDetail RetryDelay(DateTimeOffset until) =>
        throw new NotImplementedException();

    public static JobWaitingDetail Dependencies(IEnumerable<Guid> dependencyIds) =>
        throw new NotImplementedException();

    public static JobWaitingDetail GlobalConcurrencyLimit(long limit, long occupied) =>
        throw new NotImplementedException();

    public static JobWaitingDetail CategoryConcurrencyLimit(string category, long limit, long occupied) =>
        throw new NotImplementedException();

    public static JobWaitingDetail MutualExclusion(string mutexKey) =>
        throw new NotImplementedException();

    public static JobWaitingDetail ResourceUnavailable(string resourceName, long requested, long available) =>
        throw new NotImplementedException();

    public static JobWaitingDetail GlobalRateLimit() =>
        throw new NotImplementedException();

    public static JobWaitingDetail CategoryRateLimit(string category) =>
        throw new NotImplementedException();

    public static JobWaitingDetail StarvationReservation(Guid beneficiaryId) =>
        throw new NotImplementedException();

    public static JobWaitingDetail SelectionPolicy() =>
        throw new NotImplementedException();

    public static JobWaitingDetail ResourcePolicy() =>
        throw new NotImplementedException();

    public static JobWaitingDetail AwaitingDispatch() =>
        throw new NotImplementedException();
}
