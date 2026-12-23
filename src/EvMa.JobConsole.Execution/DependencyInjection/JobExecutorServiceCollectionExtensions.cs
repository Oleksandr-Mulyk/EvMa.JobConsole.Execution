using EvMa.JobConsole.Execution.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace EvMa.JobConsole.Execution.DependencyInjection;

public static class JobExecutorServiceCollectionExtensions
{
    public static IServiceCollection AddJobExecutor(
        this IServiceCollection services,
        Action<JobExecutorOptions> configure) =>
        throw new NotImplementedException();

    public static IServiceCollection AddKeyedJobExecutor(
        this IServiceCollection services,
        object key,
        Action<JobExecutorOptions> configure) =>
        throw new NotImplementedException();
}
