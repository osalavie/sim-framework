using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Quartz;

namespace Sim.Admin.HttpApi.Host.HealthChecks;

/// <summary>
/// Health check that verifies the Quartz scheduler is started and operational.
/// </summary>
internal sealed class QuartzSchedulerHealthCheck : IHealthCheck
{
    private readonly ISchedulerFactory _schedulerFactory;

    public QuartzSchedulerHealthCheck(ISchedulerFactory schedulerFactory)
    {
        _schedulerFactory = schedulerFactory;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var scheduler = await _schedulerFactory.GetScheduler(cancellationToken);
            if (scheduler == null)
            {
                return HealthCheckResult.Unhealthy("Quartz scheduler is null.");
            }

            // Quartz 4 用 SchedulerStatus 替代了 IsShutdown/IsStarted/InStandbyMode
            switch (scheduler.Status)
            {
                case SchedulerStatus.Shutdown:
                case SchedulerStatus.ShuttingDown:
                    return HealthCheckResult.Unhealthy("Quartz scheduler is shut down.");
                case SchedulerStatus.Created:
                    return HealthCheckResult.Unhealthy("Quartz scheduler is not started.");
                case SchedulerStatus.Standby:
                    return HealthCheckResult.Degraded("Quartz scheduler is in standby mode.");
                case SchedulerStatus.Unknown:
                    return HealthCheckResult.Degraded("Quartz scheduler status is unknown.");
            }

            return HealthCheckResult.Healthy(
                $"Scheduler '{scheduler.SchedulerName}' is running.");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return HealthCheckResult.Unhealthy("Failed to query Quartz scheduler status.", ex);
        }
    }
}
