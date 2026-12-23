using EvMa.JobConsole.Execution.Policies;

namespace EvMa.JobConsole.Execution.Configuration;

public class JobLifecycleHooks
{
    public IEnumerable<Func<JobExecutionContext, Task>> BeforeExecution { get; set; } =
        Array.Empty<Func<JobExecutionContext, Task>>();

    public IEnumerable<Func<JobExecutionContext, JobExecutionOutcome, Task>> AfterSuccess { get; set; } =
        Array.Empty<Func<JobExecutionContext, JobExecutionOutcome, Task>>();

    public IEnumerable<Func<JobExecutionContext, JobExecutionOutcome, Task>> AfterFailure { get; set; } =
        Array.Empty<Func<JobExecutionContext, JobExecutionOutcome, Task>>();

    public IEnumerable<Func<JobExecutionContext, JobExecutionOutcome, Task>> AfterCancellation { get; set; } =
        Array.Empty<Func<JobExecutionContext, JobExecutionOutcome, Task>>();

    public IEnumerable<Func<JobExecutionContext, JobExecutionOutcome, Task>> AfterTimeout { get; set; } =
        Array.Empty<Func<JobExecutionContext, JobExecutionOutcome, Task>>();
}
