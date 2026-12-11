using Sim.System.Domain;
using Volo.Abp.Modularity;

namespace Sim.System.SqlSugar;

[DependsOn(
    typeof(SystemDomainModule)
)]
public class SystemSqlSugarModule : AbpModule
{
    // System 仓储通过 ISqlSugarRepository 子接口约定自动注册（I{Name}Repository → {Name}Repository）。
    // 包括：IUserRepository, IUserRoleRepository, IRoleRepository, IRolePermissionRepository,
    //       IPermissionRepository, IRefreshTokenRepository, IRoleModuleRepository,
    //       IModuleConfigRepository, IRouteConfigRepository, IRouteMetaRepository
}
