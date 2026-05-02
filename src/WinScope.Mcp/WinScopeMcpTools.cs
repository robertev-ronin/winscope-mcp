using System.ComponentModel;
using ModelContextProtocol.Server;
using WinScope.Core;
using WinScope.Core.Models;

namespace WinScope.Mcp;

[McpServerToolType]
public sealed class WinScopeMcpTools
{
    private readonly DiagnosticService _diagnostics;

    public WinScopeMcpTools(DiagnosticService diagnostics)
    {
        _diagnostics = diagnostics;
    }

    [McpServerTool(Name = "find_file_lock_owner", ReadOnly = true, Destructive = false)]
    [Description("Find which local Windows process has a file open by using the typed handle.exe wrapper.")]
    public Task<FileLockResult> FindFileLockOwner(
        [Description("Existing file or directory path to inspect for open handles.")] string path,
        CancellationToken cancellationToken)
        => _diagnostics.FindFileLockOwnerAsync(path, "mcp", cancellationToken);

    [McpServerTool(Name = "check_file_signature", ReadOnly = true, Destructive = false)]
    [Description("Check a file's Authenticode signature metadata by using the typed sigcheck.exe wrapper.")]
    public Task<SignatureCheckResult> CheckFileSignature(
        [Description("Existing file path to inspect.")] string path,
        CancellationToken cancellationToken)
        => _diagnostics.CheckSignatureAsync(path, "mcp", cancellationToken);

    [McpServerTool(Name = "list_process_tcp_connections", ReadOnly = true, Destructive = false)]
    [Description("List local TCP/UDP connections by using the typed tcpvcon.exe wrapper.")]
    public Task<NetworkConnectionResult> ListProcessTcpConnections(
        [Description("Optional process name or PID filter.")] string? processFilter,
        CancellationToken cancellationToken)
        => _diagnostics.ListTcpConnectionsAsync(processFilter, "mcp", cancellationToken);
}
