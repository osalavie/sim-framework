using Microsoft.Extensions.Configuration;
using Sim.Framework.Domain.Shared;

namespace Sim.System.Application.ScheduleTask;

/// <summary>
/// Resolves the Quartz table prefix from configuration with provider-aware defaults.
/// The prefix can be set explicitly via <c>Quartz:JobStore:TablePrefix</c>.
/// If not set, it defaults to <c>Consts.TablePrefix</c> + provider-conventional base:
/// <list type="bullet">
/// <item>PostgreSQL / MySQL: <c>sim_qrtz_</c> (lowercase)</item>
/// <item>SQL Server / SQLite: <c>sim_QRTZ_</c> (uppercase, Quartz default)</item>
/// </list>
/// </summary>
internal static class QuartzTablePrefixResolver
{
    public static string Resolve(IConfigurationSection jobStoreSection, string? provider)
    {
        var configured = jobStoreSection.GetValue<string>("TablePrefix");
        if (!string.IsNullOrWhiteSpace(configured))
        {
            return configured;
        }

        // Default: global prefix + provider-conventional Quartz base prefix
        return provider switch
        {
            "postgres" or "mysql" or "mysqlconnector" => Consts.TablePrefix + "qrtz_",
            _ => Consts.TablePrefix + "QRTZ_"
        };
    }
}
