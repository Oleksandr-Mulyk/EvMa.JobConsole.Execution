using EvMa.JobConsole.Execution.Samples.Scenarios;

namespace EvMa.JobConsole.Execution.Samples.Support;

internal static class ScenarioCatalog
{
    internal static IReadOnlyDictionary<string, Func<Task>> Entries { get; } =
        new Dictionary<string, Func<Task>>(StringComparer.Ordinal)
        {
            ["basic-execution"] = BasicExecution.RunAsync,
            ["queue-and-priorities"] = QueueAndPriorities.RunAsync,
            ["concurrency-and-categories"] = ConcurrencyAndCategories.RunAsync,
            ["admission-and-duplicates"] = AdmissionAndDuplicates.RunAsync,
            ["resource-coordination"] = ResourceCoordination.RunAsync,
            ["rate-limiting"] = RateLimiting.RunAsync,
            ["cancellation-and-queue-control"] = CancellationAndQueueControl.RunAsync,
            ["time-constraints"] = TimeConstraints.RunAsync,
            ["failure-and-retries"] = FailureAndRetries.RunAsync,
            ["dependencies-and-results"] = DependenciesAndResults.RunAsync,
            ["groups"] = Groups.RunAsync,
            ["child-operations"] = ChildOperations.RunAsync,
            ["lifecycle-hooks-and-di"] = LifecycleHooksAndDi.RunAsync,
            ["execution-environment"] = ExecutionEnvironment.RunAsync,
            ["custom-policies"] = CustomPolicies.RunAsync,
            ["diagnostics-and-notifications"] = DiagnosticsAndNotifications.RunAsync,
            ["idle-and-shutdown"] = IdleAndShutdown.RunAsync,
            ["generic-host-integration"] = GenericHostIntegration.RunAsync,
            ["alternative-executor"] = AlternativeExecutor.RunAsync,
            ["consumer-workflow"] = ConsumerWorkflow.RunAsync,
        };
}
