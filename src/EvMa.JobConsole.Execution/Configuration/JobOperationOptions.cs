namespace EvMa.JobConsole.Execution.Configuration;

public class JobOperationOptions
{
    public Guid? Id { get; set; }

    public Guid? GroupId { get; set; }

    public int Priority { get; set; }

    public string? Category { get; set; }

    public string? DuplicateKey { get; set; }

    public string? MutexKey { get; set; }

    public JobResourceOwnership ResourceOwnership { get; set; }

    public IEnumerable<JobResourceRequirement> Resources { get; set; } = Array.Empty<JobResourceRequirement>();

    public IEnumerable<JobDependency> Dependencies { get; set; } = Array.Empty<JobDependency>();

    public JobDependencyMode DependencyMode { get; set; }

    public JobUnsatisfiedDependencyPolicy UnsatisfiedDependencyPolicy { get; set; }

    public DateTimeOffset? NotBefore { get; set; }

    public DateTimeOffset? StartDeadline { get; set; }

    public DateTimeOffset? OperationDeadline { get; set; }

    public TimeSpan? QueueTimeout { get; set; }

    public TimeSpan? AttemptTimeout { get; set; }

    public CancellationToken CancellationToken { get; set; }

    public TaskScheduler? TaskScheduler { get; set; }

    public JobExecutionContextFlow? ContextFlow { get; set; }

    public JobRetryOptions Retry { get; set; } = new();

    public JobLifecycleHooks Hooks { get; set; } = new();
}
