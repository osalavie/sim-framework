using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Sim.Framework.Domain.Shared.Data;
using Sim.System.Domain.Shared;
using Sim.System.Domain.Shared.Enums;
using Sim.System.Domain.Permission;
using Sim.System.Domain.Role;

namespace Sim.Admin.Domain.Data;

/// <summary>
/// 权限数据种子
/// 按 <see cref="PermissionCatalog"/> 幂等补齐系统权限。
/// </summary>
public class PermissionDataSeeder
{
    private readonly IPermissionRepository _permissionRepository;
    private readonly IRolePermissionRepository _rolePermissionRepository;
    private readonly IEnumerable<IModuleSeedContributor> _moduleSeedContributors;
    private readonly ILogger<PermissionDataSeeder> _logger;

    public PermissionDataSeeder(
        IPermissionRepository permissionRepository,
        IRolePermissionRepository rolePermissionRepository,
        IEnumerable<IModuleSeedContributor> moduleSeedContributors,
        ILogger<PermissionDataSeeder> logger)
    {
        _permissionRepository = permissionRepository;
        _rolePermissionRepository = rolePermissionRepository;
        _moduleSeedContributors = moduleSeedContributors;
        _logger = logger;
    }

    /// <summary>
    /// 执行权限数据种子
    /// </summary>
    public async Task SeedAsync()
    {
        _logger.LogInformation("========== 开始创建权限数据 ==========");

        var definitions = PermissionCatalog.All
            .Concat(_moduleSeedContributors
                .SelectMany(contributor => contributor.Permissions)
                .Select(seed => new PermissionCatalog.PermissionDefinition(
                    seed.Code,
                    seed.Name,
                    seed.Description)))
            .GroupBy(definition => definition.Code, StringComparer.Ordinal)
            .Select(group => group.First())
            .ToList();

        foreach (var definition in definitions)
        {
            await CreatePermissionIfNotExistsAsync(
                definition.Code,
                definition.Name,
                definition.Description);
        }

        _logger.LogInformation("========== 权限数据创建完成，共 {Count} 个权限 ==========", definitions.Count);
    }

    /// <summary>
    /// 创建权限（如果不存在）
    /// 支持幂等性：如果权限已存在，则跳过创建
    /// </summary>
    /// <param name="code">权限代码</param>
    /// <param name="name">权限名称</param>
    /// <param name="description">权限描述</param>
    private async Task CreatePermissionIfNotExistsAsync(
        string code,
        string name,
        string description)
    {
        var existingPermission = await _permissionRepository.GetAsync(p => p.Code == code);

        if (existingPermission != null)
        {
            _logger.LogDebug("权限已存在，跳过创建: {Code}", code);
            return;
        }

        var permission = new PermissionEntity
        {
            Code = code,
            Name = name,
            Description = description,
            PermissionType = PermissionTypeEnum.Button
        };

        await _permissionRepository.InsertAsync(permission);
        _logger.LogInformation("创建权限: {Code} - {Name} (ID: {Id})", code, name, permission.Id);
    }
}
