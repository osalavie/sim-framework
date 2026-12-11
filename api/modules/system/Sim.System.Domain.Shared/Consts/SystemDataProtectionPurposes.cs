namespace Sim.System.Domain.Shared.Consts;

/// <summary>System 模块的 Data Protection 用途串。已保存数据依赖这些值保持稳定。</summary>
public static class SystemDataProtectionPurposes
{
    public const string FileStorageConfiguration = "System.FileStorageConfiguration.v1";
    public const string NotificationConfiguration = "System.NotificationConfiguration.v1";
    public const string ScheduleTaskConfiguration = "System.ScheduleTaskConfiguration.v1";
    public const string UserSecuritySecrets = "System.UserSecuritySecrets.v1";
    public const string ExternalLoginState = "System.ExternalLogin.v2";
    public const string ExternalLoginRegistration = "System.ExternalLogin.Registration.v1";
}
