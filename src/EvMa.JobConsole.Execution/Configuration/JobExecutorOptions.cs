using EvMa.JobConsole.Execution.Policies;

namespace EvMa.JobConsole.Execution.Configuration;

public class JobExecutorOptions
{
    public int? MaxConcurrency { get; set; } = 1;

    public int? QueueCapacity { get; set; }

    public int MaxAdmissionWaiters { get; set; } = 128;

    public int MaxImmediateChildRequests { get; set; } = 128;

    public JobOverflowMode OverflowMode { get; set; }

    public JobDuplicatePolicy DuplicatePolicy { get; set; }

    public JobStarvationMode StarvationMode { get; set; }

    public TimeSpan StarvationThreshold { get; set; } = TimeSpan.FromSeconds(30);

    public TimeSpan AgingInterval { get; set; } = TimeSpan.FromSeconds(1);

    public int AgingPriorityIncrement { get; set; } = 1;

    public StringComparison DuplicateKeyComparison { get; set; } = StringComparison.Ordinal;

    public StringComparison MutexKeyComparison { get; set; } = StringComparison.Ordinal;

    public StringComparison CategoryComparison { get; set; } = StringComparison.Ordinal;

    public StringComparison ResourceComparison { get; set; } = StringComparison.Ordinal;

    public TaskScheduler TaskScheduler { get; set; } = TaskScheduler.Default;

    public JobExecutionContextFlow ContextFlow { get; set; } = JobExecutionContextFlow.Flow;

    public TimeProvider TimeProvider { get; set; } = TimeProvider.System;

    public TimeSpan UtcRecheckInterval { get; set; } = TimeSpan.FromSeconds(1);

    public JobRateLimitOptions? RateLimit { get; set; }

    public IEnumerable<JobResourceOptions> Resources { get; set; } = Array.Empty<JobResourceOptions>();

    public IEnumerable<JobCategoryOptions> Categories { get; set; } = Array.Empty<JobCategoryOptions>();

    public JobNotificationOptions Notifications { get; set; } = new();

    public JobLifecycleHooks Hooks { get; set; } = new();

    public IJobSelectionPolicy? SelectionPolicy { get; set; }

    public IJobResourcePolicy? ResourcePolicy { get; set; }

    public IJobOverflowPolicy? OverflowPolicy { get; set; }
}
