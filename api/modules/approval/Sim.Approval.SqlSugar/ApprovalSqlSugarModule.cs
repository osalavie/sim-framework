using Sim.Approval.Domain;
using Volo.Abp.Modularity;

namespace Sim.Approval.SqlSugar;

[DependsOn(typeof(ApprovalDomainModule))]
public class ApprovalSqlSugarModule : AbpModule
{
    // 审批仓储实现通过 ISqlSugarRepository 子接口约定自动注册（I{Name}Repository → {Name}Repository）。
}
