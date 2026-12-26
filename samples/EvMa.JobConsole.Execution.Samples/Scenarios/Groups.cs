using EvMa.JobConsole.Execution.Samples.Support;

namespace EvMa.JobConsole.Execution.Samples.Scenarios;

internal static class Groups
{
    internal static async Task RunAsync()
    {
        await using var executor = new JobExecutor();
        var empty = Output.Accepted(executor.CreateGroup());
        Console.WriteLine($"Open empty group completed: {empty.Completion.IsCompleted}");
        Output.Command(executor.CloseGroup(empty));
        await empty.Completion;

        var group = Output.Accepted(await executor.CreateGroupAsync(
            [JobOperation.Create(() => Console.WriteLine("Opened batch"))]));
        var total = Output.Accepted(await executor.SubmitAsync(
            JobOperation<int>.Create(() => 24, new() { GroupId = group.Group.Id })));
        Output.Command(executor.CloseGroup(group.Group));
        await group.Group.Completion;
        foreach (var member in group.Operations)
        {
            await member.Completion;
        }

        Console.WriteLine($"Group successes: {group.Group.Snapshot.SucceededCount}, total: {await total.Completion}");

        Output.Command(executor.Pause());
        var canceled = Output.Accepted(await executor.CreateGroupAsync(
            [JobOperation.Create(() => Console.WriteLine("Queued batch member"))]));
        Output.Command(executor.CancelGroup(canceled.Group));
        Output.Command(executor.CloseGroup(canceled.Group));
        await canceled.Group.Completion;
        await Output.TerminalAsync(canceled.Operations[0]);
    }
}
