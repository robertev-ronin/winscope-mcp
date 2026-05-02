using WinScope.Core.Config;
using WinScope.Core.Execution;
using WinScope.Core.Models;
using WinScope.Core.Security;
using WinScope.Core.Sysinternals;

namespace WinScope.Core;

public sealed class DiagnosticService
{
    private readonly ConfigManager _configManager;
    private readonly Redactor _redactor;
    private readonly AuditLogger _auditLogger;
    private readonly HandleWrapper _handle;
    private readonly SigcheckWrapper _sigcheck;
    private readonly TcpvconWrapper _tcpvcon;

    public DiagnosticService(ConfigManager? configManager = null)
    {
        _configManager = configManager ?? new ConfigManager();
        _redactor = new Redactor();
        _auditLogger = new AuditLogger(() => _configManager.LoadOrDefaultAsync());
        var locator = new SysinternalsLocator();
        var runner = new ProcessRunner();
        _handle = new HandleWrapper(locator, runner);
        _sigcheck = new SigcheckWrapper(locator, runner);
        _tcpvcon = new TcpvconWrapper(locator, runner);
    }

    public async Task<FileLockResult> FindFileLockOwnerAsync(
        string path,
        string source = "cli",
        CancellationToken cancellationToken = default)
    {
        var config = await _configManager.LoadOrDefaultAsync(cancellationToken).ConfigureAwait(false);
        var result = await _handle.FindFileLockOwnerAsync(path, config, cancellationToken).ConfigureAwait(false);
        await _auditLogger.WriteAsync(source, "diag.file-lock", result.Path, true, "completed", cancellationToken)
            .ConfigureAwait(false);
        return config.Policy.RedactSecrets ? result with { RawOutput = _redactor.Redact(result.RawOutput) } : result;
    }

    public async Task<SignatureCheckResult> CheckSignatureAsync(
        string path,
        string source = "cli",
        CancellationToken cancellationToken = default)
    {
        var config = await _configManager.LoadOrDefaultAsync(cancellationToken).ConfigureAwait(false);
        var result = await _sigcheck.CheckSignatureAsync(path, config, cancellationToken).ConfigureAwait(false);
        await _auditLogger.WriteAsync(source, "diag.signature", result.Path, true, "completed", cancellationToken)
            .ConfigureAwait(false);
        return config.Policy.RedactSecrets ? result with { RawOutput = _redactor.Redact(result.RawOutput) } : result;
    }

    public async Task<NetworkConnectionResult> ListTcpConnectionsAsync(
        string? processFilter,
        string source = "cli",
        CancellationToken cancellationToken = default)
    {
        var config = await _configManager.LoadOrDefaultAsync(cancellationToken).ConfigureAwait(false);
        var result = await _tcpvcon.ListConnectionsAsync(processFilter, config, cancellationToken).ConfigureAwait(false);
        await _auditLogger.WriteAsync(source, "diag.tcp", processFilter ?? "*", true, "completed", cancellationToken)
            .ConfigureAwait(false);
        return config.Policy.RedactSecrets ? result with { RawOutput = _redactor.Redact(result.RawOutput) } : result;
    }
}
