using Microsoft.Extensions.DependencyInjection;

namespace EvMa.JobConsole.Execution.Hosting;

public static class JobExecutorHostingExtensions
{
    public static IServiceCollection AddJobExecutorHosting(
        this IServiceCollection services,
        JobShutdownPolicy shutdownPolicy) =>
        throw new NotImplementedException();

    public static IServiceCollection AddKeyedJobExecutorHosting(
        this IServiceCollection services,
        object key,
        JobShutdownPolicy shutdownPolicy) =>
        throw new NotImplementedException();
}
