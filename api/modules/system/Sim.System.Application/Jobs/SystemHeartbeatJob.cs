using Microsoft.Extensions.Logging;
using Quartz;

namespace Sim.System.Application.Jobs;

[DisallowConcurrentExecution]
public sealed class SystemHeartbeatJob(ILogger<SystemHeartbeatJob> logger) :
    IJob
{
    public ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken)
    {
        logger.LogInformation("System worker heartbeat completed");
        return ValueTask.CompletedTask;
    }
}
