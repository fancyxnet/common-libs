namespace Fancyx.Core;

public static class MultiTenancyVars
{
    /// <summary>
    /// 是否启用多租户（不做成配置，常量硬编码更好）
    /// </summary>
    public static bool IsEnabled { get; private set; } = false;

    public static void SetIsEnabled(bool flag)
    {
        IsEnabled = flag;
    }
}