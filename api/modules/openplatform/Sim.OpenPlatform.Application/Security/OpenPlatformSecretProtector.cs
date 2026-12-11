using Microsoft.AspNetCore.DataProtection;
using Sim.OpenPlatform.Application.Contracts;
using Sim.OpenPlatform.Domain.Shared;

namespace Sim.OpenPlatform.Application.Security;

/// <summary>
/// 使用 Data Protection 加密 AppSecret；读取配置接口不回显明文。
/// </summary>
public sealed class OpenPlatformSecretProtector(IDataProtectionProvider provider) : IOpenPlatformSecretProtector
{
    private readonly IDataProtector _protector = provider.CreateProtector(OpenPlatformDataProtectionPurposes.AppSecret);

    public string Protect(string plainSecret) => _protector.Protect(plainSecret);

    public string Unprotect(string protectedSecret) => _protector.Unprotect(protectedSecret);
}