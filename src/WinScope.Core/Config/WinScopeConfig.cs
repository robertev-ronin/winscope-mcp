namespace WinScope.Core.Config;

public sealed class WinScopeConfig
{
    public string? SysinternalsPath { get; set; }

    public bool EnableLiveSysinternalsFallback { get; set; }

    public string AuditLogDirectory { get; set; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "WinScope",
        "logs");

    public WinScopePolicy Policy { get; set; } = new();
}

public sealed class WinScopePolicy
{
    public string Mode { get; set; } = "readOnly";

    public bool AllowDumpCapture { get; set; }

    public bool AllowProcessKill { get; set; }

    public bool AllowServiceControl { get; set; }

    public bool AllowRegistryWrite { get; set; }

    public bool AllowRemoteExecution { get; set; }

    public bool AllowNetworkListener { get; set; }

    public bool RequireApprovalForSensitiveTools { get; set; } = true;

    public int MaxExecutionSeconds { get; set; } = 30;

    public int MaxOutputBytes { get; set; } = 1_048_576;

    public bool RedactSecrets { get; set; } = true;
}
